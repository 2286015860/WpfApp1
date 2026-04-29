using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using WpfApp1.Services.ADS;
using static WpfApp1.Services.ADS.AdsService;

namespace WpfApp1.Pages
{
    /// <summary>
    /// ManualPage.xaml 的交互逻辑
    /// </summary>
    public partial class ManualPage : UserControl
    {
        // 存储所有设备的选中状态
        private Dictionary<string, bool> deviceSelectionStates = new Dictionary<string, bool>();

        public ManualPage()
        {
            InitializeComponent();
            InitializeDeviceSelectionStates();
        }

        /// <summary>
        /// 初始化所有设备的选中状态
        /// </summary>
        private void InitializeDeviceSelectionStates()
        {
            // 伺服电机
            deviceSelectionStates["X轴伺服电机"] = false;
            deviceSelectionStates["Y轴伺服电机"] = false;

            // 三位五通阀
            deviceSelectionStates["三位五通阀1"] = false;
            deviceSelectionStates["三位五通阀2"] = false;

            // 单控阀
            deviceSelectionStates["单控阀1"] = false;
            deviceSelectionStates["单控阀2"] = false;
            deviceSelectionStates["单控阀3"] = false;
            deviceSelectionStates["单控阀4"] = false;
            deviceSelectionStates["单控阀5"] = false;
            deviceSelectionStates["单控阀6"] = false;

            // 水罐
            deviceSelectionStates["水罐1"] = false;
            deviceSelectionStates["水罐2"] = false;
        }

        /// <summary>
        /// 设备类型选择改变事件处理
        /// </summary>
        private void ManualSelectComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (CurrentList == null || ManualSelectComboBox == null) return;

            // 清空当前列表
            CurrentList.Items.Clear();
            StackPanel1.Children.Clear();

            // 根据选择的设备类型显示对应的设备列表
            switch (ManualSelectComboBox.SelectedIndex)
            {
                case 0: // 伺服电机
                    AddDeviceToList("X轴伺服电机");
                    AddDeviceToList("Y轴伺服电机");
                    AddMotorButtonToList();
                    break;

                case 1: // 三位五通阀
                    AddDeviceToList("三位五通阀1");
                    AddDeviceToList("三位五通阀2");
                    AddTwoValveButtonToList();
                    break;

                case 2: // 单控阀
                    AddDeviceToList("单控阀1");
                    AddDeviceToList("单控阀2");
                    AddDeviceToList("单控阀3");
                    AddDeviceToList("单控阀4");
                    AddDeviceToList("单控阀5");
                    AddDeviceToList("单控阀6");
                    AddValveButtonToList();
                    break;

                case 3: // 水罐
                    AddDeviceToList("水罐1");
                    AddDeviceToList("水罐2");
                    AddTankButtonToList();
                    break;

                default:
                    CurrentList.Items.Clear();
                    break;
            }
        }

