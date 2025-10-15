using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Models
{
    /// <summary>
    /// 设备信息模型
    /// 包含设备的配置信息和状态
    /// </summary>
    public class Device
    {
        public int DeviceID { get; set; }
        public string DeviceName { get; set; }
        public string IPAddress { get; set; }
        public int Port { get; set; } = 502;
        public byte SlaveID { get; set; } = 1;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedTime { get; set; }
        public DeviceStatus Status { get; set; } = DeviceStatus.Offline;
    }
    /// <summary>
    /// 设备状态枚举
    /// </summary>
    public enum DeviceStatus
    {
        Online,   // 在线
        Offline,  // 离线
        Error     // 错误
    }
}
