using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using System.Windows.Threading;
using WpfApp1.Models;
using WpfApp1.Services.ADS;

namespace WpfApp1.Pages
{
    /// <summary>
    /// IoPage：数字量 DI/DO、模拟量 AI/AO、设备监控 Tab（PLT1–PLT4）与 <see cref="AdsStruct.SystemState_WPF"/> 的绑定。
    /// </summary>
    /// <remarks>
    /// <para>
    /// 数据流：MainWindow 定时 ReadAny 写入 <c>Com_SystemState</c>（<see cref="AdsService.SystemState_ADS"/>），
    /// 再经 <c>PropertySyncHelper.SyncProperties</c> 同步到 <c>AdsService.Current_SystemState</c>（本页读取的 WPF 模型）。
    /// 本页故意读 WPF 模型而非 ADS 结构体，与界面绑定层一致，且使用 <see cref="PropertyInfo"/> 缓存。
    /// </para>
    /// <para>
    /// 数字量为 <c>bool</c>；模拟量为 <c>float</c>（IO 监控 Tab 的 AI/AO 网格等），数值字符串用不变文化格式化。
    /// </para>
    /// <para>
    /// 「设备监控」Tab 展示 PLT1–PLT4；PLT1 伺服 Tilt/Lift/Span 已接入 <see cref="AdsStruct.DevicePerameter_WPF"/>，PLT2–PLT4 伺服仍为占位。
    /// 气缸 DO 输出三态（开 / 无状态 / 关）仅由开、关两路 DO 在定时器内高亮显示（与 DI 无关）。
    /// </para>
    /// </remarks>
    public partial class IoPage : UserControl
    {
        /// <summary>DI/DO 刷新周期；与 MainWindow 读 PLC 周期解耦，略慢以减少 UI 工作量。</summary>
        private readonly DispatcherTimer _ioRefreshTimer;

        /// <summary>PLC 属性名 → 面板标签（如 DI00），便于对照电气图纸阅读与修改。</summary>
        private readonly IReadOnlyDictionary<string, string> _diPropertyToLabelMap;
        private readonly IReadOnlyDictionary<string, string> _doPropertyToLabelMap;

        private readonly IReadOnlyDictionary<string, Ellipse> _diLabelToEllipseMap;
        private readonly IReadOnlyDictionary<string, Ellipse> _doLabelToEllipseMap;

        /// <summary>构造时解析一次：属性 getter + 对应 Ellipse，定时器内不再做 GetProperty 查找。</summary>
        private readonly IReadOnlyList<DigitalIndicatorBinding> _diBindings;
        private readonly IReadOnlyList<DigitalIndicatorBinding> _doBindings;

        /// <summary>模拟量：<see cref="PropertyInfo"/> + <see cref="TextBlock"/>，仅在格式化文本变化时赋值。</summary>
        private readonly IReadOnlyList<AnalogTextBinding> _aiTextBindings;
        private readonly IReadOnlyList<AnalogTextBinding> _aoTextBindings;
        private readonly IReadOnlyList<AnalogTextBinding> _extraAnalogTextBindings;

        /// <summary>设备监控 Tab：Ellipse 名称为 DevMon_ + 属性名，对应各 PLT 的 DI/DO。</summary>
        private readonly IReadOnlyList<DigitalIndicatorBinding> _deviceMonitorDigitalBindings;

        /// <summary>设备监控 Tab：TextBlock 名称为 DevMonA_ + 属性名，对应各 PLT 的 AI/AO。</summary>
        private readonly IReadOnlyList<AnalogTextBinding> _deviceMonitorAnalogBindings;

        /// <summary>设备监控气缸 DO 三态标签：<c>DevMonC_PLTx_Chuckn_Lbl*</c>，仅由 Open/Close DO 决定高亮。</summary>
        private readonly IReadOnlyList<CylinderDoTriStateBinding> _deviceMonitorCylinderDoTriStateBindings;

        /// <summary>伺服轴模拟量绑定：位置、速度（float → TextBlock），数据源 <see cref="AdsStruct.DevicePerameter_WPF"/>。</summary>
        private readonly IReadOnlyList<ServoAnalogBinding> _servoAnalogBindings;

        /// <summary>伺服轴数字量绑定：使能信号（bool → Ellipse + TextBlock），数据源 <see cref="AdsStruct.DevicePerameter_WPF"/>。</summary>
        private readonly IReadOnlyList<ServoDigitalBinding> _servoDigitalBindings;

        public IoPage()
        {
            InitializeComponent();

            // 先建立「标签 → 控件」，再建立「PLC 属性名 → 标签」，最后解析为可刷新的绑定列表。
            _diLabelToEllipseMap = BuildDiLabelToEllipseMap();
            _doLabelToEllipseMap = BuildDoLabelToEllipseMap();
            _diPropertyToLabelMap = BuildDiPropertyToLabelMap();
            _doPropertyToLabelMap = BuildDoPropertyToLabelMap();

            _diBindings = BuildCachedDigitalBindings(_diPropertyToLabelMap, _diLabelToEllipseMap);
            _doBindings = BuildCachedDigitalBindings(_doPropertyToLabelMap, _doLabelToEllipseMap);

            _aiTextBindings = BuildAnalogTextBindings(CreateAiAnalogSpecs());
            _aoTextBindings = BuildAnalogTextBindings(CreateAoAnalogSpecs());
            _extraAnalogTextBindings = BuildAnalogTextBindings(CreateExtraAnalogSpecs());

            _deviceMonitorDigitalBindings = BuildDeviceMonitorDigitalBindings();
            _deviceMonitorAnalogBindings = BuildAnalogTextBindings(CreateDeviceMonitorAnalogSpecs());
            _deviceMonitorCylinderDoTriStateBindings = BuildDeviceMonitorCylinderDoTriStateBindings();

            _servoAnalogBindings = BuildServoAnalogBindings();
            _servoDigitalBindings = BuildServoDigitalBindings();

            _ioRefreshTimer = new DispatcherTimer
            {
                Interval = TimeSpan.FromMilliseconds(200)
            };
            _ioRefreshTimer.Tick += OnIoRefreshTimerTick;

            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _ioRefreshTimer.Start();
        }

