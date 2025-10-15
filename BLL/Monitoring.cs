using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using Models;
using DAL;
using Services;

namespace BLL
{
    public class Monitoring
    {
        private ModbusService modbusService;
        private Timer monitoringTimer;
        private bool isMonitoring;

        // 监控事件
        public event EventHandler<SensorDataEventArgs> DataReceived;
        public event EventHandler<AlarmEventArgs> AlarmTriggered;

        public Monitoring()
        {
            modbusService = new ModbusService();
            isMonitoring = false;
        }

        // 开始监控
        public bool StartMonitoring(int intervalSeconds = 30)
        {
            if (isMonitoring)
            {
                return false;
            }

            try
            {
                monitoringTimer = new Timer(MonitorDevices, null, 0, intervalSeconds * 1000);
                isMonitoring = true;
                return true;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // 停止监控
        public void StopMonitoring()
        {
            if (monitoringTimer != null)
            {
                monitoringTimer.Dispose();
                monitoringTimer = null;
            }

            modbusService.DisconnectAllDevices();
            isMonitoring = false;
        }

        // 监控设备回调方法
        private void MonitorDevices(object state)
        {
            try
            {
                // 获取所有活跃设备
                var activeDevices = DeviceRepository.GetActiveDevices();

                foreach (var device in activeDevices)
                {
                    // 读取传感器数据
                    var sensorData = modbusService.ReadTemperatureData(device);

                    if (sensorData != null)
                    {
                        // 保存数据到数据库
                        DataRepository.AddSensorData(sensorData);

                        // 触发数据接收事件
                        DataReceived?.Invoke(this, new SensorDataEventArgs(sensorData));

                        // 检查报警条件
                        CheckAlarmConditions(sensorData);

                        // 更新设备状态为在线
                        UpdateDeviceStatus(device.DeviceID, DeviceStatus.Online);
                    }
                    else
                    {
                        // 更新设备状态为离线
                        UpdateDeviceStatus(device.DeviceID, DeviceStatus.Offline);
                    }
                }
            }
            catch (Exception ex)
            {
                // 记录异常
                System.Diagnostics.Debug.WriteLine($"监控异常: {ex.Message}");
            }
        }

        // 检查报警条件
        private void CheckAlarmConditions(SensorData sensorData)
        {
            try
            {
                var alarmSetting = AlarmSettingDAL.GetAlarmSettingByDeviceId(sensorData.DeviceID);

                if (alarmSetting != null)
                {
                    List<Alarm> alarms = new List<Alarm>();

                    // 检查温度报警
                    if (sensorData.Temperature < alarmSetting.MinTemperature)
                    {
                        var alarm = new Alarm
                        {
                            DeviceId = sensorData.DeviceID.ToString(),
                            AlarmType = "温度过低",
                            AlarmValue = sensorData.Temperature,
                            AlarmTime = DateTime.Now,
                            IsHandled = false
                        };
                        alarms.Add(alarm);
                    }
                    else if (sensorData.Temperature > alarmSetting.MaxTemperature)
                    {
                        var alarm = new Alarm
                        {
                            DeviceId = sensorData.DeviceID.ToString(),
                            AlarmType = "温度过高",
                            AlarmValue = sensorData.Temperature,
                            AlarmTime = DateTime.Now,
                            IsHandled = false
                        };
                        alarms.Add(alarm);
                    }

                    // 检查湿度报警
                    if (sensorData.Humidity < alarmSetting.MinHumidity)
                    {
                        var alarm = new Alarm
                        {
                            DeviceId = sensorData.DeviceID.ToString(),
                            AlarmType = "湿度过低",
                            AlarmValue = sensorData.Humidity,
                            AlarmTime = DateTime.Now,
                            IsHandled = false
                        };
                        alarms.Add(alarm);
                    }
                    else if (sensorData.Humidity > alarmSetting.MaxHumidity)
                    {
                        var alarm = new Alarm
                        {
                            DeviceId = sensorData.DeviceID.ToString(),
                            AlarmType = "湿度过高",
                            AlarmValue = sensorData.Humidity,
                            AlarmTime = DateTime.Now,
                            IsHandled = false
                        };
                        alarms.Add(alarm);
                    }

                    // 保存报警记录并触发事件
                    foreach (var alarm in alarms)
                    {
                        AlarmDAL.AddAlarm(alarm);
                        AlarmTriggered?.Invoke(this, new AlarmEventArgs(alarm));
                    }
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"检查报警条件异常: {ex.Message}");
            }
        }

        // 更新设备状态
        private void UpdateDeviceStatus(int deviceId, DeviceStatus status)
        {
            var device = new Device();
            if (status == DeviceStatus.Online)
            { 
                device.Status = DeviceStatus.Online;
            
            }
            if (status == DeviceStatus.Offline)
            {
                device.Status = DeviceStatus.Offline;
            }
            
        }

        // 测试设备连接
        public bool TestDeviceConnection(int deviceId)
        {
            var device = DeviceRepository.GetDeviceById(deviceId);
            if (device != null)
            {
                return modbusService.TestDeviceConnection(device);
            }
            return false;
        }

        // 释放资源
        public void Dispose()
        {
            StopMonitoring();
            modbusService?.Dispose();
        }
    }

    // 传感器数据事件参数
    public class SensorDataEventArgs : EventArgs
    {
        public SensorData SensorData { get; }

        public SensorDataEventArgs(SensorData sensorData)
        {
            SensorData = sensorData;
        }
    }

    // 报警事件参数
    public class AlarmEventArgs : EventArgs
    {
        public Alarm Alarm { get; }

        public AlarmEventArgs(Alarm alarm)
        {
            Alarm = alarm;
        }
    }
}
