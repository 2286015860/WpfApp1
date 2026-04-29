using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using TwinCAT;
using TwinCAT.Ads;
using TwinCAT.Ads.TypeSystem;
using TwinCAT.TypeSystem;
using WpfApp1.Services.ADS;
using static WpfApp1.Services.ADS.AdsService;
using WpfApp1.Models;
using DocumentFormat.OpenXml.Drawing;

namespace WpfApp1
{
    /// <summary>
    /// MainWindow.xaml 的交互逻辑
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly DispatcherTimer readTimer = new DispatcherTimer();
        private readonly DispatcherTimer reconnectTimer = new DispatcherTimer();


        #region 属性变量
        private bool _isReading;//异步定时器正在读取
        public static bool isConnected = false;//PLC连接状态
        public static string CurrentUser { get; set; } = "当前用户：无用户";//当前登录用户
        public string CurrentAction { get; set; } = "当前动作：无动作";
        #endregion

        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new AdsService();
            MainContentFrame.Navigate(monitoringPage);// 默认显示监控页面

            #region 声明接收PLC数据的类
            Current_SystemState = new ObservableCollection<AdsStruct.SystemState_WPF> { new AdsStruct.SystemState_WPF { } };
            Current_Manual = new ObservableCollection<AdsStruct.Manual_WPF> { new AdsStruct.Manual_WPF { } };
            #endregion

            #region 声明与PLC通讯的数据
            Com_SystemState = new ObservableCollection<SystemState_ADS> { new SystemState_ADS { } };
            Com_Manual = new ObservableCollection<Manual_ADS> { new Manual_ADS { } };
            #endregion

            // 读取定时器：每0.1秒读取一次PLC数据
            readTimer.Interval = new TimeSpan(0, 0, 0, 0, 100);
            readTimer.Tick += new EventHandler(DispatcherTimer_Tick);

            // 重连定时器：连接断开时每1秒尝试重连
            reconnectTimer.Interval = new TimeSpan(0, 0, 1);
            reconnectTimer.Tick += new EventHandler(ReconnectTimer_Tick);

            #region 打开ADS通讯并初始化读取，成功则开启异步定时器
            if (!TryOpenAdsAndInitialize())
            {
                reconnectTimer.Start();
            }
            #endregion
        }

        #region 页面切换
        Pages.MonitoringPage monitoringPage = new Pages.MonitoringPage();
        Pages.ManualPage manualPage = new Pages.ManualPage();
        Pages.RecipePage recipePage = new Pages.RecipePage();
        Pages.FlowPage flowPage = new Pages.FlowPage();
        Pages.IoPage ioPage = new Pages.IoPage();
        Pages.CameraPage cameraPage = new Pages.CameraPage();
        Pages.HistoryPage historyPage = new Pages.HistoryPage();
        Pages.AlarmPage alarmPage = new Pages.AlarmPage();
        Pages.Event eventPage = new Pages.Event();
        Pages.SettingPage settingPage = new Pages.SettingPage();

        private void MonitoringPage_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(monitoringPage);
        }
        private void ManualPage_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(manualPage);
        }
        private void RecipePage_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(recipePage);
        }
        private void FlowPage_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(flowPage);
        }
        private void IoPage_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(ioPage);
        }
        private void CameraPage_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(cameraPage);
        }
        private void History_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(historyPage);
        }
        private void Alarm_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(alarmPage);
        }
        private void EventPage_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(eventPage);
        }
        private void SettingPage_Click(object sender, RoutedEventArgs e)
        {
            MainContentFrame.Navigate(settingPage);
        }
        #endregion


        #region 异步定时器任务:每隔0.1秒读取一次PLC数据并更新界面显示
        /// <summary>
        /// 异步定时器任务：读取PLC数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            if (!isConnected || _isReading) return;//如果通讯未建立成功或当前正在读取，则不执行读取任务
            _isReading = true;
            try
            {
                //读取一次PLC数据
                Com_SystemState[0] = (SystemState_ADS)client.ReadAny(SystemState_Handle, typeof(SystemState_ADS));
                Com_Manual[0] = (Manual_ADS)client.ReadAny(Manual_Handle, typeof(Manual_ADS));

                //将读取到的PLC数据转换为界面显示的数据
                PropertySyncHelper.SyncProperties(Com_SystemState[0], Current_SystemState[0]);
                PropertySyncHelper.SyncProperties(Com_Manual[0], Current_Manual[0]);
            }
            catch (Exception ex)
            {
                isConnected = false;
                reconnectTimer.Start();
                MessageBox.Show(ex.Message);
            }
            finally
            {
                _isReading = false;
            }
        }

        /// <summary>
        /// 重新连接判定
        /// </summary>
        /// <returns></returns>
        private bool TryOpenAdsAndInitialize()
        {
            bool IsConnected;
            uint IsConnectedHandle;
            try
            {
                //client.Connect(AMSNETID,PORT);//打开通讯端口，准备读取
                client.Connect(PORT);//打开通讯端口，准备读取
                IsConnectedHandle = client.CreateVariableHandle("Main.isConnected");//创建通讯句柄
                IsConnected = (bool)client.ReadAny(IsConnectedHandle, typeof(bool));//读取一次PLC数据
                isConnected = true;//标记通讯已成功建立
                if (!readTimer.IsEnabled)
                {
                    readTimer.Start();
                }
                SystemState_Handle = client.CreateVariableHandle("System.SystemState");
                Manual_Handle = client.CreateVariableHandle("System.Manual");
                return true;
            }
            catch
            {
                isConnected = false;//标记通讯建立失败
                return false;
            }
        }
        /// <summary>
        /// 每秒尝试重连
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ReconnectTimer_Tick(object sender, EventArgs e)
        {
            if (isConnected) return;

            if (TryOpenAdsAndInitialize())
            {
                reconnectTimer.Stop();
            }
        }

        #endregion

        
    }
}