        private void OnUnloaded(object sender, RoutedEventArgs e)
        {
            _ioRefreshTimer.Stop();
        }

        /// <summary>
        /// 在 UI 线程拉取当前 <see cref="AdsStruct.SystemState_WPF"/> 快照并刷新 DI/DO、模拟量与附加显示。
        /// </summary>
        private void OnIoRefreshTimerTick(object sender, EventArgs e)
        {
            var state = GetCurrentSystemStateWpf();
            if (state == null)
            {
                return;
            }

            UpdateDigitalBindings(state, _diBindings);
            UpdateDigitalBindings(state, _doBindings);
            UpdateAnalogTextBindings(state, _aiTextBindings);
            UpdateAnalogTextBindings(state, _aoTextBindings);
            UpdateAnalogTextBindings(state, _extraAnalogTextBindings);
            UpdateDigitalBindings(state, _deviceMonitorDigitalBindings);
            UpdateAnalogTextBindings(state, _deviceMonitorAnalogBindings);
            UpdateDeviceMonitorCylinderDoTriStateLabels(state, _deviceMonitorCylinderDoTriStateBindings);

            UpdateServoAnalogBindings();
            UpdateServoDigitalBindings();
        }

        /// <summary>取已同步到界面的 WPF 状态对象（与 MainWindow 中 Sync 目标一致）。</summary>
        private static AdsStruct.SystemState_WPF GetCurrentSystemStateWpf()
        {
            if (AdsService.Current_SystemState == null || AdsService.Current_SystemState.Count == 0)
            {
                return null;
            }

            return AdsService.Current_SystemState[0];
        }

        /// <summary>
        /// 根据缓存的 <see cref="PropertyInfo"/> 读 bool，仅在值变化时改 <see cref="Shape.Fill"/>，减少无效重绘。
        /// </summary>
        private static void UpdateDigitalBindings(
            AdsStruct.SystemState_WPF state,
            IReadOnlyList<DigitalIndicatorBinding> bindings)
        {
            for (int i = 0; i < bindings.Count; i++)
            {
                DigitalIndicatorBinding b = bindings[i];
                bool isOn = (bool)(b.Property.GetValue(state) ?? false);
                if (b.LastValue == isOn)
                {
                    continue;
                }

                b.LastValue = isOn;
                b.Indicator.Fill = isOn ? Brushes.LimeGreen : Brushes.LightGray;
            }
        }

        /// <summary>
        /// 读 <c>float</c> 属性并更新 <see cref="TextBlock.Text"/>；与上次显示字符串相同则跳过。
        /// </summary>
        private static void UpdateAnalogTextBindings(
            AdsStruct.SystemState_WPF state,
            IReadOnlyList<AnalogTextBinding> bindings)
        {
            for (int i = 0; i < bindings.Count; i++)
            {
                AnalogTextBinding b = bindings[i];
                object raw = b.Property.GetValue(state);
                float v = raw is float f ? f : 0f;
                if (float.IsNaN(v) || float.IsInfinity(v))
                {
                    v = 0f;
                }

                string text = string.Format(CultureInfo.InvariantCulture, "{0:" + b.NumberFormat + "}{1}", v, b.Suffix);
                if (text == b.LastText)
                {
                    continue;
                }

                b.LastText = text;
                b.Target.Text = text;
            }
        }

        /// <summary>
        /// IO 监控 AI：全局 1-8/9-16/17-24/25-32 对应 PLT1-4；每平台前 4 路为原 AI，第 5 路为浴槽温度；第 6-8 路无 PLC 字段不绑定。
        /// </summary>
        private static AnalogChannelSpec[] CreateAiAnalogSpecs()
        {
            int Base(int plt1Based) => (plt1Based - 1) * 8;
            return new[]
            {
                new AnalogChannelSpec("PLT1_ChuckOverhang", "AnalogInput" + Base(1), "F2", " mm"),
                new AnalogChannelSpec("PLT1_EpeakLevel", "AnalogInput" + (Base(1) + 1), "F2", string.Empty),
                new AnalogChannelSpec("PLT1_SacInletFlow", "AnalogInput" + (Base(1) + 2), "F2", " L/min"),
                new AnalogChannelSpec("PLT1_BathFlow", "AnalogInput" + (Base(1) + 3), "F2", " L/min"),
                new AnalogChannelSpec("PLT1_BathTemperatureSensor", "AnalogInput" + (Base(1) + 4), "F1", " °C"),
                new AnalogChannelSpec("PLT2_ChuckOverhang", "AnalogInput" + Base(2), "F2", " mm"),
                new AnalogChannelSpec("PLT2_EpeakLevel", "AnalogInput" + (Base(2) + 1), "F2", string.Empty),
                new AnalogChannelSpec("PLT2_SacInletFlow", "AnalogInput" + (Base(2) + 2), "F2", " L/min"),
                new AnalogChannelSpec("PLT2_BathFlow", "AnalogInput" + (Base(2) + 3), "F2", " L/min"),
                new AnalogChannelSpec("PLT2_BathTemperatureSensor", "AnalogInput" + (Base(2) + 4), "F1", " °C"),
                new AnalogChannelSpec("PLT3_ChuckOverhang", "AnalogInput" + Base(3), "F2", " mm"),
                new AnalogChannelSpec("PLT3_EpeakLevel", "AnalogInput" + (Base(3) + 1), "F2", string.Empty),
                new AnalogChannelSpec("PLT3_SacInletFlow", "AnalogInput" + (Base(3) + 2), "F2", " L/min"),
                new AnalogChannelSpec("PLT3_BathFlow", "AnalogInput" + (Base(3) + 3), "F2", " L/min"),
                new AnalogChannelSpec("PLT3_BathTemperatureSensor", "AnalogInput" + (Base(3) + 4), "F1", " °C"),
                new AnalogChannelSpec("PLT4_ChuckOverhang", "AnalogInput" + Base(4), "F2", " mm"),
                new AnalogChannelSpec("PLT4_EpeakLevel", "AnalogInput" + (Base(4) + 1), "F2", string.Empty),
                new AnalogChannelSpec("PLT4_SacInletFlow", "AnalogInput" + (Base(4) + 2), "F2", " L/min"),
                new AnalogChannelSpec("PLT4_BathFlow", "AnalogInput" + (Base(4) + 3), "F2", " L/min"),
                new AnalogChannelSpec("PLT4_BathTemperatureSensor", "AnalogInput" + (Base(4) + 4), "F1", " °C")
            };
        }

