using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    /// <summary>
    /// 报警设置模型
    /// 定义设备的温湿度报警阈值
    /// </summary>
    public class AlarmSetting
    {
        public int SettingID { get; set; }
        public int DeviceID { get; set; }
        public decimal MinTemperature { get; set; }
        public decimal MaxTemperature { get; set; }
        public decimal MinHumidity { get; set; }
        public decimal MaxHumidity { get; set; }
    }
}
