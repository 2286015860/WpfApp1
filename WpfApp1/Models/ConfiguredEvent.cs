using System;

namespace WpfApp1.Models
{
    /// <summary>
    /// 流程可选事件主数据。
    /// </summary>
    public class ConfiguredEvent
    {
        public Guid Id { get; set; } = Guid.NewGuid();

        public string Code { get; set; }

        public string Name { get; set; }

        public bool IsEnabled { get; set; } = true;
    }
}
