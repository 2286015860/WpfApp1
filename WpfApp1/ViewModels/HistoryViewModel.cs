using LiveCharts;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Media;

namespace WpfApp1.ViewModels
{
    /// <summary>
    /// 历史记录ViewModel - 用于HistoryPage的数据绑定
    /// </summary>
    public class HistoryViewModel : INotifyPropertyChanged
    {
        #region 属性定义

        /// <summary>
        /// 配方号列表（用于ComboBox绑定）
        /// </summary>
        public ObservableCollection<string> RecipeNumbers { get; set; }

        /// <summary>
        /// 选中的配方号
        /// </summary>
        private string _selectedRecipeNumber;
        public string SelectedRecipeNumber
        {
            get => _selectedRecipeNumber;
            set
            {
                _selectedRecipeNumber = value;
                OnPropertyChanged(nameof(SelectedRecipeNumber));
            }
        }

        /// <summary>
        /// 历史记录列表
        /// </summary>
        public ObservableCollection<HistoryRecord> HistoryRecords { get; set; }

        /// <summary>
        /// 选中的历史记录
        /// </summary>
        private HistoryRecord _selectedRecord;
        public HistoryRecord SelectedRecord
        {
            get => _selectedRecord;
            set
            {
                _selectedRecord = value;
                OnPropertyChanged(nameof(SelectedRecord));
                OnPropertyChanged(nameof(CurrentRecipeDisplay));
                OnPropertyChanged(nameof(CurrentTimeDisplay));
                OnPropertyChanged(nameof(IsAlarm));
                OnPropertyChanged(nameof(AlarmStatusText));
                OnPropertyChanged(nameof(AlarmStatusBrush));
            }
        }

        /// <summary>
        /// 电流曲线数据 - 用于代码绑定到图表
        /// </summary>
        public ChartValues<double> CurrentValues { get; set; }

        /// <summary>
        /// 电压曲线数据 - 用于代码绑定到图表
        /// </summary>
        public ChartValues<double> VoltageValues { get; set; }

        /// <summary>
        /// 当前显示信息
        /// </summary>
        public string CurrentRecipeDisplay => SelectedRecord?.RecipeNumber ?? "--";
        public string CurrentTimeDisplay => SelectedRecord?.RecordTime.ToString("yyyy-MM-dd HH:mm:ss") ?? "--";
        public bool IsAlarm => SelectedRecord?.IsAlarm ?? false;
        public string AlarmStatusText => IsAlarm ? "报警" : "正常";
        public Brush AlarmStatusBrush => IsAlarm ? Brushes.Red : Brushes.Green;

        /// <summary>
        /// 统计信息
        /// </summary>
        private double _currentMax;
        public double CurrentMax
        {
            get => _currentMax;
            set { _currentMax = value; OnPropertyChanged(nameof(CurrentMax)); }
        }

        private double _currentMin;
        public double CurrentMin
        {
            get => _currentMin;
            set { _currentMin = value; OnPropertyChanged(nameof(CurrentMin)); }
        }

        private double _currentAvg;
        public double CurrentAvg
        {
            get => _currentAvg;
            set { _currentAvg = value; OnPropertyChanged(nameof(CurrentAvg)); }
        }

        private double _voltageMax;
        public double VoltageMax
        {
            get => _voltageMax;
            set { _voltageMax = value; OnPropertyChanged(nameof(VoltageMax)); }
        }

        private double _voltageMin;
        public double VoltageMin
        {
            get => _voltageMin;
            set { _voltageMin = value; OnPropertyChanged(nameof(VoltageMin)); }
        }

        private double _voltageAvg;
        public double VoltageAvg
        {
            get => _voltageAvg;
            set { _voltageAvg = value; OnPropertyChanged(nameof(VoltageAvg)); }
        }

        #endregion

        #region 构造函数

        public HistoryViewModel()
        {
            RecipeNumbers = new ObservableCollection<string>();
            HistoryRecords = new ObservableCollection<HistoryRecord>();
            CurrentValues = new ChartValues<double>();
            VoltageValues = new ChartValues<double>();
        }

        #endregion

        #region 方法

        /// <summary>
        /// 查询历史记录（根据配方号和时间范围）
        /// </summary>
        public void QueryHistory(string recipeNumber, DateTime startTime, DateTime endTime)
        {
            // TODO: 从数据库查询历史记录
            // 示例：根据配方号和时间范围查询数据库
        }

