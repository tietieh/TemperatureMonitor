using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Models;
using DAL;
using BLL;

namespace Forms
{
    public partial class MainForm : Form
    {
        private Monitoring monitoring;
        private bool isMonitoring = false;
        
        public MainForm()
        {
            InitializeComponent();
            InitializeMonitoring();
        }
        
        private void InitializeMonitoring()
        {
            monitoring = new Monitoring();
            monitoring.DataReceived += OnDataReceived;
            monitoring.AlarmTriggered += OnAlarmTriggered;
        }
        
        private void MainForm_Load(object sender, EventArgs e)
        {
            LoadLatestData();
            timer1.Start();
            UpdateStatus("系统已启动");
        }
        
        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (isMonitoring)
            {
                monitoring.StopMonitoring();
            }
            monitoring?.Dispose();
        }
        
        private void LoadLatestData()
        {
            try
            {
                var latestData = DataRepository.GetAllLatestData();
                dataGridView1.Rows.Clear();
                
                foreach (var data in latestData)
                {
                    var row = new DataGridViewRow();
                    row.CreateCells(dataGridView1);
                    row.Cells[0].Value = data.DeviceID;
                    row.Cells[1].Value = data.DeviceName;
                    row.Cells[2].Value = data.Temperature.ToString("F1");
                    row.Cells[3].Value = data.Humidity.ToString("F1");
                    row.Cells[4].Value = data.RecordTime.ToString("yyyy-MM-dd HH:mm:ss");
                    row.Cells[5].Value = AlarmManager.IsDeviceOnline(data.DeviceID) ? "在线" : "离线";

                    // 根据温度设置行颜色
                    if (data.Temperature >= 40)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightPink;
                    }
                    else if (data.Temperature > 30 && data.Temperature < 40)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightYellow;
                    }
                    else if (data.Temperature <= 30)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightBlue;
                    }

                    dataGridView1.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载数据失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void OnDataReceived(object sender, SensorDataEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnDataReceived(sender, e)));
                return;
            }
            
            UpdateStatus($"收到数据: {e.SensorData.DeviceName} - 温度:{e.SensorData.Temperature}℃, 湿度:{e.SensorData.Humidity}%");
            LoadLatestData();
        }
        
        private void OnAlarmTriggered(object sender, AlarmEventArgs e)
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() => OnAlarmTriggered(sender, e)));
                return;
            }
            
            MessageBox.Show($"报警: {e.Alarm.AlarmType}\n设备: {e.Alarm.DeviceId}\n数值: {e.Alarm.AlarmValue}\n时间: {e.Alarm.AlarmTime}", 
                "报警", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        
        private void UpdateStatus(string message)
        {
            statusLabel.Text = message;
        }
        
        private void UpdateMonitoringStatus()
        {
            monitoringStatusLabel.Text = isMonitoring ? "监控状态：运行中" : "监控状态：停止";
        }
        
        private void timer1_Tick(object sender, EventArgs e)
        {
            if (!isMonitoring)
            {
                LoadLatestData();
            }
        }
        
        private void 添加设备ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var deviceForm = new DeviceManagerForm();
            if (deviceForm.ShowDialog() == DialogResult.OK)
            {
                LoadLatestData();
                UpdateStatus("设备添加成功");
            }
        }
        
        private void 设备列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var deviceForm = new DeviceManagerForm();
            deviceForm.ShowDialog();
        }
        
        private void 开始监控ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                if (monitoring.StartMonitoring(30))
                {
                    isMonitoring = true;
                    UpdateMonitoringStatus();
                    UpdateStatus("监控已开始");
                }
                else
                {
                    MessageBox.Show("启动监控失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"启动监控失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void 停止监控ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            try
            {
                monitoring.StopMonitoring();
                isMonitoring = false;
                UpdateMonitoringStatus();
                UpdateStatus("监控已停止");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"停止监控失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void 报警设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var alarmForm = new AlarmForm();
            alarmForm.ShowDialog();
        }
        
        private void 报警记录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var alarmForm = new AlarmForm();
            alarmForm.ShowDialog();
        }
        
        private void 历史数据ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var historyForm = new HistoryDataForm();
            historyForm.ShowDialog();
        }
        
        private void 退出ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
