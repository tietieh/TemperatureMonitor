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
    public class AlarmDAL
    {
        // 添加报警记录
        public static bool AddAlarm(Alarm alarm)
        {
            DBhelper.PrepareSql(@"INSERT INTO AlarmLogs (DeviceID, AlarmType, AlarmValue, AlarmTime, IsHandled) 
                                VALUES (@DeviceID, @AlarmType, @AlarmValue, @AlarmTime, @IsHandled)");
            DBhelper.SetParameter("DeviceID", alarm.DeviceId);
            DBhelper.SetParameter("AlarmType", alarm.AlarmType);
            DBhelper.SetParameter("AlarmValue", alarm.AlarmValue);
            DBhelper.SetParameter("AlarmTime", alarm.AlarmTime);
            DBhelper.SetParameter("IsHandled", alarm.IsHandled);
            
            return DBhelper.ExecNonQuery() > 0;
        }
        
        // 获取所有报警记录
        public static List<Alarm> GetAllAlarms()
        {
            var alarms = new List<Alarm>();
            DBhelper.PrepareSql(@"SELECT al.LogID, al.DeviceID, al.AlarmType, al.AlarmValue, 
                                al.AlarmTime, al.IsHandled, d.DeviceName 
                                FROM AlarmLogs al 
                                INNER JOIN Devices d ON al.DeviceID = d.DeviceID 
                                ORDER BY al.AlarmTime DESC");
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                alarms.Add(new Alarm
                {
                    Id = Convert.ToInt64(row["LogID"]),
                    DeviceId = row["DeviceID"].ToString(),
                    AlarmType = row["AlarmType"].ToString(),
                    AlarmValue = Convert.ToDecimal(row["AlarmValue"]),
                    AlarmTime = Convert.ToDateTime(row["AlarmTime"]),
                    IsHandled = Convert.ToBoolean(row["IsHandled"]),
                    HandleTime = null,
                });
            }
            return alarms;
        }
        
        // 获取未处理的报警
        public static List<Alarm> GetUnhandledAlarms()
        {
            var alarms = new List<Alarm>();
            DBhelper.PrepareSql(@"SELECT al.LogID, al.DeviceID, al.AlarmType, al.AlarmValue, 
                                al.AlarmTime, al.IsHandled, d.DeviceName 
                                FROM AlarmLogs al 
                                INNER JOIN Devices d ON al.DeviceID = d.DeviceID 
                                WHERE al.IsHandled = 0 
                                ORDER BY al.AlarmTime DESC");
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                alarms.Add(new Alarm
                {
                    Id = Convert.ToInt64(row["LogID"]),
                    DeviceId = row["DeviceID"].ToString(),
                    AlarmType = row["AlarmType"].ToString(),
                    AlarmValue = Convert.ToDecimal(row["AlarmValue"]),
                    AlarmTime = Convert.ToDateTime(row["AlarmTime"]),
                    IsHandled = Convert.ToBoolean(row["IsHandled"]),
                    HandleTime = null,
                });
            }
            return alarms;
        }
        
        // 处理报警
        public static bool HandleAlarm(long alarmId, string handler)
        {
            DBhelper.PrepareSql("UPDATE AlarmLogs SET IsHandled = 1 WHERE LogID = @LogID");
            DBhelper.SetParameter("LogID", alarmId);
            return DBhelper.ExecNonQuery() > 0;
        }
        
        // 获取指定设备的报警记录
        public static List<Alarm> GetAlarmsByDeviceId(int deviceId)
        {
            var alarms = new List<Alarm>();
            DBhelper.PrepareSql(@"SELECT al.LogID, al.DeviceID, al.AlarmType, al.AlarmValue, 
                                al.AlarmTime, al.IsHandled, d.DeviceName 
                                FROM AlarmLogs al 
                                INNER JOIN Devices d ON al.DeviceID = d.DeviceID 
                                WHERE al.DeviceID = @DeviceID 
                                ORDER BY al.AlarmTime DESC");
            DBhelper.SetParameter("DeviceID", deviceId);
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                alarms.Add(new Alarm
                {
                    Id = Convert.ToInt64(row["LogID"]),
                    DeviceId = row["DeviceID"].ToString(),
                    AlarmType = row["AlarmType"].ToString(),
                    AlarmValue = Convert.ToDecimal(row["AlarmValue"]),
                    AlarmTime = Convert.ToDateTime(row["AlarmTime"]),
                    IsHandled = Convert.ToBoolean(row["IsHandled"]),
                    HandleTime = null,
                });
            }
            return alarms;
        }
        
        // 获取指定时间范围的报警记录
        public static List<Alarm> GetAlarmsByTimeRange(DateTime startTime, DateTime endTime)
        {
            var alarms = new List<Alarm>();
            DBhelper.PrepareSql(@"SELECT al.LogID, al.DeviceID, al.AlarmType, al.AlarmValue, 
                                al.AlarmTime, al.IsHandled, d.DeviceName 
                                FROM AlarmLogs al 
                                INNER JOIN Devices d ON al.DeviceID = d.DeviceID 
                                WHERE al.AlarmTime >= @StartTime AND al.AlarmTime <= @EndTime 
                                ORDER BY al.AlarmTime DESC");
            DBhelper.SetParameter("StartTime", startTime);
            DBhelper.SetParameter("EndTime", endTime);
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                alarms.Add(new Alarm
                {
                    Id = Convert.ToInt64(row["LogID"]),
                    DeviceId = row["DeviceID"].ToString(),
                    AlarmType = row["AlarmType"].ToString(),
                    AlarmValue = Convert.ToDecimal(row["AlarmValue"]),
                    AlarmTime = Convert.ToDateTime(row["AlarmTime"]),
                    IsHandled = Convert.ToBoolean(row["IsHandled"]),
                    HandleTime = null,
                });
            }
            return alarms;
        }
        
        // 删除过期报警记录
        public static int DeleteOldAlarms(int keepDays)
        {
            DBhelper.PrepareSql("DELETE FROM AlarmLogs WHERE AlarmTime < DATEADD(DAY, -@KeepDays, GETDATE())");
            DBhelper.SetParameter("KeepDays", keepDays);
            return DBhelper.ExecNonQuery();
        }
        
        // 获取报警统计信息
        public static Dictionary<string, int> GetAlarmStatistics(DateTime startTime, DateTime endTime)
        {
            var statistics = new Dictionary<string, int>();
            
            // 总报警数
            DBhelper.PrepareSql(@"SELECT COUNT(*) FROM AlarmLogs 
                                WHERE AlarmTime >= @StartTime AND AlarmTime <= @EndTime");
            DBhelper.SetParameter("StartTime", startTime);
            DBhelper.SetParameter("EndTime", endTime);
            statistics["TotalAlarms"] = Convert.ToInt32(DBhelper.ExecSclar());
            
            // 未处理报警数
            DBhelper.PrepareSql(@"SELECT COUNT(*) FROM AlarmLogs 
                                WHERE AlarmTime >= @StartTime AND AlarmTime <= @EndTime AND IsHandled = 0");
            DBhelper.SetParameter("StartTime", startTime);
            DBhelper.SetParameter("EndTime", endTime);
            statistics["UnhandledAlarms"] = Convert.ToInt32(DBhelper.ExecSclar());
            
            // 已处理报警数
            statistics["HandledAlarms"] = statistics["TotalAlarms"] - statistics["UnhandledAlarms"];
            
            return statistics;
        }
    }
}
