using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using LiveCharts;
using WpfApp1.Services;
using WpfApp1.ViewModels;

namespace WpfApp1.Pages
{
    /// <summary>
    /// HistoryPage.xaml 的交互逻辑
    /// </summary>
    public partial class HistoryPage : UserControl
    {
        private HistoryViewModel _viewModel;

        public HistoryPage()
        {
            InitializeComponent();
            InitializePage();
        }

        /// <summary>
        /// 初始化页面
        /// </summary>
        private void InitializePage()
        {
            // 1. 创建ViewModel
            _viewModel = new HistoryViewModel();
            DataContext = _viewModel;

            // 2. 绑定图表数据（代码方式绑定）
            CurrentSeries.Values = _viewModel.CurrentValues;
            VoltageSeries.Values = _viewModel.VoltageValues;

            // 3. 加载历史记录
            LoadHistoryRecords();

            // 4. 订阅新记录添加事件（实时更新）
            HistoryService.Instance.HistoryRecordAdded += OnHistoryRecordAdded;

            // 5. 绑定事件
            QueryButton.Click += QueryButton_Click;
            ExportButton.Click += ExportButton_Click;
            RefreshButton.Click += RefreshButton_Click;
            HistoryListBox.SelectionChanged += HistoryListBox_SelectionChanged;

            // 6. 加载配方号列表
            LoadRecipeNumbers();
        }

        #region 数据加载

        /// <summary>
        /// 加载历史记录列表
        /// </summary>
        private void LoadHistoryRecords()
        {
            var records = HistoryService.Instance.QueryAllRecords();
            
            _viewModel.HistoryRecords.Clear();
            foreach (var record in records)
            {
                _viewModel.HistoryRecords.Add(record);
            }

            // 绑定到ListBox
            HistoryListBox.ItemsSource = _viewModel.HistoryRecords;
        }

        /// <summary>
        /// 加载配方号列表（从配方管理器或数据库）
        /// </summary>
        private void LoadRecipeNumbers()
        {
            // TODO: 从配方管理器获取所有配方号
            // 示例：
            // var recipes = RecipeManager.Instance.GetAllRecipes();
            // foreach (var recipe in recipes)
            // {
            //     RecipeComboBox.Items.Add(recipe.RecipeNumber);
            // }

            // 临时示例数据

        }

        #endregion

        #region 事件处理

        /// <summary>
        /// 查询按钮点击
        /// </summary>
        private void QueryButton_Click(object sender, RoutedEventArgs e)
        {
            string selectedRecipe = RecipeTextBox.Text;
            DateTime? startDate = StartDatePicker.SelectedDate;
            DateTime? endDate = EndDatePicker.SelectedDate;

            var records = HistoryService.Instance.QueryAllRecords();

            // 根据配方号筛选
            if (!string.IsNullOrEmpty(selectedRecipe))
            {
                records = records.Where(r => r.RecipeNumber == selectedRecipe).ToList();
            }

            // 根据时间范围筛选
            if (startDate.HasValue)
            {
                records = records.Where(r => r.RecordTime >= startDate.Value).ToList();
            }
            if (endDate.HasValue)
            {
                records = records.Where(r => r.RecordTime <= endDate.Value.AddDays(1)).ToList();
            }

            // 更新列表
            _viewModel.HistoryRecords.Clear();
            foreach (var record in records)
            {
                _viewModel.HistoryRecords.Add(record);
            }
        }

        /// <summary>
        /// 导出按钮点击
        /// </summary>
        private void ExportButton_Click(object sender, RoutedEventArgs e)
        {
            var dialog = new Microsoft.Win32.SaveFileDialog
            {
                FileName = $"HistoryExport_{DateTime.Now:yyyyMMdd_HHmmss}",
                DefaultExt = ".csv",
                Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*"
            };

            if (dialog.ShowDialog() == true)
            {
                var records = _viewModel.HistoryRecords.ToList();
                HistoryService.Instance.ExportToCsv(dialog.FileName, records);
                MessageBox.Show("导出成功！", "提示", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        /// <summary>
        /// 刷新按钮点击
        /// </summary>
        private void RefreshButton_Click(object sender, RoutedEventArgs e)
        {
            LoadHistoryRecords();
        }

        /// <summary>
        /// 历史记录选中变化
        /// </summary>
        private void HistoryListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (HistoryListBox.SelectedItem is HistoryRecord record)
            {
                // 加载详细数据（电流和电压）
                HistoryService.Instance.LoadRecordData(record);

                // 更新ViewModel
                _viewModel.SelectedRecord = record;
                _viewModel.UpdateChartData(record);

                // 更新UI显示
                UpdateUIWithRecord(record);
            }
        }

        /// <summary>
        /// 新记录添加事件（实时更新）
        /// </summary>
        private void OnHistoryRecordAdded(object sender, HistoryRecord newRecord)
        {
            // 在UI线程上更新
            Dispatcher.Invoke(() =>
            {
                _viewModel.HistoryRecords.Insert(0, newRecord);
            });
        }

        #endregion

        #region UI更新

        /// <summary>
        /// 根据记录更新UI显示
        /// </summary>
        private void UpdateUIWithRecord(HistoryRecord record)
        {
            // 更新基本信息
            CurrentRecordNumberText.Text = record.RecordNumber.ToString();
            CurrentRecipeText.Text = record.RecipeNumber ?? "--";
            CurrentTimeText.Text = record.RecordTime.ToString("yyyy-MM-dd HH:mm:ss");

            // 更新报警状态
            if (record.IsAlarm)
            {
                AlarmStatusText.Text = "报警";
                AlarmStatusText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Red);
                AlarmStatusBorder.Style = (Style)FindResource("AlarmActiveStyle");
            }
            else
            {
                AlarmStatusText.Text = "正常";
                AlarmStatusText.Foreground = new System.Windows.Media.SolidColorBrush(System.Windows.Media.Colors.Green);
                AlarmStatusBorder.Style = (Style)FindResource("AlarmNormalStyle");
            }

            // 更新统计信息
            CurrentMaxText.Text = $"{_viewModel.CurrentMax:F2} A";
            CurrentMinText.Text = $"{_viewModel.CurrentMin:F2} A";
            CurrentAvgText.Text = $"{_viewModel.CurrentAvg:F2} A";
            VoltageMaxText.Text = $"{_viewModel.VoltageMax:F2} V";
            VoltageMinText.Text = $"{_viewModel.VoltageMin:F2} V";
            VoltageAvgText.Text = $"{_viewModel.VoltageAvg:F2} V";
        }

        #endregion

        /// <summary>
        /// 页面卸载时取消事件订阅
        /// </summary>
        private void UserControl_Unloaded(object sender, RoutedEventArgs e)
        {
            HistoryService.Instance.HistoryRecordAdded -= OnHistoryRecordAdded;
        }
    }

    #region 转换器类（放在同一个文件中避免命名空间问题）

    /// <summary>
    /// 报警状态颜色转换器
    /// </summary>
    public class AlarmBrushConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool isAlarm)
            {
                return isAlarm ? System.Windows.Media.Brushes.Red : System.Windows.Media.Brushes.Green;
            }
            return System.Windows.Media.Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 报警状态文本转换器
    /// </summary>
    public class AlarmTextConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool isAlarm)
            {
                return isAlarm ? "报警" : "正常";
            }
            return "未知";
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    #endregion
}
