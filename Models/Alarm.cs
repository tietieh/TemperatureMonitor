using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    /// <summary>
    /// 报警记录模型
    /// 包含报警信息和处理状态
    /// </summary>
    public class Alarm
    {
        public long Id { get; set; }
        public string DeviceId { get; set; }
        public string AlarmType { get; set; }
        public decimal AlarmValue { get; set; }
        public DateTime AlarmTime { get; set; }
        public bool IsHandled { get; set; }
        public string Handler { get; set; }
        public DateTime? HandleTime { get; set; }
        public string Description { get; set; }
    }
}
