using System;

namespace WpfApp1.Models
{
    /// <summary>
    /// 历史报警（已发生并记录的报警）
    /// </summary>
    public class HistoryAlarm
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// 报警编号（同AlarmCode，为了符合用户要求）
        /// </summary>
        public string AlarmNumber { get; set; }

        /// <summary>
        /// 报警代码
        /// </summary>
        public string AlarmCode { get; set; }

        /// <summary>
        /// 报警名称
        /// </summary>
        public string AlarmName { get; set; }

        /// <summary>
        /// 报警发生时间
        /// </summary>
        public DateTime OccurTime { get; set; }

        /// <summary>
        /// 报警解除时间
        /// </summary>
        public DateTime? ClearTime { get; set; }

        /// <summary>
        /// 当前用户（触发报警时的用户）
        /// </summary>
        public string CurrentUser { get; set; }

        /// <summary>
        /// 报警状态
        /// </summary>
        public string Status { get; set; }
    }
}