        /// <summary>
        /// 更新曲线数据（当选中某条记录时调用）
        /// 从PLC获取的只有原始数据，图表在这里建立
        /// </summary>
        public void UpdateChartData(HistoryRecord record)
        {
            CurrentValues.Clear();
            VoltageValues.Clear();

            if (record?.CurrentData != null && record.CurrentData.Length > 0)
            {
                CurrentValues.AddRange(record.CurrentData);
                CalculateCurrentStats(record.CurrentData);
            }

            if (record?.VoltageData != null && record.VoltageData.Length > 0)
            {
                VoltageValues.AddRange(record.VoltageData);
                CalculateVoltageStats(record.VoltageData);
            }
        }

        /// <summary>
        /// 从PLC读取数据并创建图表
        /// </summary>
        public void LoadDataFromPLC(string recipeNumber)
        {
            // TODO: 从PLC读取电流和电压数据
            // 示例：
            // double[] currentData = PLC.ReadCurrentData(recipeNumber);
            // double[] voltageData = PLC.ReadVoltageData(recipeNumber);
            
            // 然后更新图表
            // CurrentValues.Clear();
            // CurrentValues.AddRange(currentData);
            // VoltageValues.Clear();
            // VoltageValues.AddRange(voltageData);
        }

        /// <summary>
        /// 计算电流统计信息
        /// </summary>
        private void CalculateCurrentStats(double[] data)
        {
            if (data == null || data.Length == 0) return;

            double max = double.MinValue;
            double min = double.MaxValue;
            double sum = 0;

            foreach (var value in data)
            {
                if (value > max) max = value;
                if (value < min) min = value;
                sum += value;
            }

            CurrentMax = max;
            CurrentMin = min;
            CurrentAvg = Math.Round(sum / data.Length, 2);
        }

        /// <summary>
        /// 计算电压统计信息
        /// </summary>
        private void CalculateVoltageStats(double[] data)
        {
            if (data == null || data.Length == 0) return;

            double max = double.MinValue;
            double min = double.MaxValue;
            double sum = 0;

            foreach (var value in data)
            {
                if (value > max) max = value;
                if (value < min) min = value;
                sum += value;
            }

            VoltageMax = max;
            VoltageMin = min;
            VoltageAvg = Math.Round(sum / data.Length, 2);
        }

        /// <summary>
        /// 导出历史记录到文件
        /// </summary>
        public void ExportHistory(string filePath)
        {
            // TODO: 实现导出功能（CSV/Excel）
        }

        /// <summary>
        /// 刷新数据（从PLC读取最新数据）
        /// </summary>
        public void RefreshData()
        {
            // TODO: 从PLC读取实时数据并更新
        }

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler PropertyChanged;

        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }

    /// <summary>
    /// 历史记录数据模型
    /// </summary>
    public class HistoryRecord
    {
        /// <summary>
        /// 记录编号（递增序号，从1开始）
        /// </summary>
        public int RecordNumber { get; set; }

        /// <summary>
        /// 配方号
        /// </summary>
        public string RecipeNumber { get; set; }

        /// <summary>
        /// 记录时间
        /// </summary>
        public DateTime RecordTime { get; set; }

        /// <summary>
        /// 是否报警
        /// </summary>
        public bool IsAlarm { get; set; }

        /// <summary>
        /// 报警信息
        /// </summary>
        public string AlarmMessage { get; set; }

        /// <summary>
        /// 电流数据数组（从PLC读取的原始数据）
        /// </summary>
        public double[] CurrentData { get; set; }

        /// <summary>
        /// 电压数据数组（从PLC读取的原始数据）
        /// </summary>
        public double[] VoltageData { get; set; }

        /// <summary>
        /// 数据点数量
        /// </summary>
        public int DataPointCount => CurrentData?.Length ?? 0;
    }

    /// <summary>
    /// 报警状态转换器（用于ListBox中的颜色显示）
    /// </summary>
    public class AlarmBrushConverter : System.Windows.Data.IValueConverter
    {
        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            if (value is bool isAlarm)
            {
                return isAlarm ? Brushes.Red : Brushes.Green;
            }
            return Brushes.Gray;
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture)
        {
            throw new NotImplementedException();
        }
    }

    /// <summary>
    /// 报警文本转换器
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
}
