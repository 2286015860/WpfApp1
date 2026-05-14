using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using WpfApp1.Data;
using WpfApp1.Models;
using WpfApp1.Services;

namespace WpfApp1.Pages
{
    public partial class CambridgePage : UserControl
    {
        // Keyset pagination state (V2)
        private List<PlcDataSnapshotV2> _currentRows = new();
        private DateTime? _firstRowTs;
        private long _firstRowId;
        private DateTime? _lastRowTs;
        private long _lastRowId;
        private bool _hasPrevPage;
        private bool _hasNextPage;
        private long _approxTotal;
        private int _pageSize = 50;
        private bool _isLoaded;

        public CambridgePage()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            _isLoaded = true;
            RefreshAll();
        }

        private void RefreshAll()
        {
            LoadEvents();
            LoadPlcData();
            LoadRecipes();
            LoadHistoryAlarms();
        }

        #region 事件数据库
        private void LoadEvents()
        {
            EventDatabase.InitializeDatabase();
            EventService.Instance.RefreshEvents();
            var events = EventService.Instance.Events;
            EventsDataGrid.ItemsSource = events;
            EventCountLabel.Text = $" ({events.Count})";
        }

        private void RefreshEventsBtn_Click(object sender, RoutedEventArgs e) => LoadEvents();
        #endregion

        #region PLC数据 (V2 keyset pagination)
        private void LoadPlcData()
        {
            PlcDataDatabase.InitializeDatabase();

            _approxTotal = PlcDataDatabase.GetSnapshotCountV2();

            var result = PlcDataDatabase.GetSnapshotsPageV2(_pageSize, null, 0, true);

            _currentRows = result.Rows;
            _approxTotal = result.TotalApprox;
            _hasNextPage = result.HasMore;
            _hasPrevPage = false;

            if (_currentRows.Count > 0)
            {
                _firstRowTs = _currentRows[0].Timestamp;
                _firstRowId = _currentRows[0].Id;
                _lastRowTs = _currentRows[_currentRows.Count - 1].Timestamp;
                _lastRowId = _currentRows[_currentRows.Count - 1].Id;
            }
            else
            {
                _firstRowTs = null;
                _lastRowTs = null;
            }

            UpdateNavigation();
            ApplyPlcFilter();
        }

        private void RefreshPlcBtn_Click(object sender, RoutedEventArgs e) => LoadPlcData();

        private void PlcDetail_Click(object sender, RoutedEventArgs e)
        {
            if (PlcDataGrid.SelectedItem is PlcDataSnapshotV2 snapshot)
            {
                var window = new PlcDetailWindow(snapshot) { Owner = Window.GetWindow(this) };
                window.ShowDialog();
            }
        }

        private bool HasFilter => FilterDI.IsChecked == true || FilterDO.IsChecked == true ||
            FilterAI.IsChecked == true || FilterAO.IsChecked == true ||
            FilterManualValve.IsChecked == true || FilterManualAnalog.IsChecked == true ||
            FilterMotor.IsChecked == true || FilterDeviceParam.IsChecked == true;

        private void Filter_Changed(object sender, RoutedEventArgs e)
        {
            ApplyPlcFilter();
        }

        private void ClearFilters_Click(object sender, RoutedEventArgs e)
        {
            FilterDI.IsChecked = false;
            FilterDO.IsChecked = false;
            FilterAI.IsChecked = false;
            FilterAO.IsChecked = false;
            FilterManualValve.IsChecked = false;
            FilterManualAnalog.IsChecked = false;
            FilterMotor.IsChecked = false;
            FilterDeviceParam.IsChecked = false;
            ApplyPlcFilter();
        }

        private async void PurgeData_Click(object sender, RoutedEventArgs e)
        {
            var result = MessageBox.Show("将删除30天前的PLC数据，此操作不可撤销。\n\n确定继续？",
                "清理旧数据", MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result != MessageBoxResult.Yes) return;

            int deleted = await System.Threading.Tasks.Task.Run(() =>
                PlcDataDatabase.PurgeOldData(retentionDays: 30));

            MessageBox.Show($"已删除 {deleted} 条旧记录。", "清理完成",
                MessageBoxButton.OK, MessageBoxImage.Information);

            LoadPlcData();
        }

        private void ApplyPlcFilter()
        {
            PlcDataGrid.Columns.Clear();

            // Timestamp column is always visible
            PlcDataGrid.Columns.Add(new DataGridTextColumn
            {
                Header = "时间戳",
                Binding = new Binding("Timestamp") { StringFormat = "{0:yyyy-MM-dd HH:mm:ss}" },
                Width = 160
            });

            IEnumerable<ColumnMeta> visibleColumns;

            if (!HasFilter)
            {
                visibleColumns = PlcColumnConfig.GetDefaultVisibleColumns();
            }
            else
            {
                var categories = GetSelectedCategories();
                visibleColumns = PlcColumnConfig.GetColumnsForCategories(categories);
            }

            foreach (var col in visibleColumns.Where(c => c.FieldName != "Timestamp"))
            {
                PlcDataGrid.Columns.Add(new DataGridTextColumn
                {
                    Header = col.DisplayName,
                    Binding = new Binding($"Fields[{col.FieldName}]"),
                    Width = col.DataType == "Bool" ? 70 : 100
                });
            }

            PlcDataGrid.ItemsSource = _currentRows;

            if (PlcDataGrid.Items.Count > 0)
                PlcDataGrid.ScrollIntoView(PlcDataGrid.Items[0]);
        }