        /// <summary>IO 监控 AO：全局 1-4/5-8/9-12/13-16 对应 PLT1-4；每平台 1 球阀、2 温控、3 浴液液位；第 4 路预留不绑定。</summary>
        private static AnalogChannelSpec[] CreateAoAnalogSpecs()
        {
            int Base(int plt1Based) => (plt1Based - 1) * 4;
            return new[]
            {
                new AnalogChannelSpec("PLT1_BallValveOpening", "AnalogOutput" + Base(1), "F1", " %"),
                new AnalogChannelSpec("PLT1_TemperatureControl", "AnalogOutput" + (Base(1) + 1), "F1", " °C"),
                new AnalogChannelSpec("PLT1_BathLevelControl", "AnalogOutput" + (Base(1) + 2), "F2", string.Empty),
                new AnalogChannelSpec("PLT2_BallValveOpening", "AnalogOutput" + Base(2), "F1", " %"),
                new AnalogChannelSpec("PLT2_TemperatureControl", "AnalogOutput" + (Base(2) + 1), "F1", " °C"),
                new AnalogChannelSpec("PLT2_BathLevelControl", "AnalogOutput" + (Base(2) + 2), "F2", string.Empty),
                new AnalogChannelSpec("PLT3_BallValveOpening", "AnalogOutput" + Base(3), "F1", " %"),
                new AnalogChannelSpec("PLT3_TemperatureControl", "AnalogOutput" + (Base(3) + 1), "F1", " °C"),
                new AnalogChannelSpec("PLT3_BathLevelControl", "AnalogOutput" + (Base(3) + 2), "F2", string.Empty),
                new AnalogChannelSpec("PLT4_BallValveOpening", "AnalogOutput" + Base(4), "F1", " %"),
                new AnalogChannelSpec("PLT4_TemperatureControl", "AnalogOutput" + (Base(4) + 1), "F1", " °C"),
                new AnalogChannelSpec("PLT4_BathLevelControl", "AnalogOutput" + (Base(4) + 2), "F2", string.Empty)
            };
        }

        /// <summary>原设备 Tab 上的流量计/伺服卡片已移除；无附加 TextBlock 绑定项。</summary>
        private static AnalogChannelSpec[] CreateExtraAnalogSpecs()
        {
            return Array.Empty<AnalogChannelSpec>();
        }

        /// <summary>设备监控 Tab：各 PLT 的 AI（含浴槽温度）与 AO（含浴液液位）。控件名 DevMonA_ + 属性名。</summary>
        private static AnalogChannelSpec[] CreateDeviceMonitorAnalogSpecs()
        {
            return new[]
            {
                new AnalogChannelSpec("PLT1_ChuckOverhang", "DevMonA_PLT1_ChuckOverhang", "F2", " mm"),
                new AnalogChannelSpec("PLT1_EpeakLevel", "DevMonA_PLT1_EpeakLevel", "F2", string.Empty),
                new AnalogChannelSpec("PLT1_SacInletFlow", "DevMonA_PLT1_SacInletFlow", "F2", " L/min"),
                new AnalogChannelSpec("PLT1_BathFlow", "DevMonA_PLT1_BathFlow", "F2", " L/min"),
                new AnalogChannelSpec("PLT1_BathTemperatureSensor", "DevMonA_PLT1_BathTemperatureSensor", "F1", " °C"),
                new AnalogChannelSpec("PLT1_BallValveOpening", "DevMonA_PLT1_BallValveOpening", "F1", " %"),
                new AnalogChannelSpec("PLT1_TemperatureControl", "DevMonA_PLT1_TemperatureControl", "F1", " °C"),
                new AnalogChannelSpec("PLT1_BathLevelControl", "DevMonA_PLT1_BathLevelControl", "F2", string.Empty),
                new AnalogChannelSpec("PLT2_ChuckOverhang", "DevMonA_PLT2_ChuckOverhang", "F2", " mm"),
                new AnalogChannelSpec("PLT2_EpeakLevel", "DevMonA_PLT2_EpeakLevel", "F2", string.Empty),
                new AnalogChannelSpec("PLT2_SacInletFlow", "DevMonA_PLT2_SacInletFlow", "F2", " L/min"),
                new AnalogChannelSpec("PLT2_BathFlow", "DevMonA_PLT2_BathFlow", "F2", " L/min"),
                new AnalogChannelSpec("PLT2_BathTemperatureSensor", "DevMonA_PLT2_BathTemperatureSensor", "F1", " °C"),
                new AnalogChannelSpec("PLT2_BallValveOpening", "DevMonA_PLT2_BallValveOpening", "F1", " %"),
                new AnalogChannelSpec("PLT2_TemperatureControl", "DevMonA_PLT2_TemperatureControl", "F1", " °C"),
                new AnalogChannelSpec("PLT2_BathLevelControl", "DevMonA_PLT2_BathLevelControl", "F2", string.Empty),
                new AnalogChannelSpec("PLT3_ChuckOverhang", "DevMonA_PLT3_ChuckOverhang", "F2", " mm"),
                new AnalogChannelSpec("PLT3_EpeakLevel", "DevMonA_PLT3_EpeakLevel", "F2", string.Empty),
                new AnalogChannelSpec("PLT3_SacInletFlow", "DevMonA_PLT3_SacInletFlow", "F2", " L/min"),
                new AnalogChannelSpec("PLT3_BathFlow", "DevMonA_PLT3_BathFlow", "F2", " L/min"),
                new AnalogChannelSpec("PLT3_BathTemperatureSensor", "DevMonA_PLT3_BathTemperatureSensor", "F1", " °C"),
                new AnalogChannelSpec("PLT3_BallValveOpening", "DevMonA_PLT3_BallValveOpening", "F1", " %"),
                new AnalogChannelSpec("PLT3_TemperatureControl", "DevMonA_PLT3_TemperatureControl", "F1", " °C"),
                new AnalogChannelSpec("PLT3_BathLevelControl", "DevMonA_PLT3_BathLevelControl", "F2", string.Empty),
                new AnalogChannelSpec("PLT4_ChuckOverhang", "DevMonA_PLT4_ChuckOverhang", "F2", " mm"),
                new AnalogChannelSpec("PLT4_EpeakLevel", "DevMonA_PLT4_EpeakLevel", "F2", string.Empty),
                new AnalogChannelSpec("PLT4_SacInletFlow", "DevMonA_PLT4_SacInletFlow", "F2", " L/min"),
                new AnalogChannelSpec("PLT4_BathFlow", "DevMonA_PLT4_BathFlow", "F2", " L/min"),
                new AnalogChannelSpec("PLT4_BathTemperatureSensor", "DevMonA_PLT4_BathTemperatureSensor", "F1", " °C"),
                new AnalogChannelSpec("PLT4_BallValveOpening", "DevMonA_PLT4_BallValveOpening", "F1", " %"),
                new AnalogChannelSpec("PLT4_TemperatureControl", "DevMonA_PLT4_TemperatureControl", "F1", " °C"),
                new AnalogChannelSpec("PLT4_BathLevelControl", "DevMonA_PLT4_BathLevelControl", "F2", string.Empty)
            };
        }

