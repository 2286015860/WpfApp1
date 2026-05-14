using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.ComponentModel;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;
using WpfApp1;
using WpfApp1.Services.ADS;
using static WpfApp1.Services.ADS.AdsService;

namespace WpfApp1.Pages
{
    /// <summary>
    /// ManualPage.xaml 的交互逻辑
    /// </summary>
    public partial class ManualPage : UserControl
    {
        /// <summary>统一调度：每工位 10 个设备勾选（6 阀 + 2 气缸 + 2 模拟量），索引 0..3 对应 PLT1..4。</summary>
        private readonly CheckBox[][] _unifiedSchedByPlt;	// 统一调度勾选矩阵：4 工位 ×10 设备 CheckBox 引用

        /// <summary>与 <see cref="_unifiedSchedByPlt"/> 每工位前 6 项顺序一致，供 <see cref="ManualPlcWriteHelper.SetValveSwitch"/> 使用。</summary>
        private static readonly string[] UnifiedSchedValveKeys =
        {
            "Main", "Bath", "Ccr", "DiRinse", "SacAspirator", "SacInlet"	// 与每工位阀勾选列顺序一致，对应 Manual 结构体字段名
        };

        private const float UnifiedSchedAoForward = 100f;	// 统一调度正向：球阀开度/温控设定写 100（界面 0～100 标度）
        private const float UnifiedSchedAoReverse = 0f;	// 统一调度反向：模拟量通道写 0

        /// <summary>统一调度执行按钮：按下并成功 WriteAny 后为 true，松手或 LostCapture 后复位。</summary>
        private bool _unifiedSchedExecuteHoldActive;	// 本次按下是否已成功下发（松手仅清电机 Jog 的前提）
        /// <summary>按下瞬间勾选的电机轴，松手时仅清除这些轴的 Jog。</summary>
        private bool _unifiedSchedExecMotorTilt, _unifiedSchedExecMotorLift, _unifiedSchedExecMotorSpan;	// MouseDown 时快照的 Tilt/Lift/Span 参与位

        public ManualPage()
        {
            InitializeComponent();
            _unifiedSchedByPlt = new[]	// 统一调度勾选引用：下标 0～3 对应 PLT1～4
            {
                new[]	// PLT1：阀×6、Chuck×2、球阀/温控 AO×2
                {
                    UnifiedSched_PLT1_Main_Cb, UnifiedSched_PLT1_Bath_Cb, UnifiedSched_PLT1_Ccr_Cb,
                    UnifiedSched_PLT1_DiRinse_Cb, UnifiedSched_PLT1_SacAsp_Cb, UnifiedSched_PLT1_SacInlet_Cb,
                    UnifiedSched_PLT1_Chuck1_Cb, UnifiedSched_PLT1_Chuck2_Cb,
                    UnifiedSched_PLT1_BallAo_Cb, UnifiedSched_PLT1_TempAo_Cb
                },
                new[]	// PLT2
                {
                    UnifiedSched_PLT2_Main_Cb, UnifiedSched_PLT2_Bath_Cb, UnifiedSched_PLT2_Ccr_Cb,
                    UnifiedSched_PLT2_DiRinse_Cb, UnifiedSched_PLT2_SacAsp_Cb, UnifiedSched_PLT2_SacInlet_Cb,
                    UnifiedSched_PLT2_Chuck1_Cb, UnifiedSched_PLT2_Chuck2_Cb,
                    UnifiedSched_PLT2_BallAo_Cb, UnifiedSched_PLT2_TempAo_Cb
                },
                new[]	// PLT3
                {
                    UnifiedSched_PLT3_Main_Cb, UnifiedSched_PLT3_Bath_Cb, UnifiedSched_PLT3_Ccr_Cb,
                    UnifiedSched_PLT3_DiRinse_Cb, UnifiedSched_PLT3_SacAsp_Cb, UnifiedSched_PLT3_SacInlet_Cb,
                    UnifiedSched_PLT3_Chuck1_Cb, UnifiedSched_PLT3_Chuck2_Cb,
                    UnifiedSched_PLT3_BallAo_Cb, UnifiedSched_PLT3_TempAo_Cb
                },
                new[]	// PLT4
                {
                    UnifiedSched_PLT4_Main_Cb, UnifiedSched_PLT4_Bath_Cb, UnifiedSched_PLT4_Ccr_Cb,
                    UnifiedSched_PLT4_DiRinse_Cb, UnifiedSched_PLT4_SacAsp_Cb, UnifiedSched_PLT4_SacInlet_Cb,
                    UnifiedSched_PLT4_Chuck1_Cb, UnifiedSched_PLT4_Chuck2_Cb,
                    UnifiedSched_PLT4_BallAo_Cb, UnifiedSched_PLT4_TempAo_Cb
                }
            };
        }

        private void ManualPage_OnLoaded(object sender, RoutedEventArgs e)
        {
            SyncMotorParameterDataContext();	// 电机 GroupBox 绑定到 Current_DevicePerameter[0]
            if (Current_DevicePerameter != null && Current_DevicePerameter.Count > 0)
                ((INotifyPropertyChanged)Current_DevicePerameter[0]).PropertyChanged += OnDevicePerameterPropertyChanged;
        }

