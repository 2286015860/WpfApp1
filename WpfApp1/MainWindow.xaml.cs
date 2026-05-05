using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading;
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

        #region 属性变量
        private bool _isReading;//异步定时器正在读取
        private static bool _isConnectedPrev;//上一拍 isConnected，用于上升沿/下降沿判定
        public static bool isConnected = false;//PLC连接状态
        private bool _handlesNeedInit = true; // 首次启动或断线后需要重建句柄    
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
            Current_DevicePerameter = new ObservableCollection<AdsStruct.DevicePerameter_WPF> { new AdsStruct.DevicePerameter_WPF { } };
            #endregion

            #region 声明与PLC通讯的数据
            Com_SystemState = new ObservableCollection<SystemState_ADS> { new SystemState_ADS { } };
            Com_Manual = new ObservableCollection<Manual_ADS> { new Manual_ADS { } };
            Com_DevicePerameter = new ObservableCollection<DevicePerameter_ADS> { new DevicePerameter_ADS { } };
            #endregion

            // 读取定时器：每0.1秒读取一次PLC数据
            readTimer.Interval = new TimeSpan(0, 0, 0, 0, 100);
            readTimer.Tick += new EventHandler(DispatcherTimer_Tick);

            client.Timeout = 200;
            try
            {
                //打开ADS通讯并初始化读取，成功则开启异步定时器持续读取，否则开启每秒重连
                client.Connect(AMSNETID, PORT);
                //client.Connect(PORT);
                uint isConnectedHandle = client.CreateVariableHandle("Main.isConnected");//创建通讯句柄
                _ = (bool)client.ReadAny(isConnectedHandle, typeof(bool));//读取一次PLC数据
                isConnected = true;//标记通讯已成功建立
                ConnentState.Text = "通讯状态：已连接";
                ConnentState.Foreground = Brushes.Green;
                TryInitHandles();
            }
            catch (Exception)
            {
                isConnected = false;//标记通讯建立失败
                ConnentState.Text = "通讯状态：未连接";
                ConnentState.Foreground = Brushes.Red;
                MessageBox.Show("通讯未连接");
            }
            finally
            {
                readTimer.Start();
            }           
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


        private void TryInitHandles()
        {
            try
            {
                if (!client.IsConnected)
                    client.Connect(AMSNETID, PORT);
                SystemState_Handle = client.CreateVariableHandle("HMI.SystemState");
                Manual_Handle = client.CreateVariableHandle("HMI.Manual");
                DevicePerameter_Handle = client.CreateVariableHandle("HMI.DevicePerameter");
            }
            catch
            {
                // 静默失败，句柄保持 0，下次断线恢复时再试
            }
        }

        #region 异步定时器任务:每隔0.1秒读取一次PLC数据并更新界面显示
        /// <summary>
        /// 异步定时器任务：读取PLC数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void DispatcherTimer_Tick(object sender, EventArgs e)
        {
            if (_isReading) return;//如果当前正在读取，则不执行读取任务
            _isReading = true;
            try
            {
                // 断线恢复时尝试重建句柄（仅一次，由 _handlesNeedInit 门控）
                if (_handlesNeedInit)
                {
                    TryInitHandles();
                    _handlesNeedInit = false;
                }

                // 守卫：句柄无效则跳过本次读取
                if (SystemState_Handle == 0 || Manual_Handle == 0 || DevicePerameter_Handle == 0)
                    return;

                //读取PLC数据
                Com_SystemState[0] = (SystemState_ADS)client.ReadAny(SystemState_Handle, typeof(SystemState_ADS));
                Com_Manual[0] = (Manual_ADS)client.ReadAny(Manual_Handle, typeof(Manual_ADS));
                Com_DevicePerameter[0] = (DevicePerameter_ADS)client.ReadAny(DevicePerameter_Handle, typeof(DevicePerameter_ADS));

                //将读取到的PLC数据转换为界面显示的数据
                PropertySyncHelper.SyncProperties(Com_SystemState[0], Current_SystemState[0]);
                PropertySyncHelper.SyncProperties(Com_Manual[0], Current_Manual[0]);
                PropertySyncHelper.SyncProperties(Com_DevicePerameter[0], Current_DevicePerameter[0]);
                if(!isConnected)
                {
                    isConnected = true;//标记通讯已成功建立
                    ConnentState.Text = "通讯状态：已连接";
                    ConnentState.Foreground = Brushes.Green;
                }
            }
            catch (Exception)
            {
                if(isConnected)
                {
                    isConnected = false;//标记通讯建立失败
                    ConnentState.Text = "通讯状态：未连接";
                    ConnentState.Foreground = Brushes.Red;
                    // 断线时置零句柄 + 开启重建标记
                    SystemState_Handle = 0;
                    Manual_Handle = 0;
                    DevicePerameter_Handle = 0;
                    _handlesNeedInit = true;
                }

            }
            finally
            {
                _isReading = false;
                bool cur = isConnected;
                if (cur != _isConnectedPrev)
                {
                    if (cur)
                    {
                        // isConnected 上升沿（false -> true）
                        MessageBox.Show("通讯已连接");
                    }
                    else
                    {
                        // isConnected 下降沿（true -> false）
                        MessageBox.Show("通讯已断开");
                    }
                    _isConnectedPrev = cur;
                }
            }
        }
        #endregion


    }
}