        /// <summary>设备监控 Tab 上 Ellipse 的 x:Name 约定为 <c>DevMon_</c> + 与 WPF 模型相同的 bool 属性名。</summary>
        private List<DigitalIndicatorBinding> BuildDeviceMonitorDigitalBindings()
        {
            Type wpfStateType = typeof(AdsStruct.SystemState_WPF);
            string[] propertyNames =
            {
                "PLT1_Main_ValueSensor", "PLT1_Bath_ValueSensor", "PLT1_Ccr_ValueSensor", "PLT1_DiRinse_ValueSensor",
                "PLT1_SacAspirator_ValueSensor", "PLT1_SacInlet_ValueSensor", "PLT1_Chuck1_OpenSensor", "PLT1_Chuck1_CloseSensor",
                "PLT1_Chuck2_OpenSensor", "PLT1_Chuck2_CloseSensor",
                "PLT1_Main_Value", "PLT1_Bath_Value", "PLT1_Ccr_Value", "PLT1_DiRinse_Value",
                "PLT1_SacAspirator_Value", "PLT1_SacInlet_Value", "PLT1_Chuck1_Open", "PLT1_Chuck1_Close",
                "PLT1_Chuck2_Open", "PLT1_Chuck2_Close",
                "PLT2_Main_ValueSensor", "PLT2_Bath_ValueSensor", "PLT2_Ccr_ValueSensor", "PLT2_DiRinse_ValueSensor",
                "PLT2_SacAspirator_ValueSensor", "PLT2_SacInlet_ValueSensor", "PLT2_Chuck1_OpenSensor", "PLT2_Chuck1_CloseSensor",
                "PLT2_Chuck2_OpenSensor", "PLT2_Chuck2_CloseSensor",
                "PLT2_Main_Value", "PLT2_Bath_Value", "PLT2_Ccr_Value", "PLT2_DiRinse_Value",
                "PLT2_SacAspirator_Value", "PLT2_SacInlet_Value", "PLT2_Chuck1_Open", "PLT2_Chuck1_Close",
                "PLT2_Chuck2_Open", "PLT2_Chuck2_Close",
                "PLT3_Main_ValueSensor", "PLT3_Bath_ValueSensor", "PLT3_Ccr_ValueSensor", "PLT3_DiRinse_ValueSensor",
                "PLT3_SacAspirator_ValueSensor", "PLT3_SacInlet_ValueSensor", "PLT3_Chuck1_OpenSensor", "PLT3_Chuck1_CloseSensor",
                "PLT3_Chuck2_OpenSensor", "PLT3_Chuck2_CloseSensor",
                "PLT3_Main_Value", "PLT3_Bath_Value", "PLT3_Ccr_Value", "PLT3_DiRinse_Value",
                "PLT3_SacAspirator_Value", "PLT3_SacInlet_Value", "PLT3_Chuck1_Open", "PLT3_Chuck1_Close",
                "PLT3_Chuck2_Open", "PLT3_Chuck2_Close",
                "PLT4_Main_ValueSensor", "PLT4_Bath_ValueSensor", "PLT4_Ccr_ValueSensor", "PLT4_DiRinse_ValueSensor",
                "PLT4_SacAspirator_ValueSensor", "PLT4_SacInlet_ValueSensor", "PLT4_Chuck1_OpenSensor", "PLT4_Chuck1_CloseSensor",
                "PLT4_Chuck2_OpenSensor", "PLT4_Chuck2_CloseSensor",
                "PLT4_Main_Value", "PLT4_Bath_Value", "PLT4_Ccr_Value", "PLT4_DiRinse_Value",
                "PLT4_SacAspirator_Value", "PLT4_SacInlet_Value", "PLT4_Chuck1_Open", "PLT4_Chuck1_Close",
                "PLT4_Chuck2_Open", "PLT4_Chuck2_Close"
            };

            var list = new List<DigitalIndicatorBinding>(propertyNames.Length);
            for (int i = 0; i < propertyNames.Length; i++)
            {
                string propertyName = propertyNames[i];
                string elementName = "DevMon_" + propertyName;
                Ellipse ellipse = FindName(elementName) as Ellipse;
                if (ellipse == null)
                {
                    TraceBindingIssueOnce($"IoPage: 设备监控未找到 Ellipse [{elementName}]，属性 [{propertyName}] 已跳过。");
                    continue;
                }

                PropertyInfo prop = wpfStateType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
                if (prop == null || prop.PropertyType != typeof(bool))
                {
                    TraceBindingIssueOnce($"IoPage: 设备监控类型 {wpfStateType.Name} 上不存在 bool 属性 [{propertyName}]，已跳过。");
                    continue;
                }

                list.Add(new DigitalIndicatorBinding(prop, ellipse));
            }

            return list;
        }

