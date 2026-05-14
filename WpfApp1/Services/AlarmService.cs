using ClosedXML.Excel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Windows;
using WpfApp1.Models;

namespace WpfApp1.Services
{
    /// <summary>
    /// 报警服务 - 管理报警信息库和当前报警
    /// </summary>
    public class AlarmService
    {
        private static AlarmService _instance;
        public static AlarmService Instance => _instance ??= new AlarmService();

        // 报警信息库（从Excel导入）
        private readonly Dictionary<string, AlarmInfo> _alarmLibrary;

        // 当前报警列表
        public ObservableCollection<CurrentAlarm> CurrentAlarms { get; private set; }

        // 报警发生事件
        public event EventHandler<CurrentAlarm> AlarmOccurred;

        // 报警解除事件
        public event EventHandler<CurrentAlarm> AlarmCleared;

        private AlarmService()
        {
            _alarmLibrary = new Dictionary<string, AlarmInfo>();
            CurrentAlarms = new ObservableCollection<CurrentAlarm>();
        }

        #region Excel导入

        /// <summary>
        /// 从Excel文件导入报警信息库
        /// </summary>
        /// <param name="filePath">Excel文件路径</param>
        /// <param name="clearExisting">是否清空现有数据</param>
        public void ImportFromExcel(string filePath, bool clearExisting = true)
        {
            if (!File.Exists(filePath))
            {
                MessageBox.Show("文件不存在！", "错误", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            int importedCount = 0;

            try
            {
                if (clearExisting)
                {
                    _alarmLibrary.Clear();
                }

                using (var workbook = new XLWorkbook(filePath))
                {
                    var worksheet = workbook.Worksheet(1);
                    var rows = worksheet.RangeUsed().RowsUsed();

                    // 跳过表头行
                    bool isFirstRow = true;

                    foreach (var row in rows)
                    {
                        if (isFirstRow)
                        {
                            isFirstRow = false;
                            continue;
                        }

                        string alarmCode = row.Cell(1).GetString()?.Trim();
                        string alarmName = row.Cell(2).GetString()?.Trim();
                        string alarmReason = row.Cell(3).GetString()?.Trim();

                        if (!string.IsNullOrEmpty(alarmCode))
                        {
                            _alarmLibrary[alarmCode] = new AlarmInfo
                            {
                                AlarmCode = alarmCode,
                                AlarmName = alarmName,
                                AlarmReason = alarmReason
                            };
                            importedCount++;
                        }
                    }
                }

                MessageBox.Show($"成功导入 {importedCount} 条报警信息！", "导入成功", 
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导入失败：{ex.Message}", "错误", 
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        /// <summary>
        /// 获取报警信息库中的所有报警
        /// </summary>
        public List<AlarmInfo> GetAllAlarmInfos()
        {
            return _alarmLibrary.Values.ToList();
        }

        /// <summary>
        /// 根据报警编号获取报警信息
        /// </summary>
        public AlarmInfo GetAlarmInfo(string alarmCode)
        {
            _alarmLibrary.TryGetValue(alarmCode, out var alarmInfo);
            return alarmInfo;
        }

        /// <summary>
        /// 检查报警信息库是否已导入
        /// </summary>
        public bool HasAlarmLibrary => _alarmLibrary.Count > 0;

        /// <summary>
        /// 获取报警信息库数量
        /// </summary>
        public int AlarmLibraryCount => _alarmLibrary.Count;

        #endregion

        #region 当前报警管理

        /// <summary>
        /// 添加报警（根据报警编号）
        /// </summary>
        /// <param name="alarmCode">报警编号</param>
        /// <returns>是否成功添加</returns>
        public bool AddAlarm(string alarmCode)
        {
            // 查找报警信息
            if (!_alarmLibrary.TryGetValue(alarmCode, out var alarmInfo))
            {
                // 报警编号不存在于报警库中
                System.Diagnostics.Debug.WriteLine($"报警编号 {alarmCode} 不存在于报警库中");
                return false;
            }

            // 检查是否已存在相同的报警
            var existingAlarm = CurrentAlarms.FirstOrDefault(a => a.AlarmCode == alarmCode);
            if (existingAlarm != null)
            {
                // 报警已存在，不重复添加
                return false;
            }

            // 创建当前报警
            var currentAlarm = new CurrentAlarm
            {
                AlarmCode = alarmInfo.AlarmCode,
                AlarmName = alarmInfo.AlarmName,
                AlarmReason = alarmInfo.AlarmReason,
                OccurTime = DateTime.Now
            };

            // 添加到当前报警列表
            CurrentAlarms.Add(currentAlarm);

            // 触发报警发生事件
            AlarmOccurred?.Invoke(this, currentAlarm);

            System.Diagnostics.Debug.WriteLine($"报警发生：{alarmCode} - {alarmInfo.AlarmName}");
            return true;
        }

        /// <summary>
        /// 批量添加报警
        /// </summary>
        public void AddAlarms(IEnumerable<string> alarmCodes)
        {
            foreach (var code in alarmCodes)
            {
                AddAlarm(code);
            }
        }

        /// <summary>
        /// 移除报警（根据报警编号）
        /// </summary>
        /// <param name="alarmCode">报警编号</param>
        /// <returns>是否成功移除</returns>
        public bool RemoveAlarm(string alarmCode)
        {
            var alarm = CurrentAlarms.FirstOrDefault(a => a.AlarmCode == alarmCode);
            if (alarm != null)
            {
                CurrentAlarms.Remove(alarm);
                AlarmCleared?.Invoke(this, alarm);
                System.Diagnostics.Debug.WriteLine($"报警解除：{alarmCode}");
                return true;
            }
            return false;
        }

        /// <summary>
        /// 根据唯一ID移除报警
        /// </summary>
        public bool RemoveAlarmById(Guid alarmId)
        {
            var alarm = CurrentAlarms.FirstOrDefault(a => a.Id == alarmId);
            if (alarm != null)
            {
                CurrentAlarms.Remove(alarm);
                AlarmCleared?.Invoke(this, alarm);
                System.Diagnostics.Debug.WriteLine($"报警解除：{alarm.AlarmCode}");
                return true;
            }
            return false;
        }

        /// <summary>
        /// 清除所有当前报警
        /// </summary>
        public void ClearAllAlarms()
        {
            var alarmsToClear = CurrentAlarms.ToList();
            CurrentAlarms.Clear();

            foreach (var alarm in alarmsToClear)
            {
                AlarmCleared?.Invoke(this, alarm);
            }

            System.Diagnostics.Debug.WriteLine("所有报警已清除");
        }

        /// <summary>
        /// 检查是否存在指定报警
        /// </summary>
        public bool HasAlarm(string alarmCode)
        {
            return CurrentAlarms.Any(a => a.AlarmCode == alarmCode);
        }

        /// <summary>
        /// 获取当前报警数量
        /// </summary>
        public int CurrentAlarmCount => CurrentAlarms.Count;

        /// <summary>
        /// 是否有当前报警
        /// </summary>
        public bool HasCurrentAlarms => CurrentAlarms.Count > 0;

        /// <summary>
        /// 直接添加报警（无需报警库中预先存在）
        /// </summary>
        public CurrentAlarm AddAlarmDirect(string alarmCode, string alarmName, string alarmReason)
        {
            var existingAlarm = CurrentAlarms.FirstOrDefault(a => a.AlarmCode == alarmCode);
            if (existingAlarm != null)
                return null;

            var currentAlarm = new CurrentAlarm
            {
                AlarmCode = alarmCode,
                AlarmName = alarmName,
                AlarmReason = alarmReason,
                OccurTime = DateTime.Now
            };

            CurrentAlarms.Add(currentAlarm);
            AlarmOccurred?.Invoke(this, currentAlarm);

            System.Diagnostics.Debug.WriteLine($"报警发生（直接）：{alarmCode} - {alarmName}");
            return currentAlarm;
        }

        #endregion
    }
}
