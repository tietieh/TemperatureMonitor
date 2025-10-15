using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    /// <summary>
    /// 传感器数据模型
    /// 包含温湿度数据和记录时间
    /// </summary>
    public class SensorData
    {

        public long DataID { get; set; }
        public int DeviceID { get; set; }
        public decimal Temperature { get; set; }
        public decimal Humidity { get; set; }
        public DateTime RecordTime { get; set; }
        public string DeviceName { get; set; } 
    }
}