        private void UpdateNavigation()
        {
            bool hasData = _currentRows.Count > 0;

            FirstPageBtn.IsEnabled = hasData && _hasPrevPage;
            PrevPageBtn.IsEnabled = hasData && _hasPrevPage;
            NextPageBtn.IsEnabled = hasData && _hasNextPage;
            LastPageBtn.IsEnabled = hasData && _hasNextPage;

            PageIndicator.Text = _approxTotal > 0
                ? $"约 {_approxTotal:N0} 条记录"
                : "无数据";

            PlcCountLabel.Text = _approxTotal > 0 ? $" (约 {_approxTotal:N0})" : " (0)";
        }
        #endregion

        #region 分页导航事件 (keyset-based)
        private void FirstPageBtn_Click(object sender, RoutedEventArgs e)
        {
            var result = PlcDataDatabase.GetSnapshotsPageV2(_pageSize, null, 0, true);
            ApplyPageResult(result, isFirst: true);
        }

        private void PrevPageBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_firstRowTs == null) return;
            var result = PlcDataDatabase.GetSnapshotsPageV2(_pageSize, _firstRowTs.Value, _firstRowId, forward: false);
            ApplyPageResult(result, isLast: false);
        }

        private void NextPageBtn_Click(object sender, RoutedEventArgs e)
        {
            if (_lastRowTs == null) return;
            var result = PlcDataDatabase.GetSnapshotsPageV2(_pageSize, _lastRowTs.Value, _lastRowId, forward: true);
            ApplyPageResult(result, isFirst: false);
        }

        private void LastPageBtn_Click(object sender, RoutedEventArgs e)
        {
            var result = PlcDataDatabase.GetLastPageV2(_pageSize);
            ApplyPageResult(result, isFirst: false, isLast: true);
        }

        private void ApplyPageResult(PageResultV2 result, bool isFirst = false, bool isLast = false)
        {
            _currentRows = result.Rows;
            _approxTotal = result.TotalApprox;
            _hasNextPage = isLast ? false : result.HasMore;
            _hasPrevPage = isFirst ? false : true;

            if (_currentRows.Count > 0)
            {
                _firstRowTs = _currentRows[0].Timestamp;
                _firstRowId = _currentRows[0].Id;
                _lastRowTs = _currentRows[_currentRows.Count - 1].Timestamp;
                _lastRowId = _currentRows[_currentRows.Count - 1].Id;
            }

            UpdateNavigation();
            ApplyPlcFilter();
        }

        private void PageSizeCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isLoaded || e.AddedItems.Count == 0) return;

            string text = e.AddedItems[0] is ComboBoxItem item
                ? item.Content?.ToString()
                : e.AddedItems[0]?.ToString();

            if (text != null && int.TryParse(text, out int size))
            {
                _pageSize = size;
                // Reset to first page on page size change
                _firstRowTs = null;
                _firstRowId = 0;
                _lastRowTs = null;
                _lastRowId = 0;
                _hasPrevPage = false;
                _hasNextPage = false;
                LoadPlcData();
            }
        }

        #endregion

        private HashSet<string> GetSelectedCategories()
        {
            var set = new HashSet<string>();
            if (FilterDI.IsChecked == true) set.Add("DI");
            if (FilterDO.IsChecked == true) set.Add("DO");
            if (FilterAI.IsChecked == true) set.Add("AI");
            if (FilterAO.IsChecked == true) set.Add("AO");
            if (FilterManualValve.IsChecked == true) set.Add("ManualValve");
            if (FilterManualAnalog.IsChecked == true) set.Add("ManualAnalog");
            if (FilterMotor.IsChecked == true) set.Add("Motor");
            if (FilterDeviceParam.IsChecked == true) set.Add("DeviceParameter");
            return set;
        }

        #region 配方数据库
        private void LoadRecipes()
        {
            RecipeDatabase.InitializeDatabase();
            var recipes = RecipeDatabase.GetAllRecipes();
            RecipesDataGrid.ItemsSource = recipes;
            RecipeCountLabel.Text = $" ({recipes.Count})";
        }

        private void RefreshRecipesBtn_Click(object sender, RoutedEventArgs e) => LoadRecipes();
        #endregion

        #region 历史报警
        private void LoadHistoryAlarms()
        {
            var mainWindow = Window.GetWindow(this) as MainWindow;
            var historyAlarms = mainWindow?.AlarmPageInstance?.HistoryAlarms;
            if (historyAlarms != null)
            {
                HistoryAlarmsDataGrid.ItemsSource = historyAlarms;
                HistoryAlarmCountLabel.Text = $" ({historyAlarms.Count})";
            }
        }

        private void RefreshHistoryAlarmsBtn_Click(object sender, RoutedEventArgs e) => LoadHistoryAlarms();
        #endregion
    }
}