        private void ManualPage_OnUnloaded(object sender, RoutedEventArgs e)
        {
            if (Current_DevicePerameter != null && Current_DevicePerameter.Count > 0)
                ((INotifyPropertyChanged)Current_DevicePerameter[0]).PropertyChanged -= OnDevicePerameterPropertyChanged;
            MotorManual_GroupBox.DataContext = null;	// 解除绑定
            ReleaseAllMotorJogs();	// 离开页时清空三轴点动并复位统一调度按住状态
        }

        private void SyncMotorParameterDataContext()
        {
            if (Current_DevicePerameter != null && Current_DevicePerameter.Count > 0)
                MotorManual_GroupBox.DataContext = Current_DevicePerameter[0];	// 有参数则绑到首项（PLC 同步对象）
            else
                MotorManual_GroupBox.DataContext = null;	// 无数据则显示 FallbackValue
        }

        private void OnDevicePerameterPropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (Current_DevicePerameter == null || Current_DevicePerameter.Count == 0) return;
            var dp = Current_DevicePerameter[0];

            // DataContext 实例替换时更新引用
            if (!ReferenceEquals(MotorManual_GroupBox.DataContext, dp))
                MotorManual_GroupBox.DataContext = dp;

            // PLC 使能反馈 → 指示灯（Ellipse + TextBlock），不再回写 CheckBox
            switch (e.PropertyName)
            {
                case nameof(dp.Tilt_EnableSign):
                    SyncEnableIndicator(TiltMotor_EnableSign_Elp, TiltMotor_EnableSign_Tb, dp.Tilt_EnableSign);
                    break;
                case nameof(dp.Lift_EnableSign):
                    SyncEnableIndicator(LiftMotor_EnableSign_Elp, LiftMotor_EnableSign_Tb, dp.Lift_EnableSign);
                    break;
                case nameof(dp.Span_EnableSign):
                    SyncEnableIndicator(SpanMotor_EnableSign_Elp, SpanMotor_EnableSign_Tb, dp.Span_EnableSign);
                    break;
            }
        }

        private static void SyncEnableIndicator(Ellipse elp, TextBlock tb, bool isEnabled)
        {
            elp.Fill = isEnabled ? Brushes.LimeGreen : Brushes.LightGray;
            tb.Text = isEnabled ? "已使能" : "未使能";
            tb.Foreground = isEnabled ? Brushes.LimeGreen : new SolidColorBrush(Color.FromRgb(0x88, 0x88, 0x88));
        }

        #region 设备控制 — 写入 Com_Manual + WriteAny

        private static bool CanWriteManual()
        {
            return ManualPlcWriteHelper.CanWriteManual();
        }

        /// <summary>将当前 <see cref="Com_Manual"/>[0] 通过 ADS 下发到 PLC；失败时可选弹窗。</summary>
        /// <returns>写入成功或未连接等未执行写入时为 true；仅在实际调用 WriteAny 且抛错时为 false。</returns>
        private bool TryWriteManualToPlc(out Exception caughtEx, bool showMessageOnFailure)
        {
            return ManualPlcWriteHelper.TryWriteManualToPlc(out caughtEx, showMessageOnFailure);
        }

        private void WriteManualToPlc()
        {
            TryWriteManualToPlc(out _, true);	// 失败时弹窗（多数手动操作路径）
        }

