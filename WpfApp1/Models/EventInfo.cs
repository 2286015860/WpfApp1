using System;

namespace WpfApp1.Models
{
    /// <summary>
    /// 事件信息
    /// </summary>
    public class EventInfo
    {
        /// <summary>
        /// 唯一标识
        /// </summary>
        public Guid Id { get; set; } = Guid.NewGuid();

        /// <summary>
        /// 事件编号
        /// </summary>
        public string EventNumber { get; set; }
        
        /// <summary>
        /// 事件名称
        /// </summary>
        public string EventName { get; set; }

        /// <summary>
        /// 用户名
        /// </summary>
        public string UserName { get; set; }

        /// <summary>
        /// 发生时间
        /// </summary>
        public DateTime OccurTime { get; set; }
    }
}
