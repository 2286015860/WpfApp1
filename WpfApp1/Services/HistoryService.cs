using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using WpfApp1.ViewModels;

namespace WpfApp1.Services
{
    /// <summary>
    /// 历史记录服务类 - 负责历史记录的添加、保存、查询等操作
    /// </summary>
    public class HistoryService
    {
        private static HistoryService _instance;
        public static HistoryService Instance => _instance ??= new HistoryService();

        // 数据存储路径
        private readonly string _dataDirectory;
        private readonly string _csvFilePath;
        private readonly string _counterFilePath;

        private HistoryService()
        {
            // 初始化数据目录
            _dataDirectory = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HistoryData");
            _csvFilePath = Path.Combine(_dataDirectory, "HistoryRecords.csv");
            _counterFilePath = Path.Combine(_dataDirectory, "Counter.txt");
            
            // 确保目录存在
            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }

            // 确保CSV文件存在并写入表头
            if (!File.Exists(_csvFilePath))
            {
                File.WriteAllText(_csvFilePath, "RecordNumber,RecipeNumber,RecordTime,IsAlarm,AlarmMessage,CurrentDataFile,VoltageDataFile\n");
            }

            // 确保计数器文件存在
            if (!File.Exists(_counterFilePath))
            {
                File.WriteAllText(_counterFilePath, "0");
            }
        }

        #region 添加历史记录（核心方法）

        /// <summary>
        /// 添加历史记录 - 从PLC读取数据并保存
        /// </summary>
        /// <param name="recipeNumber">配方号（从配方页面读取）</param>
        /// <param name="isAlarm">是否报警</param>
        /// <param name="alarmMessage">报警信息</param>
        /// <param name="readCurrentFromPLC">从PLC读取电流数据的方法</param>
        /// <param name="readVoltageFromPLC">从PLC读取电压数据的方法</param>
        /// <returns>添加的记录ID</returns>
        public async Task<int> AddHistoryRecordAsync(
            string recipeNumber,
            bool isAlarm,
            string alarmMessage,
            Func<double[]> readCurrentFromPLC,
            Func<double[]> readVoltageFromPLC)
        {
            try
            {
                // 1. 从PLC读取数据
                double[] currentData = await Task.Run(() => readCurrentFromPLC());
                double[] voltageData = await Task.Run(() => readVoltageFromPLC());

                // 2. 生成递增的记录编号
                int recordNumber = GenerateNextRecordNumber();

                // 3. 保存数据文件
                string currentFileName = $"Current_{recordNumber}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string voltageFileName = $"Voltage_{recordNumber}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                
                string currentFilePath = Path.Combine(_dataDirectory, currentFileName);
                string voltageFilePath = Path.Combine(_dataDirectory, voltageFileName);

                await Task.Run(() =>
                {
                    SaveDataToFile(currentData, currentFilePath);
                    SaveDataToFile(voltageData, voltageFilePath);
                });

                // 4. 创建记录对象
                var record = new HistoryRecord
                {
                    RecordNumber = recordNumber,
                    RecipeNumber = recipeNumber,
                    RecordTime = DateTime.Now,
                    IsAlarm = isAlarm,
                    AlarmMessage = alarmMessage,
                    CurrentData = currentData,
                    VoltageData = voltageData
                };

                // 5. 保存到CSV索引文件
                await Task.Run(() =>
                {
                    string csvLine = $"{recordNumber},{recipeNumber},{record.RecordTime:yyyy-MM-dd HH:mm:ss},{isAlarm},{alarmMessage},{currentFileName},{voltageFileName}\n";
                    File.AppendAllText(_csvFilePath, csvLine);
                });

                // 6. 触发事件通知
                OnHistoryRecordAdded(record);

                return recordNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加历史记录失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return -1;
            }
        }