        /// <summary>
        /// 阀手动按钮：Tag 为 <c>V|台号(1-4)|阀键|Open 或 Close</c>。
        /// 先把对应位写入内存中的 <see cref="Com_Manual"/>[0]，再一次性 WriteAny 到 PLC。
        /// 阀/气缸/模拟量失败后不做内存回滚，交由 PLC 侧逻辑处理。
        /// </summary>
        private void ValveManual_Click(object sender, RoutedEventArgs e)
        {
            if (!CanWriteManual()) return;	// 未连接或无 Com_Manual 则退出
            if (!(sender is Button btn)) return;	// 必须来自 Button
            if (!(btn.Tag is string tag)) return;	// Tag 为 V|台号|阀键|Open/Close
            var parts = tag.Split('|');	// 分段解析
            if (parts.Length != 4 || parts[0] != "V") return;	// 第一段须为 V
            if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int plt)	// 台号解析
                || plt < 1 || plt > 4) return;	// 仅支持 PLT1～4
            string vkey = parts[2];	// 阀键名，与 ManualPlcWriteHelper.SetValveSwitch 一致
            bool on = string.Equals(parts[3], "Open", StringComparison.OrdinalIgnoreCase);	// Open→true，否则关阀 false
            var m = Com_Manual[0];	// 待下发的手动结构体
            ManualPlcWriteHelper.SetValveSwitch(m, plt, vkey, on);	// 内存中改阀位
            WriteManualToPlc();	// 阀操作失败不回滚，仅提示写失败
        }

        private void ChuckManual_Click(object sender, RoutedEventArgs e)
        {
            if (!CanWriteManual()) return;	// 无连接或无 Com_Manual
            if (!(sender is Button btn)) return;	// 必须 Button
            if (!(btn.Tag is string tag)) return;	// Tag：C|台号|Chuck号|Open/Close/Reset
            var parts = tag.Split('|');	// 分段
            if (parts.Length != 4 || parts[0] != "C") return;	// 气缸手动前缀 C
            if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int plt)	// 台号
                || plt < 1 || plt > 4) return;
            if (!int.TryParse(parts[2], NumberStyles.Integer, CultureInfo.InvariantCulture, out int chuck)	// Chuck 1 或 2
                || chuck < 1 || chuck > 2) return;
            string mode = parts[3];	// Open / Close / Reset
            bool openCoil, closeCoil;	// 开线圈、关线圈（互锁由 PLC/界面约定）
            if (string.Equals(mode, "Open", StringComparison.OrdinalIgnoreCase))
            {
                openCoil = true;	// 开命令
                closeCoil = false;	// 关线圈复位
            }
            else if (string.Equals(mode, "Close", StringComparison.OrdinalIgnoreCase))
            {
                openCoil = false;	// 开线圈复位
                closeCoil = true;	// 关命令
            }
            else if (string.Equals(mode, "Reset", StringComparison.OrdinalIgnoreCase))
            {
                openCoil = false;	// 双线圈复位
                closeCoil = false;
            }
            else return;	// 未知模式

            var m = Com_Manual[0];	// 写缓存
            SetChuckSwitches(m, plt, chuck, openCoil, closeCoil);	// 映射到对应 Chuck Open/Close 位
            WriteManualToPlc();// 下发
        }

        private static void SetChuckSwitches(AdsService.Manual_ADS m, int plt, int chuck, bool openCoil, bool closeCoil)
        {
            if (plt == 1 && chuck == 1) { m.PLT1_Chuck1_Open_ManualSwitch = openCoil; m.PLT1_Chuck1_Close_ManualSwitch = closeCoil; return; }	// PLT1 Chuck1
            if (plt == 1 && chuck == 2) { m.PLT1_Chuck2_Open_ManualSwitch = openCoil; m.PLT1_Chuck2_Close_ManualSwitch = closeCoil; return; }	// PLT1 Chuck2
            if (plt == 2 && chuck == 1) { m.PLT2_Chuck1_Open_ManualSwitch = openCoil; m.PLT2_Chuck1_Close_ManualSwitch = closeCoil; return; }	// PLT2 Chuck1
            if (plt == 2 && chuck == 2) { m.PLT2_Chuck2_Open_ManualSwitch = openCoil; m.PLT2_Chuck2_Close_ManualSwitch = closeCoil; return; }	// PLT2 Chuck2
            if (plt == 3 && chuck == 1) { m.PLT3_Chuck1_Open_ManualSwitch = openCoil; m.PLT3_Chuck1_Close_ManualSwitch = closeCoil; return; }	// PLT3 Chuck1
            if (plt == 3 && chuck == 2) { m.PLT3_Chuck2_Open_ManualSwitch = openCoil; m.PLT3_Chuck2_Close_ManualSwitch = closeCoil; return; }	// PLT3 Chuck2
            if (plt == 4 && chuck == 1) { m.PLT4_Chuck1_Open_ManualSwitch = openCoil; m.PLT4_Chuck1_Close_ManualSwitch = closeCoil; return; }	// PLT4 Chuck1
            if (plt == 4 && chuck == 2) { m.PLT4_Chuck2_Open_ManualSwitch = openCoil; m.PLT4_Chuck2_Close_ManualSwitch = closeCoil; return; }	// PLT4 Chuck2
        }

        private void AnalogManualApply_Click(object sender, RoutedEventArgs e)
        {
            if (!CanWriteManual()) return;	// 不可写则退出
            if (!(sender is Button btn)) return;
            if (!(btn.Tag is string tag)) return;	// A|台号|Ball 或 Temp
            var parts = tag.Split('|');
            if (parts.Length != 3 || parts[0] != "A") return;	// 模拟量手动前缀 A
            if (!int.TryParse(parts[1], NumberStyles.Integer, CultureInfo.InvariantCulture, out int plt)	// 台号
                || plt < 1 || plt > 4) return;
            string kind = parts[2];	// Ball=球阀开度，Temp=温控设定
            TextBox tb = kind switch	// 按工位取对应输入框
            {
                "Ball" when plt == 1 => PLT1_BallValveOpening_Manual_Tb,
                "Temp" when plt == 1 => PLT1_TemperatureControl_Manual_Tb,
                "Ball" when plt == 2 => PLT2_BallValveOpening_Manual_Tb,
                "Temp" when plt == 2 => PLT2_TemperatureControl_Manual_Tb,
                "Ball" when plt == 3 => PLT3_BallValveOpening_Manual_Tb,
                "Temp" when plt == 3 => PLT3_TemperatureControl_Manual_Tb,
                "Ball" when plt == 4 => PLT4_BallValveOpening_Manual_Tb,
                "Temp" when plt == 4 => PLT4_TemperatureControl_Manual_Tb,
                _ => null
            };
            if (tb == null) return;	// Tag 与工位不匹配
            var text = tb.Text.Trim();	// 用户输入
            if (!float.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out float v)	// 解析浮点
                && !float.TryParse(text, NumberStyles.Float, CultureInfo.CurrentCulture, out v))
            {
                MessageBox.Show("请输入有效数字（0～100）。", "模拟量手动", MessageBoxButton.OK, MessageBoxImage.Information);	// 非法数字
                return;
            }
            if (v < 0f) v = 0f;	// 夹紧下限
            if (v > 100f) v = 100f;	// 夹紧上限（界面约定 0～100）

            var m = Com_Manual[0];
            if (kind == "Ball")
            {
                switch (plt)	// 球阀开度 AO
                {
                    case 1: m.PLT1_BallValveOpening_ManualControl = v; break;
                    case 2: m.PLT2_BallValveOpening_ManualControl = v; break;
                    case 3: m.PLT3_BallValveOpening_ManualControl = v; break;
                    case 4: m.PLT4_BallValveOpening_ManualControl = v; break;
                }
            }
            else if (kind == "Temp")
            {
                switch (plt)	// 温控设定 AO
                {
                    case 1: m.PLT1_TemperatureControl_ManualControl = v; break;
                    case 2: m.PLT2_TemperatureControl_ManualControl = v; break;
                    case 3: m.PLT3_TemperatureControl_ManualControl = v; break;
                    case 4: m.PLT4_TemperatureControl_ManualControl = v; break;
                }
            }
            else return;	// 非 Ball/Temp

            WriteManualToPlc();	// 下发手动结构体
        }

        #endregion

        #region 伺服电机 — Com_Manual + 反馈 DevicePerameter

        private void MotorEnable_Changed(object sender, RoutedEventArgs e)
        {
            if (!CanWriteManual()) return;
            if (!(sender is CheckBox cb) || !(cb.Tag is string axis)) return;	// Tag：Tilt / Lift / Span
            bool en = cb.IsChecked == true;	// 使能状态
            var m = Com_Manual[0];
            switch (axis)
            {
                case "Tilt": m.TiltMotor_Enable = en; break;	// Tilt 使能位
                case "Lift": m.LiftMotor_Enable = en; break;	// Lift 使能位
                case "Span": m.SpanMotor_Enable = en; break;	// Span 使能位
                default: return;
            }
            WriteManualToPlc();	// 下发使能
        }

        private void MotorJog_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;	// 仅左键
            if (!CanWriteManual()) return;
            if (!(sender is Button btn) || !(btn.Tag is string tag)) return;	// J|轴|F 或 B
            if (!btn.IsMouseCaptured)
                btn.CaptureMouse();	// 拖出按钮仍能收到 MouseUp/LostCapture
            ApplyMotorJogTag(tag, true);	// 按下：置对应 Jogfor 或 Jogback
            if (TryWriteManualToPlc(out Exception ex, showMessageOnFailure: false))	// 静默写 PLC
            {
                e.Handled = true;
                return;
            }

            ApplyMotorJogTag(tag, false);	// 写失败：内存点动回 False 防抱死
            TryWriteManualToPlc(out Exception exRecover, showMessageOnFailure: false);	// 静默重试下发
            string msg = "写入手动结构体失败（设备控制·电机点动按下）: " + ex.Message;
            if (exRecover != null)
                msg += Environment.NewLine + "尝试将点动位恢复为 False 后再次写入仍失败: " + exRecover.Message;
            else
                msg += Environment.NewLine + "已将点动位恢复为 False，并已尝试下发。";
            MessageBox.Show(msg, "ADS", MessageBoxButton.OK, MessageBoxImage.Warning);
            if (btn.IsMouseCaptured)
                btn.ReleaseMouseCapture();	// 失败则释放捕获
            e.Handled = true;
        }

        private void MotorJog_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            if (!(sender is Button btn) || !(btn.Tag is string tag)) return;
            if (btn.IsMouseCaptured)
                btn.ReleaseMouseCapture();	// 松手释放捕获
            if (CanWriteManual())
            {
                ApplyMotorJogTag(tag, false);	// 点动位清零
                WriteManualToPlc();	// 下发停止点动
            }
            e.Handled = true;
        }

        private void MotorJog_LostMouseCapture(object sender, MouseEventArgs e)
        {
            if (!(sender is Button btn) || !(btn.Tag is string tag)) return;
            if (!CanWriteManual()) return;
            ApplyMotorJogTag(tag, false);	// 失捕等同松手：清零点动
            WriteManualToPlc();
        }

        private void ReleaseAllMotorJogs()
        {
            _unifiedSchedExecuteHoldActive = false;	// 清除统一调度「按住成功」状态
            if (Com_Manual == null || Com_Manual.Count == 0) return;
            var m = Com_Manual[0];
            m.TiltMotor_Jogfor = m.TiltMotor_Jogback = false;	// Tilt 点动全 false
            m.LiftMotor_Jogfor = m.LiftMotor_Jogback = false;	// Lift 点动全 false
            m.SpanMotor_Jogfor = m.SpanMotor_Jogback = false;	// Span 点动全 false
            if (MainWindow.isConnected)
                WriteManualToPlc();	// 仍连接则下发
        }

        /// <summary>Tag: J|Tilt|F 正转 / J|Tilt|B 反转；pressed 时互斥关闭反向点动。</summary>
        private static void ApplyMotorJogTag(string tag, bool pressed)
        {
            var parts = tag.Split('|');	// J | 轴 | F/B
            if (parts.Length != 3 || parts[0] != "J") return;
            string axis = parts[1];	// Tilt/Lift/Span
            bool forward = parts[2] == "F";	// F 正转，否则反转
            var m = Com_Manual[0];
            switch (axis)
            {
                case "Tilt":
                    if (forward) { m.TiltMotor_Jogfor = pressed; if (pressed) m.TiltMotor_Jogback = false; }	// 正转互斥关反转
                    else { m.TiltMotor_Jogback = pressed; if (pressed) m.TiltMotor_Jogfor = false; }	// 反转互斥关正转
                    break;
                case "Lift":
                    if (forward) { m.LiftMotor_Jogfor = pressed; if (pressed) m.LiftMotor_Jogback = false; }
                    else { m.LiftMotor_Jogback = pressed; if (pressed) m.LiftMotor_Jogfor = false; }
                    break;
                case "Span":
                    if (forward) { m.SpanMotor_Jogfor = pressed; if (pressed) m.SpanMotor_Jogback = false; }
                    else { m.SpanMotor_Jogback = pressed; if (pressed) m.SpanMotor_Jogfor = false; }
                    break;
            }
        }

        /// <summary>复位按钮：直接清该轴 AbsBtn/RecBtn/Jogfor/Jogback 并下发，无需确认。</summary>
        private void MotorReset_Click(object sender, RoutedEventArgs e)
        {
            if (!CanWriteManual()) return;
            if (!(sender is Button btn) || !(btn.Tag is string axis)) return;	// Tag：Tilt / Lift / Span

            var m = Com_Manual[0];
            switch (axis)
            {
                case "Tilt":
                    m.TiltMotor_AbsBtn = false;
                    m.TiltMotor_RecBtn = false;
                    m.TiltMotor_Jogfor = false;
                    m.TiltMotor_Jogback = false;
                    break;
                case "Lift":
                    m.LiftMotor_AbsBtn = false;
                    m.LiftMotor_RecBtn = false;
                    m.LiftMotor_Jogfor = false;
                    m.LiftMotor_Jogback = false;
                    break;
                case "Span":
                    m.SpanMotor_AbsBtn = false;
                    m.SpanMotor_RecBtn = false;
                    m.SpanMotor_Jogfor = false;
                    m.SpanMotor_Jogback = false;
                    break;
                default: return;
            }

            if (MainWindow.isConnected)
                WriteManualToPlc();	// 直接下发，不弹窗确认
        }

        private void MotorPositionApply_Click(object sender, RoutedEventArgs e)
        {
            if (!CanWriteManual()) return;
            if (!(sender is Button btn) || !(btn.Tag is string tag)) return;	// M|轴|Abs 或 Rec
            var parts = tag.Split('|');
            if (parts.Length != 3 || parts[0] != "M") return;	// 伺服定位前缀 M
            string axis = parts[1];	// Tilt/Lift/Span
            bool isAbs = parts[2] == "Abs";	// 绝对或相对
            if (!isAbs && parts[2] != "Rec") return;

            TextBox tb = GetMotorPositionTextBox(axis, isAbs);	// 对应输入框
            if (tb == null) return;
            if (!TryParseMotorFloat(tb.Text, out float value))	// 解析目标值
            {
                MessageBox.Show("请输入有效数字。", "伺服定位", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            string err = ValidateMotorTarget(axis, value, isAbs);	// 绝对位范围校验
            if (err != null)
            {
                MessageBox.Show(err, "伺服定位", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string modeLabel = isAbs ? "绝对定位" : "相对定位";	// 弹窗文案
            var r = MessageBox.Show(
                $"确认{modeLabel} {axis} 轴，目标值 = {value.ToString(CultureInfo.InvariantCulture)} ？",
                "确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;	// 用户取消

            var m = Com_Manual[0];
            if (axis == "Tilt")
            {
                if (isAbs) value = ClampTiltPos(value);	// 写入前再夹紧 Tilt 绝对范围
                if (isAbs) { m.TiltMotor_AbsPosition = value; PulseBool(() => m.TiltMotor_AbsBtn = true); }	// 绝对：写位置 + AbsBtn 置 True 一次
                else { m.TiltMotor_RecPosition = value; PulseBool(() => m.TiltMotor_RecBtn = true); }	// 相对：RecBtn 置 True 一次
            }
            else if (axis == "Lift")
            {
                if (isAbs) value = ClampLiftPos(value);	// Lift 绝对夹紧
                if (isAbs) { m.LiftMotor_AbsPosition = value; PulseBool(() => m.LiftMotor_AbsBtn = true); }
                else { m.LiftMotor_RecPosition = value; PulseBool(() => m.LiftMotor_RecBtn = true); }
            }
            else if (axis == "Span")
            {
                if (isAbs) { m.SpanMotor_AbsPosition = value; PulseBool(() => m.SpanMotor_AbsBtn = true); }	// Span 无额外夹紧
                else { m.SpanMotor_RecPosition = value; PulseBool(() => m.SpanMotor_RecBtn = true); }
            }
        }

        private void MotorVelocityApply_Click(object sender, RoutedEventArgs e)
        {
            if (!CanWriteManual()) return;
            if (!(sender is Button btn) || !(btn.Tag is string tag)) return;	// V|轴|JogVel 或 Vel
            var parts = tag.Split('|');
            if (parts.Length != 3 || parts[0] != "V") return;	// 伺服速度前缀 V
            string axis = parts[1];	// Tilt/Lift/Span
            bool isJogVel = parts[2] == "JogVel";	// 点动速度或定位速度
            if (!isJogVel && parts[2] != "Vel") return;

            TextBox tb = GetMotorVelocityTextBox(axis, isJogVel);	// 对应输入框
            if (tb == null) return;
            if (!TryParseMotorFloat(tb.Text, out float value))	// 解析目标值
            {
                MessageBox.Show("请输入有效数字。", "伺服速度", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (value < 0)	// 速度非负校验
            {
                MessageBox.Show("速度值必须为非负数。", "伺服速度", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string modeLabel = isJogVel ? "点动速度" : "定位速度";	// 弹窗文案
            var r = MessageBox.Show(
                $"确认设置 {axis} 轴 {modeLabel} = {value.ToString(CultureInfo.InvariantCulture)} ？",
                "确认",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (r != MessageBoxResult.Yes) return;	// 用户取消

            var m = Com_Manual[0];
            switch (axis)
            {
                case "Tilt":
                    if (isJogVel) m.TiltMotor_JogVelocity = value;
                    else m.TiltMotor_Velocity = value;
                    break;
                case "Lift":
                    if (isJogVel) m.LiftMotor_JogVelocity = value;
                    else m.LiftMotor_Velocity = value;
                    break;
                case "Span":
                    if (isJogVel) m.SpanMotor_JogVelocity = value;
                    else m.SpanMotor_Velocity = value;
                    break;
                default: return;
            }

            if (MainWindow.isConnected)
                WriteManualToPlc();	// 立即下发
        }

        private TextBox GetMotorVelocityTextBox(string axis, bool isJogVel)
        {
            if (isJogVel)	// 点动速度 TextBox
            {
                switch (axis)
                {
                    case "Tilt": return TiltMotor_JogVelocity_Tb;
                    case "Lift": return LiftMotor_JogVelocity_Tb;
                    case "Span": return SpanMotor_JogVelocity_Tb;
                }
            }
            else	// 定位速度 TextBox
            {
                switch (axis)
                {
                    case "Tilt": return TiltMotor_Velocity_Tb;
                    case "Lift": return LiftMotor_Velocity_Tb;
                    case "Span": return SpanMotor_Velocity_Tb;
                }
            }

            return null;
        }

        private TextBox GetMotorPositionTextBox(string axis, bool isAbs)
        {
            if (isAbs)	// 绝对位置 TextBox
            {
                switch (axis)
                {
                    case "Tilt": return TiltMotor_AbsPosition_Tb;
                    case "Lift": return LiftMotor_AbsPosition_Tb;
                    case "Span": return SpanMotor_AbsPosition_Tb;
                }
            }
            else	// 相对位移 TextBox
            {
                switch (axis)
                {
                    case "Tilt": return TiltMotor_RecPosition_Tb;
                    case "Lift": return LiftMotor_RecPosition_Tb;
                    case "Span": return SpanMotor_RecPosition_Tb;
                }
            }
            return null;
        }

        private static bool TryParseMotorFloat(string text, out float value)
        {
            var s = text.Trim();	// 去空白
            return float.TryParse(s, NumberStyles.Float, CultureInfo.InvariantCulture, out value)	// 不变文化
                   || float.TryParse(s, NumberStyles.Float, CultureInfo.CurrentCulture, out value);	// 当前文化兜底
        }

        /// <summary>Tilt 位置 0–100；Lift -20–210；Span 不校验范围。</summary>
        private static string ValidateMotorTarget(string axis, float value, bool isAbs)
        {
            if (!isAbs) return null;	// 相对位移不校验范围
            if (axis == "Tilt")
            {
                if (value < 0f || value > 100f)
                    return "Tilt 绝对位置须在 0～100 范围内。";
            }
            else if (axis == "Lift")
            {
                if (value < -20f || value > 210f)
                    return "Lift 绝对位置须在 -20～210 范围内。";
            }
            return null;	// Span 绝对无范围限制
        }

        private static float ClampTiltPos(float v)
        {
            if (v < 0f) return 0f;	// 下限 0
            if (v > 100f) return 100f;	// 上限 100
            return v;
        }

        private static float ClampLiftPos(float v)
        {
            if (v < -20f) return -20f;	// 下限 -20
            if (v > 210f) return 210f;	// 上限 210
            return v;
        }

        private void PulseBool(Action setTrue)
        {
            setTrue();	// 仅发送一次 True，复位交由 PLC 处理
            WriteManualToPlc();
        }

        #endregion

        #region 统一调度 — 按下全写、松开只清电机

        private bool AnyUnifiedSchedDeviceChecked()
        {
            foreach (var row in _unifiedSchedByPlt)	// 四工位设备行
            {
                foreach (var cb in row)	// 每工位 10 项
                {
                    if (cb.IsChecked == true)
                        return true;	// 任一项勾选即可执行
                }
            }

            return UnifiedSched_MotorTilt_Cb.IsChecked == true	// 电机 Tilt
                   || UnifiedSched_MotorLift_Cb.IsChecked == true	// 电机 Lift
                   || UnifiedSched_MotorSpan_Cb.IsChecked == true;	// 电机 Span
        }

        /// <summary>仅对勾选项写入 <see cref="Com_Manual"/>[0]：阀、气缸、模拟量、电机点动。</summary>
        private void ApplyUnifiedSchedule(bool forward, AdsService.Manual_ADS m)
        {
            float ao = forward ? UnifiedSchedAoForward : UnifiedSchedAoReverse;	// 正向 100 / 反向 0

            for (int pi = 0; pi < 4; pi++)	// PLT1～4
            {
                int plt = pi + 1;	// 台号 1～4
                var row = _unifiedSchedByPlt[pi];	// 当前工位 CheckBox 行

                for (int vi = 0; vi < 6; vi++)	// 六个单控阀
                {
                    if (row[vi].IsChecked == true)
                        ManualPlcWriteHelper.SetValveSwitch(m, plt, UnifiedSchedValveKeys[vi], forward);	// 正向开阀 true / 反向关阀 false
                }

                if (row[6].IsChecked == true)
                    SetChuckSwitches(m, plt, 1, openCoil: forward, closeCoil: !forward);	// Chuck1：正向开气缸 / 反向关气缸
                if (row[7].IsChecked == true)
                    SetChuckSwitches(m, plt, 2, openCoil: forward, closeCoil: !forward);	// Chuck2

                if (row[8].IsChecked == true)
                    SetUnifiedBallValveAo(m, plt, ao);	// 球阀开度 AO
                if (row[9].IsChecked == true)
                    SetUnifiedTemperatureAo(m, plt, ao);	// 温控 AO
            }

            bool tilt = UnifiedSched_MotorTilt_Cb.IsChecked == true;
            bool lift = UnifiedSched_MotorLift_Cb.IsChecked == true;
            bool span = UnifiedSched_MotorSpan_Cb.IsChecked == true;
            SetUnifiedScheduleMotorJogPressed(m, tilt, lift, span, forward);	// 勾选轴写 Jogfor 或 Jogback
        }

        private static void SetUnifiedBallValveAo(AdsService.Manual_ADS m, int plt, float value)
        {
            switch (plt)	// 按工位写球阀开度手动设定
            {
                case 1: m.PLT1_BallValveOpening_ManualControl = value; break;
                case 2: m.PLT2_BallValveOpening_ManualControl = value; break;
                case 3: m.PLT3_BallValveOpening_ManualControl = value; break;
                case 4: m.PLT4_BallValveOpening_ManualControl = value; break;
            }
        }

        private static void SetUnifiedTemperatureAo(AdsService.Manual_ADS m, int plt, float value)
        {
            switch (plt)	// 按工位写温控手动设定
            {
                case 1: m.PLT1_TemperatureControl_ManualControl = value; break;
                case 2: m.PLT2_TemperatureControl_ManualControl = value; break;
                case 3: m.PLT3_TemperatureControl_ManualControl = value; break;
                case 4: m.PLT4_TemperatureControl_ManualControl = value; break;
            }
        }

        private static void SetUnifiedScheduleMotorJogPressed(AdsService.Manual_ADS m, bool tilt, bool lift, bool span, bool forward)
        {
            if (tilt)	// Tilt 参与
            {
                if (forward) { m.TiltMotor_Jogfor = true; m.TiltMotor_Jogback = false; }	// 正转
                else { m.TiltMotor_Jogback = true; m.TiltMotor_Jogfor = false; }	// 反转
            }

            if (lift)
            {
                if (forward) { m.LiftMotor_Jogfor = true; m.LiftMotor_Jogback = false; }
                else { m.LiftMotor_Jogback = true; m.LiftMotor_Jogfor = false; }
            }

            if (span)
            {
                if (forward) { m.SpanMotor_Jogfor = true; m.SpanMotor_Jogback = false; }
                else { m.SpanMotor_Jogback = true; m.SpanMotor_Jogfor = false; }
            }
        }

        private static void ClearUnifiedScheduleMotorJogs(AdsService.Manual_ADS m, bool tilt, bool lift, bool span)
        {
            if (tilt) m.TiltMotor_Jogfor = m.TiltMotor_Jogback = false;	// 松手只清参与轴
            if (lift) m.LiftMotor_Jogfor = m.LiftMotor_Jogback = false;
            if (span) m.SpanMotor_Jogfor = m.SpanMotor_Jogback = false;
        }

        private void UnifiedSchedule_Forward_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            UnifiedSchedule_Execute_PreviewMouseDown(sender, e, forward: true);	// 正向执行入口
        }

        private void UnifiedSchedule_Reverse_PreviewMouseDown(object sender, MouseButtonEventArgs e)
        {
            UnifiedSchedule_Execute_PreviewMouseDown(sender, e, forward: false);	// 反向执行入口
        }

        private void UnifiedSchedule_Execute_PreviewMouseDown(object sender, MouseButtonEventArgs e, bool forward)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            if (!CanWriteManual()) return;
            if (!(sender is Button btn)) return;

            if (!AnyUnifiedSchedDeviceChecked())	// 无勾选则提示
            {
                MessageBox.Show("请至少勾选一项参与设备（阀、气缸、模拟量或电机轴）。", "统一调度", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!btn.IsMouseCaptured)
                btn.CaptureMouse();	// 保证松手/失捕能收尾

            _unifiedSchedExecMotorTilt = UnifiedSched_MotorTilt_Cb.IsChecked == true;	// 快照：松手清哪些轴
            _unifiedSchedExecMotorLift = UnifiedSched_MotorLift_Cb.IsChecked == true;
            _unifiedSchedExecMotorSpan = UnifiedSched_MotorSpan_Cb.IsChecked == true;

            var m = Com_Manual[0];
            ApplyUnifiedSchedule(forward, m);	// 内存中按勾选写阀/缸/AO/电机

            if (TryWriteManualToPlc(out Exception ex, showMessageOnFailure: false))	// 按下整包下发
            {
                _unifiedSchedExecuteHoldActive = true;	// 成功则松手时要清电机 Jog
                e.Handled = true;
                return;
            }

            if (_unifiedSchedExecMotorTilt || _unifiedSchedExecMotorLift || _unifiedSchedExecMotorSpan)	// 方案 1-A：仅回滚电机点动
            {
                ClearUnifiedScheduleMotorJogs(m, _unifiedSchedExecMotorTilt, _unifiedSchedExecMotorLift, _unifiedSchedExecMotorSpan);
                TryWriteManualToPlc(out Exception exRecover, showMessageOnFailure: false);	// 静默再写
                string msg = "写入手动结构体失败（统一调度·按下）: " + ex.Message;
                if (exRecover != null)
                    msg += Environment.NewLine + "尝试将电机点动恢复为 False 后再次写入仍失败: " + exRecover.Message;
                else
                    msg += Environment.NewLine + "已将电机点动位恢复为 False，并已尝试下发。（阀/气缸/模拟量未回滚）";
                MessageBox.Show(msg, "ADS", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show("写入手动结构体失败（统一调度·按下）: " + ex.Message, "ADS", MessageBoxButton.OK, MessageBoxImage.Warning);	// 无电机勾选则只报一次
            }

            if (btn.IsMouseCaptured)
                btn.ReleaseMouseCapture();	// 失败不进入 hold 状态
            e.Handled = true;
        }

        private void UnifiedSchedule_Execute_PreviewMouseUp(object sender, MouseButtonEventArgs e)
        {
            if (e.ChangedButton != MouseButton.Left) return;
            if (!(sender is Button btn)) return;
            if (btn.IsMouseCaptured)
                btn.ReleaseMouseCapture();

            if (!_unifiedSchedExecuteHoldActive)	// 未成功按下则无需清电机
            {
                e.Handled = true;
                return;
            }

            _unifiedSchedExecuteHoldActive = false;	// 结束本次按住会话
            if (CanWriteManual())
            {
                var m = Com_Manual[0];
                ClearUnifiedScheduleMotorJogs(m, _unifiedSchedExecMotorTilt, _unifiedSchedExecMotorLift, _unifiedSchedExecMotorSpan);	// 只清电机 Jog
                WriteManualToPlc();	// 阀/缸/AO 保持按下时的值
            }

            e.Handled = true;
        }

        private void UnifiedSchedule_Execute_LostMouseCapture(object sender, MouseEventArgs e)
        {
            if (!_unifiedSchedExecuteHoldActive) return;	// 未在成功按住中则忽略
            _unifiedSchedExecuteHoldActive = false;
            if (!CanWriteManual()) return;
            var m = Com_Manual[0];
            ClearUnifiedScheduleMotorJogs(m, _unifiedSchedExecMotorTilt, _unifiedSchedExecMotorLift, _unifiedSchedExecMotorSpan);	// 拖出按钮也停电机
            WriteManualToPlc();
        }

        #endregion

        private static void SetCheckBoxes(CheckBox[] boxes, bool value)
        {
            foreach (var cb in boxes)
                cb.IsChecked = value;	// 批量勾选/清空
        }

        private void SetAllUnifiedDeviceChecks(bool value)
        {
            foreach (var plt in _unifiedSchedByPlt)
                SetCheckBoxes(plt, value);	// 四工位各 10 项
            UnifiedSched_MotorTilt_Cb.IsChecked = value;	// 电机三轴
            UnifiedSched_MotorLift_Cb.IsChecked = value;
            UnifiedSched_MotorSpan_Cb.IsChecked = value;
        }

        private static int ParsePltIndexFromTag(object sender)
        {
            var tag = ((FrameworkElement)sender).Tag;	// 按钮 Tag：1～4
            return Convert.ToInt32(tag, CultureInfo.InvariantCulture);
        }

        private void UnifiedSched_SelectAll_Click(object sender, RoutedEventArgs e) => SetAllUnifiedDeviceChecks(true);	// 全部勾选

        private void UnifiedSched_ClearAll_Click(object sender, RoutedEventArgs e) => SetAllUnifiedDeviceChecks(false);	// 全部清空

        private void UnifiedSched_PltSelectAll_Click(object sender, RoutedEventArgs e)
        {
            int plt = ParsePltIndexFromTag(sender);	// 本工位台号
            if (plt >= 1 && plt <= 4)
                SetCheckBoxes(_unifiedSchedByPlt[plt - 1], true);	// 仅该工位 10 项全选
        }

        private void UnifiedSched_PltClearAll_Click(object sender, RoutedEventArgs e)
        {
            int plt = ParsePltIndexFromTag(sender);
            if (plt >= 1 && plt <= 4)
                SetCheckBoxes(_unifiedSchedByPlt[plt - 1], false);	// 仅该工位 10 项全清
        }
    }
}
