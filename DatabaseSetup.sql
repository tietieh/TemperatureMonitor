create database TemperatureMonitor
on--数据文件
(
	name = 'TemperatureMonitor',
	filename = 'D:\Desktop\SQL\TemperatureMonitor\TemperatureMonitor.mdf',
	size = 5MB,
	filegrowth = 2MB
)
log on--日志文件
(
	name = 'TemperatureMonitor_log',
	filename = 'D:\Desktop\SQL\TemperatureMonitor\TemperatureMonitor_log.ldf',
	size = 5MB,
	filegrowth = 2MB
)
use TemperatureMonitor

-- 设备表
CREATE TABLE Devices (
    DeviceID INT PRIMARY KEY IDENTITY(1,1),
    DeviceName NVARCHAR(100) NOT NULL,
    IPAddress NVARCHAR(15) NOT NULL,
    Port INT NOT NULL DEFAULT 502,
    SlaveID INT NOT NULL DEFAULT 1,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedTime DATETIME2 DEFAULT GETDATE()
);

-- 温湿度数据表
CREATE TABLE TemperatureData (
    DataID BIGINT PRIMARY KEY IDENTITY(1,1),
    DeviceID INT NOT NULL,
    Temperature DECIMAL(5,2) NOT NULL,
    Humidity DECIMAL(5,2) NOT NULL,
    RecordTime DATETIME2 NOT NULL DEFAULT GETDATE(),
    FOREIGN KEY (DeviceID) REFERENCES Devices(DeviceID)
);

-- 报警设置表
CREATE TABLE AlarmSettings (
    SettingID INT PRIMARY KEY IDENTITY(1,1),
    DeviceID INT NOT NULL,
    MinTemperature DECIMAL(5,2) NOT NULL,
    MaxTemperature DECIMAL(5,2) NOT NULL,
    MinHumidity DECIMAL(5,2) NOT NULL,
    MaxHumidity DECIMAL(5,2) NOT NULL,
    FOREIGN KEY (DeviceID) REFERENCES Devices(DeviceID)
);

-- 报警记录表
CREATE TABLE AlarmLogs (
    LogID BIGINT PRIMARY KEY IDENTITY(1,1),
    DeviceID INT NOT NULL,
    AlarmType NVARCHAR(50) NOT NULL,
    AlarmValue DECIMAL(5,2) NOT NULL,
    AlarmTime DATETIME2 NOT NULL DEFAULT GETDATE(),
    IsHandled BIT NOT NULL DEFAULT 0,
    FOREIGN KEY (DeviceID) REFERENCES Devices(DeviceID)
);
-- 插入一些测试数据
IF NOT EXISTS (SELECT * FROM Devices WHERE DeviceName = '测试设备1')
BEGIN
    INSERT INTO Devices (DeviceName, IPAddress, Port, SlaveID, IsActive)
    VALUES 
        ('测试设备1', 'COM1', 9600, 1, 1),
        ('测试设备2', 'COM2', 9600, 2, 1);
    PRINT '测试设备数据插入成功';
END

-- 插入一些测试温湿度数据
IF NOT EXISTS (SELECT * FROM TemperatureData WHERE DeviceID = 1)
BEGIN
    INSERT INTO TemperatureData (DeviceID, Temperature, Humidity, DeviceName)
    VALUES 
        (1, 25.5, 60.2, '测试设备1'),
        (2, 25.3, 59.7, '测试设备2');
    PRINT '测试温湿度数据插入成功';
END

-- 插入一些测试报警设置
IF NOT EXISTS (SELECT * FROM AlarmSettings WHERE DeviceID = 1)
BEGIN
    INSERT INTO AlarmSettings (DeviceID, MinTemperature, MaxTemperature, MinHumidity, MaxHumidity)
    VALUES 
        (1, 10.0, 35.0, 30.0, 80.0),
        (2, 15.0, 30.0, 40.0, 70.0);
    PRINT '测试报警设置插入成功';
END

PRINT '数据库初始化完成！';
PRINT '请确保SQL Server服务已启动，并且连接字符串中的用户名密码正确。';