        private List<CylinderDoTriStateBinding> BuildDeviceMonitorCylinderDoTriStateBindings()
        {
            Type wpfStateType = typeof(AdsStruct.SystemState_WPF);
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;
            var list = new List<CylinderDoTriStateBinding>(8);

            for (int plt = 1; plt <= 4; plt++)
            {
                for (int chuck = 1; chuck <= 2; chuck++)
                {
                    string pfx = "DevMonC_PLT" + plt + "_Chuck" + chuck + "_Lbl";
                    TextBlock lblOpen = FindName(pfx + "Open") as TextBlock;
                    TextBlock lblNeutral = FindName(pfx + "Neutral") as TextBlock;
                    TextBlock lblClose = FindName(pfx + "Close") as TextBlock;
                    if (lblOpen == null || lblNeutral == null || lblClose == null)
                    {
                        TraceBindingIssueOnce($"IoPage: 设备监控未找到气缸三态标签 [{pfx}*]，已跳过。");
                        continue;
                    }

                    string propPrefix = "PLT" + plt + "_Chuck" + chuck + "_";
                    PropertyInfo openDo = wpfStateType.GetProperty(propPrefix + "Open", flags);
                    PropertyInfo closeDo = wpfStateType.GetProperty(propPrefix + "Close", flags);
                    if (openDo == null || closeDo == null
                        || openDo.PropertyType != typeof(bool) || closeDo.PropertyType != typeof(bool))
                    {
                        TraceBindingIssueOnce($"IoPage: 气缸 DO 反射不完整 PLT{plt} Chuck{chuck}，已跳过。");
                        continue;
                    }

                    list.Add(new CylinderDoTriStateBinding(lblOpen, lblNeutral, lblClose, openDo, closeDo));
                }
            }

            return list;
        }

        /// <summary>0=开 1=无状态 2=关 3=两路 DO 同时 true 异常。</summary>
        private static int GetCylinderDoTriStateKey(bool openDo, bool closeDo)
        {
            if (openDo && closeDo)
            {
                return 3;
            }

            if (openDo && !closeDo)
            {
                return 0;
            }

            if (!openDo && closeDo)
            {
                return 2;
            }

            return 1;
        }

        private static void ApplyCylinderDoTriStateLabels(TextBlock lblOpen, TextBlock lblNeutral, TextBlock lblClose, int key)
        {
            void SetInactive(TextBlock tb)
            {
                tb.FontWeight = FontWeights.Normal;
                tb.Foreground = CylinderLabelInactiveBrush;
            }

            void SetActive(TextBlock tb)
            {
                tb.FontWeight = FontWeights.Bold;
                tb.Foreground = CylinderLabelActiveBrush;
            }

            lblNeutral.Text = key == 3 ? "异常" : "无状态";

            SetInactive(lblOpen);
            SetInactive(lblNeutral);
            SetInactive(lblClose);

            switch (key)
            {
                case 0:
                    SetActive(lblOpen);
                    break;
                case 1:
                    SetActive(lblNeutral);
                    break;
                case 2:
                    SetActive(lblClose);
                    break;
                case 3:
                    lblNeutral.FontWeight = FontWeights.Bold;
                    lblNeutral.Foreground = CylinderLabelFaultBrush;
                    break;
            }
        }

        private static void UpdateDeviceMonitorCylinderDoTriStateLabels(
            AdsStruct.SystemState_WPF state,
            IReadOnlyList<CylinderDoTriStateBinding> bindings)
        {
            for (int i = 0; i < bindings.Count; i++)
            {
                CylinderDoTriStateBinding b = bindings[i];
                bool openDo = (bool)(b.OpenDoProperty.GetValue(state) ?? false);
                bool closeDo = (bool)(b.CloseDoProperty.GetValue(state) ?? false);
                int key = GetCylinderDoTriStateKey(openDo, closeDo);
                if (key == b.LastKey)
                {
                    continue;
                }

                b.LastKey = key;
                ApplyCylinderDoTriStateLabels(b.LblOpen, b.LblNeutral, b.LblClose, key);
            }
        }

        /// <summary>构建伺服模拟量绑定：Tilt/Lift/Span 的位置和速度 → 对应 TextBlock。</summary>
        private List<ServoAnalogBinding> BuildServoAnalogBindings()
        {
            Type servoType = typeof(AdsStruct.DevicePerameter_WPF);
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;

            var specs = new (string Prop, string ControlName, string Format, string Suffix)[]
            {
                ("Tilt_ActPosition", "DevMonS_PLT1_Tilt_Pos", "F2", ""),
                ("Tilt_ActVelocity", "DevMonS_PLT1_Tilt_Vel", "F2", ""),
                ("Lift_ActPosition", "DevMonS_PLT1_Lift_Pos", "F2", ""),
                ("Lift_ActVelocity", "DevMonS_PLT1_Lift_Vel", "F2", ""),
                ("Span_ActPosition", "DevMonS_PLT1_Span_Pos", "F2", ""),
                ("Span_ActVelocity", "DevMonS_PLT1_Span_Vel", "F2", ""),
            };

            var list = new List<ServoAnalogBinding>(specs.Length);
            for (int i = 0; i < specs.Length; i++)
            {
                var s = specs[i];
                TextBlock tb = FindName(s.ControlName) as TextBlock;
                if (tb == null)
                {
                    TraceBindingIssueOnce($"IoPage: 伺服模拟量未找到控件 [{s.ControlName}]，已跳过。");
                    continue;
                }

                PropertyInfo prop = servoType.GetProperty(s.Prop, flags);
                if (prop == null || prop.PropertyType != typeof(float))
                {
                    TraceBindingIssueOnce($"IoPage: 伺服类型上不存在 float 属性 [{s.Prop}]，已跳过。");
                    continue;
                }

                list.Add(new ServoAnalogBinding(prop, tb, s.Format, s.Suffix));
            }

            return list;
        }

