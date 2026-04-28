namespace WpfApp1.Models
{
    /// <summary>
    /// 报警信息定义（从Excel导入的报警库）
    /// </summary>
    public class AlarmInfo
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
    }
}
