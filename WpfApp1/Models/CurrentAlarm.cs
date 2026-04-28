using System;

namespace WpfApp1.Models
{
    /// <summary>
    /// 当前报警（实时发生的报警）
    /// </summary>
    public class CurrentAlarm
    {
        /// <summary>
        /// 报警编号
        /// </summary>
        public string AlarmCode { get; set; }

        /// <summary>
        /// 报警名称
        /// </summary>
        public string AlarmName { get; set; }

        /// <summary>
        /// 报警原因
        /// </summary>
        public string AlarmReason { get; set; }

        /// <summary>
        /// 报警发生时间
        /// </summary>
        public DateTime OccurTime { get; set; }

        /// <summary>
        /// 唯一标识（用于移除特定报警实例）
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();
    }
}