        /// <summary>构建伺服数字量绑定：Tilt/Lift/Span 的使能信号 → Ellipse + TextBlock。</summary>
        private List<ServoDigitalBinding> BuildServoDigitalBindings()
        {
            Type servoType = typeof(AdsStruct.DevicePerameter_WPF);
            const BindingFlags flags = BindingFlags.Public | BindingFlags.Instance;

            var specs = new (string Prop, string EllipseName, string StatusName)[]
            {
                ("Tilt_EnableSign", "DevMonS_PLT1_Tilt_Enable", "DevMonS_PLT1_Tilt_Status"),
                ("Lift_EnableSign", "DevMonS_PLT1_Lift_Enable", "DevMonS_PLT1_Lift_Status"),
                ("Span_EnableSign", "DevMonS_PLT1_Span_Enable", "DevMonS_PLT1_Span_Status"),
            };

            var list = new List<ServoDigitalBinding>(specs.Length);
            for (int i = 0; i < specs.Length; i++)
            {
                var s = specs[i];
                Ellipse ellipse = FindName(s.EllipseName) as Ellipse;
                TextBlock statusTb = FindName(s.StatusName) as TextBlock;
                if (ellipse == null || statusTb == null)
                {
                    TraceBindingIssueOnce($"IoPage: 伺服数字量未找到控件 [{s.EllipseName}/{s.StatusName}]，已跳过。");
                    continue;
                }

                PropertyInfo prop = servoType.GetProperty(s.Prop, flags);
                if (prop == null || prop.PropertyType != typeof(bool))
                {
                    TraceBindingIssueOnce($"IoPage: 伺服类型上不存在 bool 属性 [{s.Prop}]，已跳过。");
                    continue;
                }

                list.Add(new ServoDigitalBinding(prop, ellipse, statusTb));
            }

            return list;
        }

        /// <summary>刷新伺服模拟量：读取 <see cref="AdsStruct.DevicePerameter_WPF"/> 属性，差分更新 TextBlock。</summary>
        private void UpdateServoAnalogBindings()
        {
            var servo = GetCurrentDevicePerameterWpf();
            if (servo == null)
            {
                return;
            }

            for (int i = 0; i < _servoAnalogBindings.Count; i++)
            {
                ServoAnalogBinding b = _servoAnalogBindings[i];
                object raw = b.Property.GetValue(servo);
                float v = raw is float f ? f : 0f;
                if (float.IsNaN(v) || float.IsInfinity(v))
                {
                    v = 0f;
                }

                string text = string.Format(CultureInfo.InvariantCulture, "{0:" + b.NumberFormat + "}{1}", v, b.Suffix);
                if (text == b.LastText)
                {
                    continue;
                }

                b.LastText = text;
                b.Target.Text = text;
            }
        }

        /// <summary>刷新伺服数字量：读取使能信号 bool，更新 Ellipse 颜色和状态文本。</summary>
        private void UpdateServoDigitalBindings()
        {
            var servo = GetCurrentDevicePerameterWpf();
            if (servo == null)
            {
                return;
            }

            for (int i = 0; i < _servoDigitalBindings.Count; i++)
            {
                ServoDigitalBinding b = _servoDigitalBindings[i];
                bool isOn = (bool)(b.Property.GetValue(servo) ?? false);
                if (b.LastValue == isOn)
                {
                    continue;
                }

                b.LastValue = isOn;
                b.Indicator.Fill = isOn ? Brushes.LimeGreen : Brushes.LightGray;
                b.StatusLabel.Text = isOn ? "使能" : "未使能";
            }
        }

        /// <summary>取已同步到界面的伺服参数 WPF 对象。</summary>
        private static AdsStruct.DevicePerameter_WPF GetCurrentDevicePerameterWpf()
        {
            if (AdsService.Current_DevicePerameter == null || AdsService.Current_DevicePerameter.Count == 0)
            {
                return null;
            }

            return AdsService.Current_DevicePerameter[0];
        }

        private static readonly SolidColorBrush CylinderLabelActiveBrush = FreezeBrush(0x00, 0x7A, 0xCC);
        private static readonly SolidColorBrush CylinderLabelInactiveBrush = FreezeBrush(0x88, 0x88, 0x88);
        private static readonly SolidColorBrush CylinderLabelFaultBrush = FreezeBrush(0xDC, 0x14, 0x3C);

        private static SolidColorBrush FreezeBrush(byte r, byte g, byte b)
        {
            var brush = new SolidColorBrush(Color.FromRgb(r, g, b));
            brush.Freeze();
            return brush;
        }

        private readonly struct AnalogChannelSpec
        {
            public AnalogChannelSpec(string propertyName, string controlName, string numberFormat, string suffix)
            {
                PropertyName = propertyName;
                ControlName = controlName;
                NumberFormat = numberFormat;
                Suffix = suffix;
            }

            public string PropertyName { get; }
            public string ControlName { get; }
            public string NumberFormat { get; }
            public string Suffix { get; }
        }

        /// <summary>解析模拟量绑定：要求目标为 <see cref="TextBlock"/>，属性为 <c>float</c>。</summary>
        private List<AnalogTextBinding> BuildAnalogTextBindings(IReadOnlyList<AnalogChannelSpec> specs)
        {
            Type wpfStateType = typeof(AdsStruct.SystemState_WPF);
            var list = new List<AnalogTextBinding>(specs.Count);

            for (int i = 0; i < specs.Count; i++)
            {
                AnalogChannelSpec s = specs[i];
                TextBlock textBlock = FindName(s.ControlName) as TextBlock;
                if (textBlock == null)
                {
                    TraceBindingIssueOnce($"IoPage: 未找到模拟量控件 [{s.ControlName}]，属性 [{s.PropertyName}] 已跳过。");
                    continue;
                }

                PropertyInfo prop = wpfStateType.GetProperty(s.PropertyName, BindingFlags.Public | BindingFlags.Instance);
                if (prop == null || prop.PropertyType != typeof(float))
                {
                    TraceBindingIssueOnce($"IoPage: 类型 {wpfStateType.Name} 上不存在 float 属性 [{s.PropertyName}]，已跳过。");
                    continue;
                }

                list.Add(new AnalogTextBinding(prop, textBlock, s.NumberFormat, s.Suffix));
            }

            return list;
        }

