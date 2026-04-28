using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows;
using WpfApp1.ViewModels;

namespace WpfApp1.Services
{
    /// <summary>
    /// HistoryService 使用示例
    /// </summary>
    public class HistoryServiceUsage
    {
        #region 示例1: 在配方执行完成后添加历史记录（推荐方式）

        /// <summary>
        /// 方式1: 从PLC直接读取数据（推荐）
        /// 在配方执行完成或定时记录时调用
        /// </summary>
        public async Task AddRecordExample1(string recipeNumber)
        {
            // 模拟从配方页面获取配方号
            // string recipeNumber = RecipeManager.Instance.CurrentRecipe.RecipeNumber;

            // 模拟报警状态（你可以根据实际情况设置）
            bool isAlarm = false;  // 如果有报警，设为true
            string alarmMessage = "";  // 报警信息

            // 调用服务添加记录
            int recordId = await HistoryService.Instance.AddHistoryRecordAsync(
                recipeNumber: recipeNumber,           // 配方号
                isAlarm: isAlarm,                     // 是否报警
                alarmMessage: alarmMessage,           // 报警信息
                readCurrentFromPLC: ReadCurrentFromPLC,  // 从PLC读取电流的方法
                readVoltageFromPLC: ReadVoltageFromPLC   // 从PLC读取电压的方法
            );

            if (recordId > 0)
            {
                MessageBox.Show($"历史记录已保存，记录ID: {recordId}");
            }
        }

        /// <summary>
        /// 方式2: 数据已经读取完成（适用于数据已缓存的场景）
        /// </summary>
        public async Task AddRecordExample2(string recipeNumber, double[] currentData, double[] voltageData)
        {
            // 假设数据已经从PLC读取并缓存
            int recordId = await HistoryService.Instance.AddHistoryRecordAsync(
                recipeNumber: recipeNumber,
                isAlarm: false,
                alarmMessage: "",
                currentData: currentData,    // 直接传入电流数据
                voltageData: voltageData     // 直接传入电压数据
            );

            if (recordId > 0)
            {
                MessageBox.Show($"历史记录已保存，记录ID: {recordId}");
            }
        }

        #endregion

        #region 示例2: 在后台定时记录

        /// <summary>
        /// 定时记录示例（例如每5分钟记录一次）
        /// </summary>
        public async Task TimerRecordExample(string recipeNumber)
        {
            // 检查是否需要记录（例如配方正在运行）
            bool isRecipeRunning = true;  // 你的判断逻辑

            if (isRecipeRunning)
            {
                await HistoryService.Instance.AddHistoryRecordAsync(
                    recipeNumber: recipeNumber,
                    isAlarm: CheckAlarmStatus(),  // 检查报警状态
                    alarmMessage: GetAlarmMessage(),
                    readCurrentFromPLC: ReadCurrentFromPLC,
                    readVoltageFromPLC: ReadVoltageFromPLC
                );
            }
        }

        #endregion

        #region 示例3: 查询历史记录

        /// <summary>
        /// 查询所有历史记录
        /// </summary>
        public void QueryAllRecordsExample()
        {
            var records = HistoryService.Instance.QueryAllRecords();
            
            // 绑定到ListBox
            // HistoryListBox.ItemsSource = records;
            
            foreach (var record in records)
            {
                Console.WriteLine($"ID: {record.RecordNumber}, 配方: {record.RecipeNumber}, 时间: {record.RecordTime}");
            }
        }

        /// <summary>
        /// 根据配方号查询
        /// </summary>
        public void QueryByRecipeExample(string recipeNumber)
        {
            var records = HistoryService.Instance.QueryByRecipeNumber(recipeNumber);
            // HistoryListBox.ItemsSource = records;
        }

        /// <summary>
        /// 根据时间范围查询
        /// </summary>
        public void QueryByTimeRangeExample(DateTime startTime, DateTime endTime)
        {
            var records = HistoryService.Instance.QueryByTimeRange(startTime, endTime);
            // HistoryListBox.ItemsSource = records;
        }

        /// <summary>
        /// 加载记录详细数据（用于显示曲线）
        /// </summary>
        public void LoadRecordDataExample(HistoryRecord record)
        {
            // 加载电流和电压数据
            HistoryService.Instance.LoadRecordData(record);

            // 现在可以使用 record.CurrentData 和 record.VoltageData 显示曲线
            // CurrentChart.Series[0].Values = new ChartValues<double>(record.CurrentData);
        }

        #endregion

        #region 示例4: 导出历史记录

        /// <summary>
        /// 导出历史记录到CSV
        /// </summary>
        public void ExportExample()
        {
            var records = HistoryService.Instance.QueryAllRecords();
            
            string exportPath = $"Export_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            HistoryService.Instance.ExportToCsv(exportPath, records);
            
            MessageBox.Show($"导出完成: {exportPath}");
        }

        #endregion

        #region 示例5: 在HistoryPage中使用

        /// <summary>
        /// 在HistoryPage中初始化
        /// </summary>
        public void InitializeHistoryPage(HistoryViewModel viewModel)
        {
            // 1. 加载所有历史记录
            var records = HistoryService.Instance.QueryAllRecords();
            
            // 2. 设置到ViewModel
            viewModel.HistoryRecords.Clear();
            foreach (var record in records)
            {
                viewModel.HistoryRecords.Add(record);
            }

            // 3. 订阅新记录添加事件（实时更新）
            HistoryService.Instance.HistoryRecordAdded += (sender, newRecord) =>
            {
                // 在UI线程上更新
                Application.Current.Dispatcher.Invoke(() =>
                {
                    viewModel.HistoryRecords.Insert(0, newRecord);  // 插入到最前面
                });
            };
        }

        /// <summary>
        /// 选中记录时加载数据
        /// </summary>
        public void OnRecordSelected(HistoryRecord selectedRecord, HistoryViewModel viewModel)
        {
            if (selectedRecord == null) return;

            // 加载详细数据
            HistoryService.Instance.LoadRecordData(selectedRecord);

            // 更新ViewModel
            viewModel.SelectedRecord = selectedRecord;
            viewModel.UpdateChartData(selectedRecord);
        }

        #endregion

        #region 模拟PLC读取方法（你需要替换为实际的PLC通信代码）

        /// <summary>
        /// 从PLC读取电流数据 - 你需要替换为实际的PLC通信代码
        /// </summary>
        private double[] ReadCurrentFromPLC()
        {
            // TODO: 替换为实际的PLC读取代码
            // 示例：
            // return PLCCommunication.ReadCurrentData();

            // 模拟数据（用于测试）
            var random = new Random();
            return Enumerable.Range(0, 100)
                .Select(i => 10.0 + random.NextDouble() * 5.0)
                .ToArray();
        }

        /// <summary>
        /// 从PLC读取电压数据 - 你需要替换为实际的PLC通信代码
        /// </summary>
        private double[] ReadVoltageFromPLC()
        {
            // TODO: 替换为实际的PLC读取代码
            // 示例：
            // return PLCCommunication.ReadVoltageData();

            // 模拟数据（用于测试）
            var random = new Random();
            return Enumerable.Range(0, 100)
                .Select(i => 220.0 + random.NextDouble() * 10.0)
                .ToArray();
        }

        private bool CheckAlarmStatus()
        {
            // TODO: 检查PLC报警状态
            return false;
        }

        private string GetAlarmMessage()
        {
            // TODO: 获取报警信息
            return "";
        }

        #endregion
    }
}
