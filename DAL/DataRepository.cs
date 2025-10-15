using Microsoft.Data.SqlClient;
using Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DBhelp;

namespace DAL
{
    /// <summary>
    /// 传感器数据访问类
    /// 负责温湿度数据的增删改查、统计计算等功能
    /// </summary>
    public class DataRepository
    {
        // 添加传感器数据
        public static bool AddSensorData(SensorData sensorData)
        {
            DBhelper.PrepareSql(@"INSERT INTO TemperatureData (DeviceID, Temperature, Humidity, RecordTime) 
                                VALUES (@DeviceID, @Temperature, @Humidity, @RecordTime)");
            DBhelper.SetParameter("DeviceID", sensorData.DeviceID);
            DBhelper.SetParameter("Temperature", sensorData.Temperature);
            DBhelper.SetParameter("Humidity", sensorData.Humidity);
            DBhelper.SetParameter("RecordTime", sensorData.RecordTime);
            
            return DBhelper.ExecNonQuery() > 0;
        }
        
        // 获取指定设备的最新数据
        public static SensorData GetLatestDataByDeviceId(int deviceId)
        {
            DBhelper.PrepareSql(@"SELECT TOP 1 td.*, d.DeviceName 
                                FROM TemperatureData td 
                                INNER JOIN Devices d ON td.DeviceID = d.DeviceID 
                                WHERE td.DeviceID = @DeviceID 
                                ORDER BY td.RecordTime DESC");
            DBhelper.SetParameter("DeviceID", deviceId);
            var dataTable = DBhelper.ExecQuery();
            
            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                return new SensorData
                {
                    DataID = Convert.ToInt64(row["DataID"]),
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    Temperature = Convert.ToDecimal(row["Temperature"]),
                    Humidity = Convert.ToDecimal(row["Humidity"]),
                    RecordTime = Convert.ToDateTime(row["RecordTime"]),
                    DeviceName = row["DeviceName"].ToString()
                };
            }
            return null;
        }
        
        // 获取所有设备的最新数据
        public static List<SensorData> GetAllLatestData()
        {
            var sensorDataList = new List<SensorData>();
            DBhelper.PrepareSql(@"SELECT td1.*, d.DeviceName 
                                FROM TemperatureData td1
                                INNER JOIN Devices d ON td1.DeviceID = d.DeviceID
                                WHERE td1.RecordTime = (
                                    SELECT MAX(td2.RecordTime) 
                                    FROM TemperatureData td2 
                                    WHERE td2.DeviceID = td1.DeviceID
                                )
                                ORDER BY td1.DeviceID");
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                sensorDataList.Add(new SensorData
                {
                    DataID = Convert.ToInt64(row["DataID"]),
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    Temperature = Convert.ToDecimal(row["Temperature"]),
                    Humidity = Convert.ToDecimal(row["Humidity"]),
                    RecordTime = Convert.ToDateTime(row["RecordTime"]),
                    DeviceName = row["DeviceName"].ToString()
                });
            }
            return sensorDataList;
        }
        
        // 获取指定时间范围的数据
        public static List<SensorData> GetDataByTimeRange(int deviceId, DateTime startTime, DateTime endTime)
        {
            var sensorDataList = new List<SensorData>();
            DBhelper.PrepareSql(@"SELECT td.*, d.DeviceName 
                                FROM TemperatureData td 
                                INNER JOIN Devices d ON td.DeviceID = d.DeviceID 
                                WHERE td.DeviceID = @DeviceID 
                                AND td.RecordTime >= @StartTime 
                                AND td.RecordTime <= @EndTime 
                                ORDER BY td.RecordTime DESC");
            DBhelper.SetParameter("DeviceID", deviceId);
            DBhelper.SetParameter("StartTime", startTime);
            DBhelper.SetParameter("EndTime", endTime);
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                sensorDataList.Add(new SensorData
                {
                    DataID = Convert.ToInt64(row["DataID"]),
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    Temperature = Convert.ToDecimal(row["Temperature"]),
                    Humidity = Convert.ToDecimal(row["Humidity"]),
                    RecordTime = Convert.ToDateTime(row["RecordTime"]),
                    DeviceName = row["DeviceName"].ToString()
                });
            }
            return sensorDataList;
        }
        
        // 获取指定设备的历史数据
        public static List<SensorData> GetHistoryData(int deviceId)
        {
            var sensorDataList = new List<SensorData>();
            DBhelper.PrepareSql(@"SELECT td.*, d.DeviceName 
                                FROM TemperatureData td 
                                INNER JOIN Devices d ON td.DeviceID = d.DeviceID 
                                WHERE td.DeviceID = @DeviceID 
                                ORDER BY td.RecordTime DESC
                                ");
            DBhelper.SetParameter("DeviceID", deviceId);
            
            var dataTable = DBhelper.ExecQuery();
            
            foreach (DataRow row in dataTable.Rows)
            {
                sensorDataList.Add(new SensorData
                {
                    DataID = Convert.ToInt64(row["DataID"]),
                    DeviceID = Convert.ToInt32(row["DeviceID"]),
                    Temperature = Convert.ToDecimal(row["Temperature"]),
                    Humidity = Convert.ToDecimal(row["Humidity"]),
                    RecordTime = Convert.ToDateTime(row["RecordTime"]),
                    DeviceName = row["DeviceName"].ToString()
                });
            }
            return sensorDataList;
        }
        
        // 获取数据总数
        public static int GetDataCount(int deviceId)
        {
            DBhelper.PrepareSql("SELECT COUNT(*) FROM TemperatureData WHERE DeviceID = @DeviceID");
            DBhelper.SetParameter("DeviceID", deviceId);
            return Convert.ToInt32(DBhelper.ExecSclar());
        }
        
        // 获取温度统计信息（最小值、最大值、平均值）
        public static Dictionary<string, decimal> GetTemperatureStatistics(int deviceId, DateTime startTime, DateTime endTime)
        {
            var statistics = new Dictionary<string, decimal>();
            DBhelper.PrepareSql(@"SELECT 
                                MIN(Temperature) as MinTemp,
                                MAX(Temperature) as MaxTemp,
                                AVG(Temperature) as AvgTemp
                                FROM TemperatureData 
                                WHERE DeviceID = @DeviceID 
                                AND RecordTime >= @StartTime 
                                AND RecordTime <= @EndTime");
            DBhelper.SetParameter("DeviceID", deviceId);
            DBhelper.SetParameter("StartTime", startTime);
            DBhelper.SetParameter("EndTime", endTime);
            var dataTable = DBhelper.ExecQuery();
            
            // 处理查询结果，避免空值
            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                statistics["MinTemp"] = row["MinTemp"] == DBNull.Value ? 0 : Convert.ToDecimal(row["MinTemp"]);
                statistics["MaxTemp"] = row["MaxTemp"] == DBNull.Value ? 0 : Convert.ToDecimal(row["MaxTemp"]);
                statistics["AvgTemp"] = row["AvgTemp"] == DBNull.Value ? 0 : Convert.ToDecimal(row["AvgTemp"]);
            }
            return statistics;
        }
        
        // 获取湿度统计信息（最小值、最大值、平均值）
        public static Dictionary<string, decimal> GetHumidityStatistics(int deviceId, DateTime startTime, DateTime endTime)
        {
            var statistics = new Dictionary<string, decimal>();
            DBhelper.PrepareSql(@"SELECT 
                                MIN(Humidity) as MinHumidity,
                                MAX(Humidity) as MaxHumidity,
                                AVG(Humidity) as AvgHumidity
                                FROM TemperatureData 
                                WHERE DeviceID = @DeviceID 
                                AND RecordTime >= @StartTime 
                                AND RecordTime <= @EndTime");
            DBhelper.SetParameter("DeviceID", deviceId);
            DBhelper.SetParameter("StartTime", startTime);
            DBhelper.SetParameter("EndTime", endTime);
            var dataTable = DBhelper.ExecQuery();
            
            // 处理查询结果，避免空值
            if (dataTable.Rows.Count > 0)
            {
                var row = dataTable.Rows[0];
                statistics["MinHumidity"] = row["MinHumidity"] == DBNull.Value ? 0 : Convert.ToDecimal(row["MinHumidity"]);
                statistics["MaxHumidity"] = row["MaxHumidity"] == DBNull.Value ? 0 : Convert.ToDecimal(row["MaxHumidity"]);
                statistics["AvgHumidity"] = row["AvgHumidity"] == DBNull.Value ? 0 : Convert.ToDecimal(row["AvgHumidity"]);
            }
            return statistics;
        }
    }
}