        /// <summary>
        /// 将 XAML 中 <c>DigitalInput0…63</c> 与电气行号标签对应：标签 = 前缀 + (index/8) + (index%8)，如 index=8 → DI10。
        /// </summary>
        private Dictionary<string, Ellipse> BuildDiLabelToEllipseMap()
        {
            var map = new Dictionary<string, Ellipse>();

            for (int index = 0; index < 64; index++)
            {
                Ellipse ellipse = FindName($"DigitalInput{index}") as Ellipse;
                if (ellipse == null)
                {
                    continue;
                }

                string label = GetDigitalLabel(index, "DI");
                map[label] = ellipse;
            }

            return map;
        }

        /// <summary>DO 与 DI 同构：DigitalOutput0…63 对应 DO 行号标签。</summary>
        private Dictionary<string, Ellipse> BuildDoLabelToEllipseMap()
        {
            var map = new Dictionary<string, Ellipse>();

            for (int index = 0; index < 64; index++)
            {
                Ellipse ellipse = FindName($"DigitalOutput{index}") as Ellipse;
                if (ellipse == null)
                {
                    continue;
                }

                string label = GetDigitalLabel(index, "DO");
                map[label] = ellipse;
            }

            return map;
        }

        /// <summary>行号由网格 index 推导，与 IoPage.xaml 中灯排列一致。</summary>
        private static string GetDigitalLabel(int index, string prefix)
        {
            int row = index / 8;
            int col = index % 8;
            return $"{prefix}{row}{col}";
        }

        /// <summary>
        /// DI：属性名带 <c>Sensor</c> 后缀。每平台 10 点：连续 8 个占一行，Chuck2 两个占下一行前两位（跳过该行的其余列）。
        /// PLT1→index 0–7、8–9；PLT2→16–23、24–25；PLT3→32–39、40–41；PLT4→48–55、56–57。
        /// </summary>
        private static Dictionary<string, string> BuildDiPropertyToLabelMap()
        {
            return new Dictionary<string, string>
            {
                ["PLT1_Main_ValueSensor"] = "DI00",
                ["PLT1_Bath_ValueSensor"] = "DI01",
                ["PLT1_Ccr_ValueSensor"] = "DI02",
                ["PLT1_DiRinse_ValueSensor"] = "DI03",
                ["PLT1_SacAspirator_ValueSensor"] = "DI04",
                ["PLT1_SacInlet_ValueSensor"] = "DI05",
                ["PLT1_Chuck1_OpenSensor"] = "DI06",
                ["PLT1_Chuck1_CloseSensor"] = "DI07",
                ["PLT1_Chuck2_OpenSensor"] = "DI10",
                ["PLT1_Chuck2_CloseSensor"] = "DI11",

                ["PLT2_Main_ValueSensor"] = "DI20",
                ["PLT2_Bath_ValueSensor"] = "DI21",
                ["PLT2_Ccr_ValueSensor"] = "DI22",
                ["PLT2_DiRinse_ValueSensor"] = "DI23",
                ["PLT2_SacAspirator_ValueSensor"] = "DI24",
                ["PLT2_SacInlet_ValueSensor"] = "DI25",
                ["PLT2_Chuck1_OpenSensor"] = "DI26",
                ["PLT2_Chuck1_CloseSensor"] = "DI27",
                ["PLT2_Chuck2_OpenSensor"] = "DI30",
                ["PLT2_Chuck2_CloseSensor"] = "DI31",

                ["PLT3_Main_ValueSensor"] = "DI40",
                ["PLT3_Bath_ValueSensor"] = "DI41",
                ["PLT3_Ccr_ValueSensor"] = "DI42",
                ["PLT3_DiRinse_ValueSensor"] = "DI43",
                ["PLT3_SacAspirator_ValueSensor"] = "DI44",
                ["PLT3_SacInlet_ValueSensor"] = "DI45",
                ["PLT3_Chuck1_OpenSensor"] = "DI46",
                ["PLT3_Chuck1_CloseSensor"] = "DI47",
                ["PLT3_Chuck2_OpenSensor"] = "DI50",
                ["PLT3_Chuck2_CloseSensor"] = "DI51",

                ["PLT4_Main_ValueSensor"] = "DI60",
                ["PLT4_Bath_ValueSensor"] = "DI61",
                ["PLT4_Ccr_ValueSensor"] = "DI62",
                ["PLT4_DiRinse_ValueSensor"] = "DI63",
                ["PLT4_SacAspirator_ValueSensor"] = "DI64",
                ["PLT4_SacInlet_ValueSensor"] = "DI65",
                ["PLT4_Chuck1_OpenSensor"] = "DI66",
                ["PLT4_Chuck1_CloseSensor"] = "DI67",
                ["PLT4_Chuck2_OpenSensor"] = "DI70",
                ["PLT4_Chuck2_CloseSensor"] = "DI71"
            };
        }

        /// <summary>DO：属性名无 Sensor 后缀，地址规则与 DI 相同，前缀为 DO。</summary>
        private static Dictionary<string, string> BuildDoPropertyToLabelMap()
        {
            return new Dictionary<string, string>
            {
                ["PLT1_Main_Value"] = "DO00",
                ["PLT1_Bath_Value"] = "DO01",
                ["PLT1_Ccr_Value"] = "DO02",
                ["PLT1_DiRinse_Value"] = "DO03",
                ["PLT1_SacAspirator_Value"] = "DO04",
                ["PLT1_SacInlet_Value"] = "DO05",
                ["PLT1_Chuck1_Open"] = "DO06",
                ["PLT1_Chuck1_Close"] = "DO07",
                ["PLT1_Chuck2_Open"] = "DO10",
                ["PLT1_Chuck2_Close"] = "DO11",

                ["PLT2_Main_Value"] = "DO20",
                ["PLT2_Bath_Value"] = "DO21",
                ["PLT2_Ccr_Value"] = "DO22",
                ["PLT2_DiRinse_Value"] = "DO23",
                ["PLT2_SacAspirator_Value"] = "DO24",
                ["PLT2_SacInlet_Value"] = "DO25",
                ["PLT2_Chuck1_Open"] = "DO26",
                ["PLT2_Chuck1_Close"] = "DO27",
                ["PLT2_Chuck2_Open"] = "DO30",
                ["PLT2_Chuck2_Close"] = "DO31",

                ["PLT3_Main_Value"] = "DO40",
                ["PLT3_Bath_Value"] = "DO41",
                ["PLT3_Ccr_Value"] = "DO42",
                ["PLT3_DiRinse_Value"] = "DO43",
                ["PLT3_SacAspirator_Value"] = "DO44",
                ["PLT3_SacInlet_Value"] = "DO45",
                ["PLT3_Chuck1_Open"] = "DO46",
                ["PLT3_Chuck1_Close"] = "DO47",
                ["PLT3_Chuck2_Open"] = "DO50",
                ["PLT3_Chuck2_Close"] = "DO51",

                ["PLT4_Main_Value"] = "DO60",
                ["PLT4_Bath_Value"] = "DO61",
                ["PLT4_Ccr_Value"] = "DO62",
                ["PLT4_DiRinse_Value"] = "DO63",
                ["PLT4_SacAspirator_Value"] = "DO64",
                ["PLT4_SacInlet_Value"] = "DO65",
                ["PLT4_Chuck1_Open"] = "DO66",
                ["PLT4_Chuck1_Close"] = "DO67",
                ["PLT4_Chuck2_Open"] = "DO70",
                ["PLT4_Chuck2_Close"] = "DO71"
            };
        }

