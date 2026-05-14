using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Pages
{
    /// <summary>
    /// AlarmPage.xaml 的交互逻辑
    /// </summary>
    public partial class AlarmPage : UserControl
    {
        private readonly AlarmService _alarmService;
        private readonly ObservableCollection<HistoryAlarm> _historyAlarms;
        public ObservableCollection<HistoryAlarm> HistoryAlarms => _historyAlarms;

        /// <summary>
        /// 当前用户权限（模拟）
        /// </summary>
        public int CurrentUserPermission { get; set; } = 15; // 默认权限15，大于10

        /// <summary>
        /// 检查用户是否有权限执行操作
        /// </summary>
        private bool HasPermission => CurrentUserPermission > 10;

        public AlarmPage()
        {
            InitializeComponent();
            _alarmService = AlarmService.Instance;
            _historyAlarms = new ObservableCollection<HistoryAlarm>();

            // 绑定数据源
            CurrentAlarmDataGrid.ItemsSource = _alarmService.CurrentAlarms;
            HistoryAlarmDataGrid.ItemsSource = _historyAlarms;

            // 订阅报警数量变化事件
            _alarmService.CurrentAlarms.CollectionChanged += CurrentAlarms_CollectionChanged;
            _historyAlarms.CollectionChanged += HistoryAlarms_CollectionChanged;

            // 初始化报警数量显示
            UpdateAlarmCount();
            UpdateHistoryAlarmCount();

            // 添加模拟数据
            AddMockHistoryAlarms();
        }

        /// <summary>
        /// 历史报警集合变化时更新数量显示
        /// </summary>
        private void HistoryAlarms_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateHistoryAlarmCount();
            });
        }

        /// <summary>
        /// 更新历史报警数量显示
        /// </summary>
        private void UpdateHistoryAlarmCount()
        {
            HistoryAlarmCountText.Text = $"历史报警数：{_historyAlarms.Count}";
        }

        /// <summary>
        /// 添加模拟历史报警数据
        /// </summary>
        private void AddMockHistoryAlarms()
        {
            var mockAlarms = new List<HistoryAlarm>
            {
                new HistoryAlarm
                {
                    AlarmNumber = "A001",
                    AlarmCode = "A001",
                    AlarmName = "急停报警",
                    OccurTime = DateTime.Now.AddMinutes(-30),
                    ClearTime = DateTime.Now.AddMinutes(-25),
                    CurrentUser = "操作员001",
                    Status = "已解除"
                },
                new HistoryAlarm
                {
                    AlarmNumber = "A002",
                    AlarmCode = "A002",
                    AlarmName = "温度超限",
                    OccurTime = DateTime.Now.AddHours(-1),
                    ClearTime = DateTime.Now.AddMinutes(-50),
                    CurrentUser = "操作员002",
                    Status = "已解除"
                },
                new HistoryAlarm
                {
                    AlarmNumber = "A003",
                    AlarmCode = "A003",
                    AlarmName = "压力异常",
                    OccurTime = DateTime.Now.AddHours(-2),
                    ClearTime = DateTime.Now.AddHours(-1.5),
                    CurrentUser = "操作员001",
                    Status = "已解除"
                },
                new HistoryAlarm
                {
                    AlarmNumber = "A004",
                    AlarmCode = "A004",
                    AlarmName = "设备故障",
                    OccurTime = DateTime.Now.AddHours(-4),
                    ClearTime = DateTime.Now.AddHours(-3),
                    CurrentUser = "技术员001",
                    Status = "已解除"
                },
                new HistoryAlarm
                {
                    AlarmNumber = "A005",
                    AlarmCode = "A005",
                    AlarmName = "通信中断",
                    OccurTime = DateTime.Now.AddDays(-1),
                    ClearTime = DateTime.Now.AddDays(-1).AddMinutes(10),
                    CurrentUser = "管理员",
                    Status = "已解除"
                }
            };

            foreach (var alarm in mockAlarms)
            {
                _historyAlarms.Add(alarm);
            }
        }

        /// <summary>
        /// 当前报警集合变化时更新数量显示
        /// </summary>
        private void CurrentAlarms_CollectionChanged(object sender, System.Collections.Specialized.NotifyCollectionChangedEventArgs e)
        {
            Dispatcher.Invoke(() =>
            {
                UpdateAlarmCount();
            });
        }

        /// <summary>
        /// 更新报警数量显示
        /// </summary>
        private void UpdateAlarmCount()
        {
            CurrentAlarmCountText.Text = $"当前报警数：{_alarmService.CurrentAlarmCount}";
        }

        /// <summary>
        /// 导入报警库（供其他页面调用）
        /// </summary>
        public void ImportAlarmLibrary()
        {
            var openFileDialog = new OpenFileDialog
            {
                Title = "选择报警信息Excel文件",
                Filter = "Excel文件 (*.xlsx;*.xls)|*.xlsx;*.xls|所有文件 (*.*)|*.*",
                InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop)
            };

            if (openFileDialog.ShowDialog() == true)
            {
                _alarmService.ImportFromExcel(openFileDialog.FileName, clearExisting: true);
            }
        }

        /// <summary>
        /// 导入报警库（指定文件路径，供其他页面调用）
        /// </summary>
        public void ImportAlarmLibrary(string filePath, bool clearExisting = true)
        {
            _alarmService.ImportFromExcel(filePath, clearExisting);
        }

        /// <summary>
        /// 清除全部报警按钮点击
        /// </summary>
        private void ClearAllAlarms_Click(object sender, RoutedEventArgs e)
        {
            if (_alarmService.CurrentAlarmCount == 0)
            {
                MessageBox.Show("当前没有报警！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
                return;
            }

            var result = MessageBox.Show("确定要清除所有当前报警吗？", "确认", 
                MessageBoxButton.YesNo, MessageBoxImage.Question);

            if (result == MessageBoxResult.Yes)
            {
                _alarmService.ClearAllAlarms();
            }
        }

        /// <summary>
        /// 解除单个报警按钮点击
        /// </summary>
        private void RemoveAlarm_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is Guid alarmId)
            {
                _alarmService.RemoveAlarmById(alarmId);
            }
        }

        /// <summary>
        /// 历史报警右键点击
        /// </summary>
        private void HistoryAlarmDataGrid_MouseRightButtonUp(object sender, System.Windows.Input.MouseButtonEventArgs e)
        {
            if (sender is DataGrid dataGrid)
            {
                // 确保有选中的项
                if (dataGrid.SelectedItem != null)
                {
                    // 检查权限
                    if (HasPermission)
                    {
                        // 显示右键菜单
                        HistoryAlarmContextMenu.PlacementTarget = dataGrid;
                        HistoryAlarmContextMenu.IsOpen = true;
                    }
                }
            }
        }

        /// <summary>
        /// 删除选中的历史报警
        /// </summary>
        private void DeleteSelectedHistoryAlarm_Click(object sender, RoutedEventArgs e)
        {
            // 再次检查权限（双重保险）
            if (!HasPermission)
            {
                MessageBox.Show("您没有权限执行此操作！", "权限不足", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (HistoryAlarmDataGrid.SelectedItem is HistoryAlarm selectedAlarm)
            {
                var result = MessageBox.Show($"确定要删除报警 {selectedAlarm.AlarmCode} - {selectedAlarm.AlarmName} 吗？", 
                    "确认删除", MessageBoxButton.YesNo, MessageBoxImage.Question);

                if (result == MessageBoxResult.Yes)
                {
                    _historyAlarms.Remove(selectedAlarm);
                    MessageBox.Show("报警已删除！", "删除成功", 
                        MessageBoxButton.OK, MessageBoxImage.Information);
                }
            }
        }

        #region 公共方法 - 供后端调用

        /// <summary>
        /// 添加报警（供后端调用）
        /// </summary>
        /// <param name="alarmCode">报警编号</param>
        /// <returns>是否成功添加</returns>
        public bool AddAlarm(string alarmCode)
        {
            if (!_alarmService.HasAlarmLibrary)
            {
                MessageBox.Show("报警库未导入，请先导入报警信息！", "错误", 
                    MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return _alarmService.AddAlarm(alarmCode);
        }

        /// <summary>
        /// 移除报警（供后端调用）
        /// </summary>
        /// <param name="alarmCode">报警编号</param>
        /// <returns>是否成功移除</returns>
        public bool RemoveAlarm(string alarmCode)
        {
            return _alarmService.RemoveAlarm(alarmCode);
        }

        /// <summary>
        /// 检查是否存在指定报警（供后端调用）
        /// </summary>
        public bool HasAlarm(string alarmCode)
        {
            return _alarmService.HasAlarm(alarmCode);
        }

        /// <summary>
        /// 获取当前报警数量（供后端调用）
        /// </summary>
        public int GetCurrentAlarmCount()
        {
            return _alarmService.CurrentAlarmCount;
        }

        /// <summary>
        /// 添加历史报警（供后端测试调用）
        /// </summary>
        public void AddAlarmToHistory(HistoryAlarm alarm)
        {
            _historyAlarms.Add(alarm);
        }

        #endregion
    }
}
