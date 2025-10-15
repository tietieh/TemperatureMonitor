using Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO.Ports;
using ModbusRTULibrary;

namespace Services
{
    /// <summary>
    /// Modbus通信服务类
    /// 负责管理设备连接和数据读取
    /// </summary>
    public class ModbusService : IDisposable
    {
        // 设备连接字典，存储设备ID与ModbusRTU对象的映射
        private Dictionary<int, ModbusRTU> deviceConnections;

        public ModbusService()
        {
            deviceConnections = new Dictionary<int, ModbusRTU>();
        }

        // 连接设备
        public bool ConnectDevice(Device device)
        {
            try
            {
                string portName = device.IPAddress;
                var rtu = new ModbusRTU();
                bool connected = rtu.Connect(portName, 9600, Parity.None, 8, StopBits.One);
                if (connected)
                {
                    deviceConnections[device.DeviceID] = rtu;
                    return true;
                }
                return false;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // 断开所有设备连接
        public void DisconnectAllDevices()
        {
            foreach (var rtu in deviceConnections.Values)
            {
                rtu.DisConnect();
            }
            deviceConnections.Clear();
        }

        // 读取温湿度数据
        public SensorData ReadTemperatureData(Device device)
        {
            try
            {
                // 检查设备是否已连接，未连接则先连接
                if (!deviceConnections.ContainsKey(device.DeviceID))
                {
                    if (!ConnectDevice(device))
                    {
                        return null;
                    }
                }
                var rtu = deviceConnections[device.DeviceID];
                // 读取温度数据（寄存器0）
                byte[] tempBytes = rtu.ReadInputRegisters(device.SlaveID, 0, 1);
                // 读取湿度数据（寄存器1）
                byte[] humBytes = rtu.ReadInputRegisters(device.SlaveID, 1, 1);
                
                // 验证数据有效性并解析
                if (tempBytes != null && tempBytes.Length == 2 && humBytes != null && humBytes.Length == 2)
                {
                    // 将字节数据转换为整数值
                    int tempRaw = (tempBytes[0] << 8) | tempBytes[1];
                    int humRaw = (humBytes[0] << 8) | humBytes[1];
                    decimal temperature = tempRaw / 1.0m;
                    decimal humidity = humRaw / 1.0m;
                    
                    // 创建传感器数据对象
                    return new SensorData
                    {
                        DeviceID = device.DeviceID,
                        Temperature = temperature,
                        Humidity = humidity,
                        RecordTime = DateTime.Now,
                        DeviceName = device.DeviceName
                    };
                }
                return null;
            }
            catch (Exception)
            {
                return null;
            }
        }

        // 测试设备连接
        public bool TestDeviceConnection(Device device)
        {
            try
            {
                if (!deviceConnections.ContainsKey(device.DeviceID))
                {
                    if (!ConnectDevice(device))
                    {
                        return false;
                    }
                }
                var rtu = deviceConnections[device.DeviceID];
                byte[] testData = rtu.ReadInputRegisters(device.SlaveID, 0, 1);
                return testData != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        // 释放资源
        public void Dispose()
        {
            DisconnectAllDevices();
        }
    }
}
