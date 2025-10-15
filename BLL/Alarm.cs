using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Models;
using DAL;

namespace BLL
{
    /// <summary>
    /// 报警管理业务逻辑类
    /// 负责报警记录的增删改查、报警设置管理、设备状态监控等功能
    /// </summary>
    public class AlarmManager
    {
        // 获取所有报警记录
        public static List<Models.Alarm> GetAllAlarms()
        {
            return AlarmDAL.GetAllAlarms();
        }
        
        // 获取未处理的报警
        public static List<Models.Alarm> GetUnhandledAlarms()
        {
            return AlarmDAL.GetUnhandledAlarms();
        }
        
        // 获取指定设备的报警记录
        public static List<Models.Alarm> GetAlarmsByDeviceId(int deviceId)
        {
            return AlarmDAL.GetAlarmsByDeviceId(deviceId);
        }
        
        // 获取指定时间范围的报警记录
        public static List<Models.Alarm> GetAlarmsByTimeRange(DateTime startTime, DateTime endTime)
        {
            return AlarmDAL.GetAlarmsByTimeRange(startTime, endTime);
        }
        
        // 处理报警
        public static bool HandleAlarm(long alarmId, string handler)
        {
            return AlarmDAL.HandleAlarm(alarmId, handler);
        }
        
        // 批量处理报警
        public static bool HandleMultipleAlarms(List<long> alarmIds, string handler)
        {
            bool allSuccess = true;
            // 遍历所有报警ID，逐一处理
            foreach (var alarmId in alarmIds)
            {
                if (!AlarmDAL.HandleAlarm(alarmId, handler))
                {
                    allSuccess = false; // 记录处理失败
                }
            }
            return allSuccess;
        }
        
        // 获取报警统计信息
        public static Dictionary<string, int> GetAlarmStatistics(DateTime startTime, DateTime endTime)
        {
            return AlarmDAL.GetAlarmStatistics(startTime, endTime);
        }
        
        // 删除过期报警记录
        public static int CleanupOldAlarms(int keepDays = 30)
        {
            return AlarmDAL.DeleteOldAlarms(keepDays);
        }
        
        // 获取报警设置
        public static List<AlarmSetting> GetAllAlarmSettings()
        {
            return AlarmSettingDAL.GetAllAlarmSettings();
        }
        
        // 获取指定设备的报警设置
        public static AlarmSetting GetAlarmSettingByDeviceId(int deviceId)
        {
            return AlarmSettingDAL.GetAlarmSettingByDeviceId(deviceId);
        }
        
        // 添加或更新报警设置
        public static bool SaveAlarmSetting(AlarmSetting setting)
        {
            // 验证设置参数
            if (!ValidateAlarmSetting(setting))
            {
                return false;
            }
            
            return AlarmSettingDAL.AddOrUpdateAlarmSetting(setting);
        }
        
        // 删除报警设置
        public static bool DeleteAlarmSetting(int settingId)
        {
            return AlarmSettingDAL.DeleteAlarmSetting(settingId);
        }
        
        // 验证报警设置参数的有效性
        private static bool ValidateAlarmSetting(AlarmSetting setting)
        {
            if (setting == null)
                return false;
                
            // 检查设备ID
            if (setting.DeviceID <= 0)
                return false;
                
            // 检查温度范围合理性
            if (setting.MinTemperature >= setting.MaxTemperature)
                return false;
                
            // 检查湿度范围合理性
            if (setting.MinHumidity >= setting.MaxHumidity)
                return false;
                
            // 检查温度值是否在合理范围内
            if (setting.MinTemperature < -50 || setting.MaxTemperature > 100)
                return false;
                
            // 检查湿度值是否在合理范围内
            if (setting.MinHumidity < 0 || setting.MaxHumidity > 100)
                return false;
                
            return true;
        }
        
        // 检查设备是否在线（基于最近数据时间）
        public static bool IsDeviceOnline(int deviceId, int timeoutSeconds = 5)
        {
            var latestData = DataRepository.GetLatestDataByDeviceId(deviceId);
            if (latestData == null)
                return false;
                
            // 计算时间差，判断是否在超时范围内
            var timeDiff = DateTime.Now - latestData.RecordTime;
            return timeDiff.TotalSeconds <= timeoutSeconds;
        }
        
        // 获取设备状态统计
        public static Dictionary<string, int> GetDeviceStatusStatistics()
        {
            var statistics = new Dictionary<string, int>();
            var devices = DeviceRepository.GetAllDevices();
            
            int onlineCount = 0;
            int offlineCount = 0;
            int totalCount = devices.Count;
            
            // 遍历所有设备，统计在线/离线状态
            foreach (var device in devices)
            {
                if (IsDeviceOnline(device.DeviceID))
                {
                    onlineCount++;
                }
                else
                {
                    offlineCount++;
                }
            }
            
            // 返回统计结果
            statistics["TotalDevices"] = totalCount;
            statistics["OnlineDevices"] = onlineCount;
            statistics["OfflineDevices"] = offlineCount;
            
            return statistics;
        }
        
        // 获取今日报警统计
        public static Dictionary<string, int> GetTodayAlarmStatistics()
        {
            var today = DateTime.Today;
            var tomorrow = today.AddDays(1);
            
            return GetAlarmStatistics(today, tomorrow);
        }
        
        // 获取本周报警统计
        public static Dictionary<string, int> GetThisWeekAlarmStatistics()
        {
            var startOfWeek = DateTime.Today.AddDays(-(int)DateTime.Today.DayOfWeek);
            var endOfWeek = startOfWeek.AddDays(7);
            
            return GetAlarmStatistics(startOfWeek, endOfWeek);
        }
        
        // 获取本月报警统计
        public static Dictionary<string, int> GetThisMonthAlarmStatistics()
        {
            var startOfMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            var endOfMonth = startOfMonth.AddMonths(1);
            
            return GetAlarmStatistics(startOfMonth, endOfMonth);
        }
    }
}
