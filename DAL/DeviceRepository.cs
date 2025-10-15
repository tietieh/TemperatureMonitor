using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using System.Data;
using DBhelp;

namespace DAL
{
    public class DeviceRepository
    {
        // 获取所有设备
        public static List<Device> GetAllDevices()
        {
            var devices = new List<Device>();
            DBhelper.PrepareSql("SELECT * FROM Devices ORDER BY DeviceID");
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                devices.Add(new Device
                {
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    DeviceName = row["DeviceName"].ToString(),
                    IPAddress = row["IPAddress"].ToString(),
                    Port = Convert.ToInt32(row["Port"]),
                    SlaveID = Convert.ToByte(row["SlaveID"]),
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    CreatedTime = Convert.ToDateTime(row["CreatedTime"]),
                    Status = DeviceStatus.Offline // 默认离线状态
                });
            }
            return devices;
        }
        
        // 根据ID获取设备
        public static Device GetDeviceById(int deviceId)
        {
            DBhelper.PrepareSql("SELECT * FROM Devices WHERE DeviceID = @DeviceID");
            DBhelper.SetParameter("DeviceID", deviceId);
            var dataTable = DBhelper.ExecQuery();
            
            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                return new Device
                {
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    DeviceName = row["DeviceName"].ToString(),
                    IPAddress = row["IPAddress"].ToString(),
                    Port = Convert.ToInt32(row["Port"]),
                    SlaveID = Convert.ToByte(row["SlaveID"]),
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    CreatedTime = Convert.ToDateTime(row["CreatedTime"]),
                    Status = DeviceStatus.Offline
                };
            }
            return null;
        }
        
        // 添加设备
        public static int AddDevice(Device device)
        {
            DBhelper.PrepareSql(@"INSERT INTO Devices (DeviceName, IPAddress, Port, SlaveID, IsActive, CreatedTime) 
                                VALUES (@DeviceName, @IPAddress, @Port, @SlaveID, @IsActive, @CreatedTime);
                                SELECT SCOPE_IDENTITY();");
            DBhelper.SetParameter("DeviceName", device.DeviceName);
            DBhelper.SetParameter("IPAddress", device.IPAddress);
            DBhelper.SetParameter("Port", device.Port);
            DBhelper.SetParameter("SlaveID", device.SlaveID);
            DBhelper.SetParameter("IsActive", device.IsActive);
            DBhelper.SetParameter("CreatedTime", device.CreatedTime);
            
            var result = DBhelper.ExecSclar();
            return Convert.ToInt32(result);
        }
        
        // 更新设备
        public static bool UpdateDevice(Device device)
        {
            DBhelper.PrepareSql(@"UPDATE Devices SET DeviceName = @DeviceName, IPAddress = @IPAddress, 
                                Port = @Port, SlaveID = @SlaveID, IsActive = @IsActive 
                                WHERE DeviceID = @DeviceID");
            DBhelper.SetParameter("DeviceID", device.DeviceID);
            DBhelper.SetParameter("DeviceName", device.DeviceName);
            DBhelper.SetParameter("IPAddress", device.IPAddress);
            DBhelper.SetParameter("Port", device.Port);
            DBhelper.SetParameter("SlaveID", device.SlaveID);
            DBhelper.SetParameter("IsActive", device.IsActive);
            
            return DBhelper.ExecNonQuery() > 0;
        }
        
        // 删除设备
        public static bool DeleteDevice(int deviceId)
        {
            DBhelper.PrepareSql("DELETE FROM Devices WHERE DeviceID = @DeviceID");
            DBhelper.SetParameter("DeviceID", deviceId);
            return DBhelper.ExecNonQuery() > 0;
        }
        
        // 获取活跃设备
        public static List<Device> GetActiveDevices()
        {
            var devices = new List<Device>();
            DBhelper.PrepareSql("SELECT * FROM Devices WHERE IsActive = 1 ORDER BY DeviceID");
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                devices.Add(new Device
                {
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    DeviceName = row["DeviceName"].ToString(),
                    IPAddress = row["IPAddress"].ToString(),
                    Port = Convert.ToInt32(row["Port"]),
                    SlaveID = Convert.ToByte(row["SlaveID"]),
                    IsActive = Convert.ToBoolean(row["IsActive"]),
                    CreatedTime = Convert.ToDateTime(row["CreatedTime"]),
                    Status = DeviceStatus.Offline
                });
            }
            return devices;
        }

        //检查设备名称是否存在
        public static bool DeviceNameExists(string deviceName, int excludeId = 0)
        {
            string sql = excludeId > 0 ? 
                "SELECT COUNT(*) FROM Devices WHERE DeviceName = @DeviceName AND DeviceID != @ExcludeId" :
                "SELECT COUNT(*) FROM Devices WHERE DeviceName = @DeviceName";
                
            DBhelper.PrepareSql(sql);
            DBhelper.SetParameter("DeviceName", deviceName);
            if (excludeId > 0)
            {
                DBhelper.SetParameter("ExcludeId", excludeId);
            }
            
            var count = Convert.ToInt32(DBhelper.ExecSclar());
            return count > 0;
        }
    }
}