        /// <summary>
        /// 添加历史记录 - 简化版（数据已经读取完成）
        /// </summary>
        /// <param name="recipeNumber">配方号</param>
        /// <param name="isAlarm">是否报警</param>
        /// <param name="alarmMessage">报警信息</param>
        /// <param name="currentData">电流数据数组</param>
        /// <param name="voltageData">电压数据数组</param>
        /// <returns>添加的记录ID</returns>
        public async Task<int> AddHistoryRecordAsync(
            string recipeNumber,
            bool isAlarm,
            string alarmMessage,
            double[] currentData,
            double[] voltageData)
        {
            try
            {
                // 1. 生成递增的记录编号
                int recordNumber = GenerateNextRecordNumber();

                // 2. 保存数据文件
                string currentFileName = $"Current_{recordNumber}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                string voltageFileName = $"Voltage_{recordNumber}_{DateTime.Now:yyyyMMdd_HHmmss}.txt";
                
                string currentFilePath = Path.Combine(_dataDirectory, currentFileName);
                string voltageFilePath = Path.Combine(_dataDirectory, voltageFileName);

                await Task.Run(() =>
                {
                    SaveDataToFile(currentData, currentFilePath);
                    SaveDataToFile(voltageData, voltageFilePath);
                });

                // 3. 创建记录对象
                var record = new HistoryRecord
                {
                    RecordNumber = recordNumber,
                    RecipeNumber = recipeNumber,
                    RecordTime = DateTime.Now,
                    IsAlarm = isAlarm,
                    AlarmMessage = alarmMessage,
                    CurrentData = currentData,
                    VoltageData = voltageData
                };

                // 4. 保存到CSV索引文件
                await Task.Run(() =>
                {
                    string csvLine = $"{recordNumber},{recipeNumber},{record.RecordTime:yyyy-MM-dd HH:mm:ss},{isAlarm},{alarmMessage},{currentFileName},{voltageFileName}\n";
                    File.AppendAllText(_csvFilePath, csvLine);
                });

                // 5. 触发事件通知
                OnHistoryRecordAdded(record);

                return recordNumber;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加历史记录失败: {ex.Message}", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return -1;
            }
        }

        #endregion

        #region 查询历史记录

        /// <summary>
        /// 查询所有历史记录
        /// </summary>
        public List<HistoryRecord> QueryAllRecords()
        {
            var records = new List<HistoryRecord>();
            
            if (!File.Exists(_csvFilePath))
                return records;

            var lines = File.ReadAllLines(_csvFilePath).Skip(1); // 跳过表头
            
            foreach (var line in lines)
            {
                if (string.IsNullOrWhiteSpace(line)) continue;
                
                var parts = line.Split(',');
                if (parts.Length >= 7)
                {
                    records.Add(new HistoryRecord
                    {
                        RecordNumber = int.Parse(parts[0]),
                        RecipeNumber = parts[1],
                        RecordTime = DateTime.Parse(parts[2]),
                        IsAlarm = bool.Parse(parts[3]),
                        AlarmMessage = parts[4],
                        // CurrentData 和 VoltageData 延迟加载
                    });
                }
            }

            return records.OrderByDescending(r => r.RecordTime).ToList();
        }

        /// <summary>
        /// 根据配方号查询历史记录
        /// </summary>
        public List<HistoryRecord> QueryByRecipeNumber(string recipeNumber)
        {
            return QueryAllRecords().Where(r => r.RecipeNumber == recipeNumber).ToList();
        }

        /// <summary>
        /// 根据时间范围查询历史记录
        /// </summary>
        public List<HistoryRecord> QueryByTimeRange(DateTime startTime, DateTime endTime)
        {
            return QueryAllRecords()
                .Where(r => r.RecordTime >= startTime && r.RecordTime <= endTime)
                .ToList();
        }

