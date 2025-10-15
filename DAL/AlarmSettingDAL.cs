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
    public class AlarmSettingDAL
    {
        // 获取所有报警设置
        public static List<AlarmSetting> GetAllAlarmSettings()
        {
            var settings = new List<AlarmSetting>();
            DBhelper.PrepareSql("SELECT * FROM AlarmSettings ORDER BY SettingID");
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                settings.Add(new AlarmSetting
                {
                    SettingID = Convert.ToInt32(row["SettingID"]),
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    MinTemperature = Convert.ToDecimal(row["MinTemperature"]),
                    MaxTemperature = Convert.ToDecimal(row["MaxTemperature"]),
                    MinHumidity = Convert.ToDecimal(row["MinHumidity"]),
                    MaxHumidity = Convert.ToDecimal(row["MaxHumidity"])
                });
            }
            return settings;
        }
        
        // 根据设备ID获取报警设置
        public static AlarmSetting GetAlarmSettingByDeviceId(int deviceId)
        {
            DBhelper.PrepareSql("SELECT * FROM AlarmSettings WHERE DeviceID = @DeviceID");
            DBhelper.SetParameter("DeviceID", deviceId);
            var dataTable = DBhelper.ExecQuery();
            
            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                return new AlarmSetting
                {
                    SettingID = Convert.ToInt32(row["SettingID"]),
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    MinTemperature = Convert.ToDecimal(row["MinTemperature"]),
                    MaxTemperature = Convert.ToDecimal(row["MaxTemperature"]),
                    MinHumidity = Convert.ToDecimal(row["MinHumidity"]),
                    MaxHumidity = Convert.ToDecimal(row["MaxHumidity"])
                };
            }
            return null;
        }
        
        // 添加报警设置
        public static int AddAlarmSetting(AlarmSetting setting)
        {
            DBhelper.PrepareSql(@"INSERT INTO AlarmSettings (DeviceID, MinTemperature, MaxTemperature, MinHumidity, MaxHumidity) 
                                VALUES (@DeviceID, @MinTemperature, @MaxTemperature, @MinHumidity, @MaxHumidity);
                                SELECT SCOPE_IDENTITY();");
            DBhelper.SetParameter("DeviceID", setting.DeviceID);
            DBhelper.SetParameter("MinTemperature", setting.MinTemperature);
            DBhelper.SetParameter("MaxTemperature", setting.MaxTemperature);
            DBhelper.SetParameter("MinHumidity", setting.MinHumidity);
            DBhelper.SetParameter("MaxHumidity", setting.MaxHumidity);
            
            var result = DBhelper.ExecSclar();
            return Convert.ToInt32(result);
        }
        
        // 根据设备ID更新报警设置
        public static bool UpdateAlarmSettingByDeviceId(AlarmSetting setting)
        {
            DBhelper.PrepareSql(@"UPDATE AlarmSettings SET 
                                MinTemperature = @MinTemperature, 
                                MaxTemperature = @MaxTemperature,
                                MinHumidity = @MinHumidity, 
                                MaxHumidity = @MaxHumidity 
                                WHERE DeviceID = @DeviceID");
            DBhelper.SetParameter("DeviceID", setting.DeviceID);
            DBhelper.SetParameter("MinTemperature", setting.MinTemperature);
            DBhelper.SetParameter("MaxTemperature", setting.MaxTemperature);
            DBhelper.SetParameter("MinHumidity", setting.MinHumidity);
            DBhelper.SetParameter("MaxHumidity", setting.MaxHumidity);
            
            return DBhelper.ExecNonQuery() > 0;
        }
        
        // 删除报警设置
        public static bool DeleteAlarmSetting(int settingId)
        {
            DBhelper.PrepareSql("DELETE FROM AlarmSettings WHERE SettingID = @SettingID");
            DBhelper.SetParameter("SettingID", settingId);
            return DBhelper.ExecNonQuery() > 0;
        }
        
        // 检查设备是否已有报警设置
        public static bool HasAlarmSetting(int deviceId)
        {
            DBhelper.PrepareSql("SELECT COUNT(*) FROM AlarmSettings WHERE DeviceID = @DeviceID");
            DBhelper.SetParameter("DeviceID", deviceId);
            var count = Convert.ToInt32(DBhelper.ExecSclar());
            return count > 0;
        }
        
        // 添加或更新报警设置（如果存在则更新，不存在则添加）
        public static bool AddOrUpdateAlarmSetting(AlarmSetting setting)
        {
            if (HasAlarmSetting(setting.DeviceID))
            {
                return UpdateAlarmSettingByDeviceId(setting);
            }
            else
            {
                return AddAlarmSetting(setting) > 0;
            }
        }
    }
}