        /// <summary>
        /// 添加设备到列表
        /// </summary>
        /// <param name="deviceName">设备名称</param>
        private void AddDeviceToList(string deviceName)
        {
            if (!deviceSelectionStates.ContainsKey(deviceName)) return;

            // 创建新的复选框
            CheckBox checkBox = new CheckBox();
            checkBox.IsChecked = deviceSelectionStates[deviceName];
            
            // 绑定选中状态变更事件
            checkBox.Checked += (s, e) => deviceSelectionStates[deviceName] = true;
            checkBox.Unchecked += (s, e) => deviceSelectionStates[deviceName] = false;

            // 创建设备名称文本
            TextBlock textBlock = new TextBlock
            {
                Text = deviceName,
                Margin = new Thickness(10, 0, 0, 0),
                VerticalAlignment = VerticalAlignment.Center
            };

            // 创建水平排列的容器
            StackPanel stackPanel = new StackPanel
            {
                Orientation = Orientation.Horizontal
            };
            stackPanel.Children.Add(checkBox);
            stackPanel.Children.Add(textBlock);

            // 创建列表项
            ListBoxItem listBoxItem = new ListBoxItem
            {
                Content = stackPanel,
                Margin = new Thickness(0, 5, 0, 5)
            };

            // 添加到列表
            CurrentList.Items.Add(listBoxItem);
        }
        private void AddMotorButtonToList()
        {
            Button ForewardButton = new Button
            {
                Content = "正转",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
            };
            Button BackwardButton = new Button
            {
                Content = "反转",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
            };
            //ForewardButton.Click += ForewardButton_Click;
            //BackwardButton.Click += BackwardButton_Click;
            StackPanel1.Children.Add(ForewardButton);
            StackPanel1.Children.Add(BackwardButton);
        }
        private void AddTwoValveButtonToList()
        {
            Button OnePosition = new Button
            {
                Content = "位置1",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
            };
            Button TwoPosition = new Button
            {
                Content = "位置2",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
            };
            Button ThreePosition = new Button
            {
                Content = "位置3",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
            };
            StackPanel1.Children.Add(OnePosition);
            StackPanel1.Children.Add(TwoPosition);
            StackPanel1.Children.Add(ThreePosition);
        }
        private void AddValveButtonToList()
        {
            Button ValveOpenButton = new Button
            {
                Content = "开阀",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
            };
            Button ValveCloseButton = new Button
            {
                Content = "关阀",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
            };
            StackPanel1.Children.Add(ValveOpenButton);
            StackPanel1.Children.Add(ValveCloseButton);
        }
        private void AddTankButtonToList()
        {
            TextBox LevelTextBox = new TextBox
            {
                Width = 100
            };
            Button LevelButton = new Button
            {
                Content = "液位改变",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
                Margin= new Thickness(0, 0, 10, 0)
            };
            TextBox TemperatureTextBox = new TextBox
            {
                Width = 100
            };
            Button TemperatureButton = new Button
            {
                Content = "温度改变",
                Width = 100,
                Height = 25, // 可以设置高度，让按钮更美观
            };
            StackPanel1.Children.Add(LevelTextBox);
            StackPanel1.Children.Add(LevelButton);
            StackPanel1.Children.Add(TemperatureTextBox);
            StackPanel1.Children.Add(TemperatureButton);
        }

        /// <summary>
        /// 获取当前选中的设备列表
        /// </summary>
        /// <returns>选中的设备名称列表</returns>
        public List<string> GetSelectedDevices()
        {
            List<string> selectedDevices = new List<string>();

            foreach (var kvp in deviceSelectionStates)
            {
                if (kvp.Value)
                {
                    selectedDevices.Add(kvp.Key);
                }
            }

            return selectedDevices;
        }

        /// <summary>
        /// 清除所有设备的选中状态
        /// </summary>
        public void ClearAllSelections()
        {
            foreach (var key in deviceSelectionStates.Keys)
            {
                deviceSelectionStates[key] = false;
            }
            
            // 刷新当前显示
            ManualSelectComboBox_SelectionChanged(null, null);
        }

        #region 伺服电机1 正转（TiltMotor_Jogfor）按下/松开写入 PLC 示例

        private void TiltMotor1JogforButton_Pressed(object sender, MouseButtonEventArgs e)
        {
            SetTiltMotor1Jogfor(true);
        }

        private void TiltMotor1JogforButton_Released(object sender, MouseButtonEventArgs e)
        {
            SetTiltMotor1Jogfor(false);
        }

        private void TiltMotor1JogforButton_LostMouseCapture(object sender, MouseEventArgs e)
        {
            // 异常情况兜底：鼠标离开/捕获丢失时，保证 Jogfor 复位
            SetTiltMotor1Jogfor(false);
        }

        private void SetTiltMotor1Jogfor(bool value)
        {
            if (Com_Manual == null || Com_Manual.Count == 0) return;

            // 让 UI 也表现为“按下/松开”
            TiltMotor1JogforButton.IsChecked = value;

            // 先改本地要下发PLC的结构体字段（你后续再把写 PLC 的调用补上）
            Com_Manual[0].TiltMotor_Jogfor = value;

            // TODO: 在这里调用“写入PLC”的实际方法/事件（你说不用我写 WriteAny）
            client.WriteAny(Manual_Handle, Com_Manual[0]);
        }

        #endregion
    }
}