        /// <summary>
        /// 加载记录的详细数据（电流和电压）
        /// </summary>
        public void LoadRecordData(HistoryRecord record)
        {
            if (record.RecordNumber <= 0) return;

            var lines = File.ReadAllLines(_csvFilePath).Skip(1);
            var line = lines.FirstOrDefault(l => l.StartsWith(record.RecordNumber.ToString() + ","));
            
            if (line != null)
            {
                var parts = line.Split(',');
                if (parts.Length >= 7)
                {
                    string currentFileName = parts[5];
                    string voltageFileName = parts[6];

                    string currentFilePath = Path.Combine(_dataDirectory, currentFileName);
                    string voltageFilePath = Path.Combine(_dataDirectory, voltageFileName);

                    if (File.Exists(currentFilePath))
                        record.CurrentData = LoadDataFromFile(currentFilePath);

                    if (File.Exists(voltageFilePath))
                        record.VoltageData = LoadDataFromFile(voltageFilePath);
                }
            }
        }

        #endregion

        #region 导出功能

        /// <summary>
        /// 导出历史记录到CSV文件
        /// </summary>
        public void ExportToCsv(string exportPath, List<HistoryRecord> records)
        {
            var sb = new StringBuilder();
            sb.AppendLine("Id,RecipeNumber,RecordTime,IsAlarm,AlarmMessage,CurrentMax,CurrentMin,CurrentAvg,VoltageMax,VoltageMin,VoltageAvg");

            foreach (var record in records)
            {
                // 加载数据以计算统计信息
                if (record.CurrentData == null)
                    LoadRecordData(record);

                var stats = CalculateStats(record);
                
                sb.AppendLine($"{record.RecordNumber},{record.RecipeNumber},{record.RecordTime:yyyy-MM-dd HH:mm:ss},{record.IsAlarm},{record.AlarmMessage}," +
                             $"{stats.CurrentMax:F2},{stats.CurrentMin:F2},{stats.CurrentAvg:F2}," +
                             $"{stats.VoltageMax:F2},{stats.VoltageMin:F2},{stats.VoltageAvg:F2}");
            }

            File.WriteAllText(exportPath, sb.ToString());
        }

        #endregion

        #region 事件

        /// <summary>
        /// 历史记录添加完成事件
        /// </summary>
        public event EventHandler<HistoryRecord> HistoryRecordAdded;

        private void OnHistoryRecordAdded(HistoryRecord record)
        {
            HistoryRecordAdded?.Invoke(this, record);
        }

        #endregion

        #region 私有方法

        /// <summary>
        /// 生成下一个记录编号（递增序号）
        /// </summary>
        private int GenerateNextRecordNumber()
        {
            // 读取当前计数器值
            int currentNumber = 0;
            if (File.Exists(_counterFilePath))
            {
                string content = File.ReadAllText(_counterFilePath).Trim();
                int.TryParse(content, out currentNumber);
            }

            // 递增编号
            int nextNumber = currentNumber + 1;

            // 保存新的计数器值
            File.WriteAllText(_counterFilePath, nextNumber.ToString());

            return nextNumber;
        }

        private void SaveDataToFile(double[] data, string filePath)
        {
            if (data == null || data.Length == 0) return;

            var sb = new StringBuilder();
            foreach (var value in data)
            {
                sb.AppendLine(value.ToString("F4"));
            }
            File.WriteAllText(filePath, sb.ToString());
        }

        private double[] LoadDataFromFile(string filePath)
        {
            if (!File.Exists(filePath)) return new double[0];

            var lines = File.ReadAllLines(filePath);
            return lines.Where(l => !string.IsNullOrWhiteSpace(l))
                       .Select(l => double.Parse(l))
                       .ToArray();
        }

        private (double CurrentMax, double CurrentMin, double CurrentAvg, double VoltageMax, double VoltageMin, double VoltageAvg) 
            CalculateStats(HistoryRecord record)
        {
            double cMax = 0, cMin = 0, cAvg = 0, vMax = 0, vMin = 0, vAvg = 0;

            if (record.CurrentData?.Length > 0)
            {
                cMax = record.CurrentData.Max();
                cMin = record.CurrentData.Min();
                cAvg = record.CurrentData.Average();
            }

            if (record.VoltageData?.Length > 0)
            {
                vMax = record.VoltageData.Max();
                vMin = record.VoltageData.Min();
                vAvg = record.VoltageData.Average();
            }

            return (cMax, cMin, cAvg, vMax, vMin, vAvg);
        }

        #endregion
    }
}
