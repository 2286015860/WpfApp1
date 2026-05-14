using System;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Threading;
using WpfApp1.Controls;
using WpfApp1.Data;
using WpfApp1.Models;
using WpfApp1.Services;
using WpfApp1.Services.ADS;
using static WpfApp1.Services.ADS.AdsService;

namespace WpfApp1.Pages
{
    public partial class MonitoringPage : UserControl
    {
        private DispatcherTimer _testTimer;
        private DispatcherTimer _errorTimer;
        private Random _random;
        private DateTime _startTime;

        public MonitoringPage()
        {
            InitializeComponent();
        }

        /// <summary>
        /// <see cref="Frame"/> 内页默认不继承窗口的 <see cref="FrameworkElement.DataContext"/>，此处绑定到 <see cref="AdsService.Current_SystemState"/> 首项供阀门 DI 颜色使用。
        /// </summary>
        private void MonitoringPage_Loaded(object sender, RoutedEventArgs e)
        {
            if (AdsService.Current_SystemState != null && AdsService.Current_SystemState.Count > 0)
                DataContext = AdsService.Current_SystemState[0];
        }

        /// <summary>
        /// 监控页阀门点击：按 DI 反馈提示开启/关闭，确认后写入 <see cref="ManualPlcWriteHelper.SetValveSwitch"/> 与手动页一致。
        /// </summary>
        private void Valve_Click(object sender, RoutedEventArgs e)
        {
            if (!(sender is ValveControl vc))
                return;
            string controlName = vc.Name;
            if (string.IsNullOrEmpty(controlName))
                return;

            var state = AdsService.Current_SystemState?[0];
            if (state == null)
            {
                MessageBox.Show("当前无 PLC 状态数据，无法判断阀门反馈。", "阀门手动", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            if (!TryGetValveDescriptor(controlName, state, out int plt, out string vkey, out string displayTitle, out bool sensorOpen))
            {
                MessageBox.Show("未识别的阀门控件: " + controlName, "阀门手动", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            string verb = sensorOpen ? "关闭" : "开启";
            bool targetOn = !sensorOpen;
            var result = MessageBox.Show(
                $"是否将「{displayTitle}」{verb}？",
                "阀门手动",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);
            if (result != MessageBoxResult.Yes)
                return;

            if (!ManualPlcWriteHelper.CanWriteManual())
            {
                MessageBox.Show("未连接 PLC 或无手动写入缓存，无法下发。", "阀门手动", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var m = Com_Manual[0];
            ManualPlcWriteHelper.SetValveSwitch(m, plt, vkey, targetOn);
            ManualPlcWriteHelper.TryWriteManualToPlc(out _, true);
        }

        private static bool TryGetValveDescriptor(string controlName, AdsStruct.SystemState_WPF state, out int plt, out string vkey, out string displayTitle, out bool sensorOpen)
        {
            plt = 0;
            vkey = null;
            displayTitle = null;
            sensorOpen = false;

            switch (controlName)
            {
                case "PLT1_BathValue":
                    plt = 1; vkey = "Bath"; displayTitle = "PLT1 浴液阀"; sensorOpen = state.PLT1_Bath_ValueSensor; return true;
                case "PLT1_MainValue":
                    plt = 1; vkey = "Main"; displayTitle = "PLT1 主阀"; sensorOpen = state.PLT1_Main_ValueSensor; return true;
                case "PLT2_BathValue":
                    plt = 2; vkey = "Bath"; displayTitle = "PLT2 浴液阀"; sensorOpen = state.PLT2_Bath_ValueSensor; return true;
                case "PLT2_MainValue":
                    plt = 2; vkey = "Main"; displayTitle = "PLT2 主阀"; sensorOpen = state.PLT2_Main_ValueSensor; return true;
                case "PLT3_MainValue":
                    plt = 3; vkey = "Main"; displayTitle = "PLT3 主阀"; sensorOpen = state.PLT3_Main_ValueSensor; return true;
                case "PLT3_BathValue":
                    plt = 3; vkey = "Bath"; displayTitle = "PLT3 浴液阀"; sensorOpen = state.PLT3_Bath_ValueSensor; return true;
                case "PLT4_MainValue":
                    plt = 4; vkey = "Main"; displayTitle = "PLT4 主阀"; sensorOpen = state.PLT4_Main_ValueSensor; return true;
                case "PLT4_BathValue":
                    plt = 4; vkey = "Bath"; displayTitle = "PLT4 浴液阀"; sensorOpen = state.PLT4_Bath_ValueSensor; return true;
                case "CcrValue":
                    plt = 1; vkey = "Ccr"; displayTitle = "PLT1 CCR 阀"; sensorOpen = state.PLT1_Ccr_ValueSensor; return true;
                case "DiRinseValue":
                    plt = 1; vkey = "DiRinse"; displayTitle = "PLT1 DI 冲洗阀"; sensorOpen = state.PLT1_DiRinse_ValueSensor; return true;
                case "SacValue":
                    plt = 1; vkey = "SacInlet"; displayTitle = "PLT1 Sac 进水阀"; sensorOpen = state.PLT1_SacInlet_ValueSensor; return true;
                default:
                    return false;
            }
        }

        private void TextWriteButton_Click(object sender, RoutedEventArgs e)
        {
            TextWriteButton.IsEnabled = false;
            _startTime = DateTime.Now;
            _random = new Random();

            PlcDataDatabase.InitializeDatabase();

            _testTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _testTimer.Tick += TestTimer_Tick;
            _testTimer.Start();

            int firstErrorDelay = _random.Next(10, 31);
            _errorTimer = new DispatcherTimer { Interval = TimeSpan.FromSeconds(firstErrorDelay) };
            _errorTimer.Tick += ErrorTimer_Tick;
            _errorTimer.Start();

            StatusText.Text = "测试运行中... 剩余 180 秒";
        }

        private void TestTimer_Tick(object sender, EventArgs e)
        {
            int elapsed = (int)(DateTime.Now - _startTime).TotalSeconds;

            if (elapsed >= 180)
            {
                StopAllTimers();
                return;
            }

            // 1. 写入测试事件到事件数据库
            EventService.Instance.AddEvent("测试事件", "系统");

            // 2. 读取当前PLC所有数据并存入PLC数据数据库
            try
            {
                var systemState = AdsService.Current_SystemState?[0];
                var manual = AdsService.Current_Manual?[0];
                var devicePerameter = AdsService.Current_DevicePerameter?[0];

                PlcDataDatabase.AddSnapshot(
                    systemState ?? new Models.AdsStruct.SystemState_WPF(),
                    manual ?? new Models.AdsStruct.Manual_WPF(),
                    devicePerameter ?? new Models.AdsStruct.DevicePerameter_WPF());
            }
            catch
            {
                // PLC数据可能尚未连接，静默跳过
            }

            // 3. 更新倒计时显示
            int remaining = 180 - elapsed;
            StatusText.Text = $"测试运行中... 剩余 {remaining} 秒";
        }

        private void ErrorTimer_Tick(object sender, EventArgs e)
        {
            int elapsed = (int)(DateTime.Now - _startTime).TotalSeconds;

            if (elapsed >= 180)
            {
                _errorTimer.Stop();
                return;
            }

            // 模拟随机报错
            var currentAlarm = AlarmService.Instance.AddAlarmDirect("TEST_ERR", "测试报错", "测试模拟报警");

            // 同时写入历史报警列表
            if (currentAlarm != null)
            {
                var historyAlarm = new HistoryAlarm
                {
                    Id = currentAlarm.Id,
                    AlarmNumber = currentAlarm.AlarmCode,
                    AlarmCode = currentAlarm.AlarmCode,
                    AlarmName = currentAlarm.AlarmName,
                    OccurTime = currentAlarm.OccurTime,
                    ClearTime = null,
                    CurrentUser = "系统",
                    Status = "未解除"
                };

                var mainWindow = Window.GetWindow(this) as MainWindow;
                mainWindow?.AlarmPageInstance.AddAlarmToHistory(historyAlarm);
            }

            // 设置下一次随机间隔（10-30秒）
            int nextDelay = _random.Next(10, 31);
            _errorTimer.Interval = TimeSpan.FromSeconds(nextDelay);
        }

        private void StopAllTimers()
        {
            _testTimer?.Stop();
            _errorTimer?.Stop();

            Dispatcher.Invoke(() =>
            {
                TextWriteButton.IsEnabled = true;
                StatusText.Text = "测试完成（3分钟）";
            });
        }
    }

    /// <summary>DI 为 true 时使用与面板一致的绿色，否则黑色。</summary>
    public sealed class BoolToValveColorBrushConverter : IValueConverter
    {
        private static readonly SolidColorBrush TrueBrush;

        static BoolToValveColorBrushConverter()
        {
            TrueBrush = new SolidColorBrush(Color.FromRgb(0x95, 0xCF, 0x39));
            TrueBrush.Freeze();
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
        {
            return value is bool b && b ? TrueBrush : Brushes.Black;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        {
            throw new NotSupportedException();
        }
    }
}