        /// <summary>把「属性名→标签」与「标签→Ellipse」合并为可重复使用的绑定；缺失项在 Debug 输出一次便于排查。</summary>
        private static List<DigitalIndicatorBinding> BuildCachedDigitalBindings(
            IReadOnlyDictionary<string, string> propertyNameToLabel,
            IReadOnlyDictionary<string, Ellipse> labelToEllipse)
        {
            Type wpfStateType = typeof(AdsStruct.SystemState_WPF);
            var list = new List<DigitalIndicatorBinding>(propertyNameToLabel.Count);

            foreach (KeyValuePair<string, string> entry in propertyNameToLabel)
            {
                string propertyName = entry.Key;
                string label = entry.Value;

                if (!labelToEllipse.TryGetValue(label, out Ellipse ellipse))
                {
                    TraceBindingIssueOnce($"IoPage: 未找到标签 [{label}] 对应的 Ellipse，属性 [{propertyName}] 已跳过。");
                    continue;
                }

                PropertyInfo prop = wpfStateType.GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
                if (prop == null || prop.PropertyType != typeof(bool))
                {
                    TraceBindingIssueOnce($"IoPage: 类型 {wpfStateType.Name} 上不存在 bool 属性 [{propertyName}]，已跳过。");
                    continue;
                }

                list.Add(new DigitalIndicatorBinding(prop, ellipse));
            }

            return list;
        }

        private static readonly object BindingTraceLock = new object();
        private static readonly HashSet<string> ReportedBindingIssues = new HashSet<string>();

        /// <summary>同一绑定问题在 Debug 下只输出一次，避免定时器刷屏。</summary>
        private static void TraceBindingIssueOnce(string message)
        {
#if DEBUG
            lock (BindingTraceLock)
            {
                if (ReportedBindingIssues.Add(message))
                {
                    Debug.WriteLine(message);
                }
            }
#endif
        }

        /// <summary>气缸一路：三标签 + Open/Close DO 属性。</summary>
        private sealed class CylinderDoTriStateBinding
        {
            public CylinderDoTriStateBinding(
                TextBlock lblOpen,
                TextBlock lblNeutral,
                TextBlock lblClose,
                PropertyInfo openDoProperty,
                PropertyInfo closeDoProperty)
            {
                LblOpen = lblOpen;
                LblNeutral = lblNeutral;
                LblClose = lblClose;
                OpenDoProperty = openDoProperty;
                CloseDoProperty = closeDoProperty;
                LastKey = -1;
            }

            public TextBlock LblOpen { get; }
            public TextBlock LblNeutral { get; }
            public TextBlock LblClose { get; }
            public PropertyInfo OpenDoProperty { get; }
            public PropertyInfo CloseDoProperty { get; }
            public int LastKey { get; set; }
        }

        /// <summary>单路数字量：缓存反射成员与控件，并记录上次显示值以实现差分刷新。</summary>
        private sealed class DigitalIndicatorBinding
        {
            public DigitalIndicatorBinding(PropertyInfo property, Ellipse indicator)
            {
                Property = property;
                Indicator = indicator;
            }

            public PropertyInfo Property { get; }
            public Ellipse Indicator { get; }

            /// <summary>与当前 PLC 值一致则本周期不修改 Fill。</summary>
            public bool? LastValue { get; set; }
        }

        private sealed class AnalogTextBinding
        {
            public AnalogTextBinding(PropertyInfo property, TextBlock target, string numberFormat, string suffix)
            {
                Property = property;
                Target = target;
                NumberFormat = numberFormat;
                Suffix = suffix ?? string.Empty;
            }

            public PropertyInfo Property { get; }
            public TextBlock Target { get; }
            public string NumberFormat { get; }
            public string Suffix { get; }
            public string LastText { get; set; }
        }

        /// <summary>伺服模拟量一路：<see cref="AdsStruct.DevicePerameter_WPF"/> float 属性 → TextBlock。</summary>
        private sealed class ServoAnalogBinding
        {
            public ServoAnalogBinding(PropertyInfo property, TextBlock target, string numberFormat, string suffix)
            {
                Property = property;
                Target = target;
                NumberFormat = numberFormat;
                Suffix = suffix ?? string.Empty;
            }

            public PropertyInfo Property { get; }
            public TextBlock Target { get; }
            public string NumberFormat { get; }
            public string Suffix { get; }
            public string LastText { get; set; }
        }

        /// <summary>伺服数字量一路：<see cref="AdsStruct.DevicePerameter_WPF"/> bool 属性 → Ellipse + 状态 TextBlock。</summary>
        private sealed class ServoDigitalBinding
        {
            public ServoDigitalBinding(PropertyInfo property, Ellipse indicator, TextBlock statusLabel)
            {
                Property = property;
                Indicator = indicator;
                StatusLabel = statusLabel;
            }

            public PropertyInfo Property { get; }
            public Ellipse Indicator { get; }
            public TextBlock StatusLabel { get; }

            /// <summary>与当前 PLC 值一致则本周期不修改 Fill/Text。</summary>
            public bool? LastValue { get; set; }
        }
    }
}
