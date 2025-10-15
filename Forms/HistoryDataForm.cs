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
using System.IO;

namespace Forms
{
    public partial class HistoryDataForm : Form
    {
        private int currentDeviceId = 0;
        private int totalRecords = 0;
        
        public HistoryDataForm()
        {
            InitializeComponent();
        }
        
        private void HistoryDataForm_Load(object sender, EventArgs e)
        {
            LoadDevices();
            InitializeDateTime();
            LoadHistoryData();
        }
        
        private void LoadDevices()
        {
            try
            {
                var devices = DeviceRepository.GetAllDevices();
                cboDevice.Items.Clear();
                cboDevice.Items.Add(new { Value = 0, Text = "所有设备" });
                
                foreach (var device in devices)
                {
                    cboDevice.Items.Add(new { Value = device.DeviceID, Text = device.DeviceName });
                }
                
                if (cboDevice.Items.Count > 0)
                {
                    cboDevice.DisplayMember = "Text";
                    cboDevice.ValueMember = "Value";
                    cboDevice.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载设备列表失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void InitializeDateTime()
        {
            // 设置默认时间范围（最近7天）
            dtpEndTime.Value = DateTime.Now;
            dtpStartTime.Value = DateTime.Now.AddDays(-7);
        }
        
        private void LoadHistoryData()
        {
            try
            {
                // 获取总记录数
                totalRecords = DataRepository.GetDataCount(currentDeviceId);
                
                // 获取当前页数据
                var data = DataRepository.GetHistoryData(currentDeviceId);
                
                // 显示数据
                DisplayData(data);

                // 更新记录信息
                lblTotalRecords.Text = $"总记录数：{totalRecords}";

                // 更新统计信息
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载历史数据失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void DisplayData(List<SensorData> data)
        {
            dataGridView1.Rows.Clear();
            
            foreach (var item in data)
            {
                var row = new DataGridViewRow();
                row.CreateCells(dataGridView1);
                row.Cells[0].Value = item.DataID;
                row.Cells[1].Value = item.DeviceID;
                row.Cells[2].Value = item.DeviceName;
                row.Cells[3].Value = item.Temperature.ToString("F1");
                row.Cells[4].Value = item.Humidity.ToString("F1");
                row.Cells[5].Value = item.RecordTime.ToString("yyyy-MM-dd HH:mm:ss");
                
                // 根据温度设置行颜色
                if (item.Temperature >= 40)
                {
                    row.DefaultCellStyle.BackColor = Color.LightPink;
                }
                else if (item.Temperature > 30 && item.Temperature < 40)
                {
                    row.DefaultCellStyle.BackColor = Color.LightYellow;
                }
                else if (item.Temperature <= 30)
                {
                    row.DefaultCellStyle.BackColor = Color.LightBlue;
                }

                dataGridView1.Rows.Add(row);
            }
        }
        
        
        private void UpdateStatistics()
        {
            try
            {
                if (currentDeviceId == 0) return;
                
                // 获取温度统计
                var tempStatistics = DataRepository.GetTemperatureStatistics(
                    currentDeviceId, 
                    dtpStartTime.Value, 
                    dtpEndTime.Value);
                
                if (tempStatistics.ContainsKey("MinTemp"))
                {
                    lblMinTemperatureValue.Text = $"{tempStatistics["MinTemp"]:F1}℃";
                    lblMaxTemperatureValue.Text = $"{tempStatistics["MaxTemp"]:F1}℃";
                    lblAvgTemperatureValue.Text = $"{tempStatistics["AvgTemp"]:F1}℃";
                }
                else
                {
                    lblMinTemperatureValue.Text = "0℃";
                    lblMaxTemperatureValue.Text = "0℃";
                    lblAvgTemperatureValue.Text = "0℃";
                }
                
                // 获取湿度统计
                var humidityStatistics = DataRepository.GetHumidityStatistics(
                    currentDeviceId, 
                    dtpStartTime.Value, 
                    dtpEndTime.Value);
                
                if (humidityStatistics.ContainsKey("MinHumidity"))
                {
                    lblMinHumidityValue.Text = $"{humidityStatistics["MinHumidity"]:F1}%";
                    lblMaxHumidityValue.Text = $"{humidityStatistics["MaxHumidity"]:F1}%";
                    lblAvgHumidityValue.Text = $"{humidityStatistics["AvgHumidity"]:F1}%";
                }
                else
                {
                    lblMinHumidityValue.Text = "0%";
                    lblMaxHumidityValue.Text = "0%";
                    lblAvgHumidityValue.Text = "0%";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"更新统计信息失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnQuery_Click(object sender, EventArgs e)
        {
            try
            {
                var selectedItem = cboDevice.SelectedItem;
                if (selectedItem == null)
                {
                    MessageBox.Show("请选择设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                currentDeviceId = Convert.ToInt32(selectedItem.GetType().GetProperty("Value").GetValue(selectedItem));
                
                if (currentDeviceId == 0)
                {
                    MessageBox.Show("请选择具体的设备进行查询", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                LoadHistoryData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"查询失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentDeviceId == 0)
                {
                    MessageBox.Show("请先选择设备并查询数据", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var saveFileDialog = new SaveFileDialog
                {
                    Filter = "CSV文件|*.csv|Excel文件|*.xlsx",
                    Title = "导出历史数据"
                };
                
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCsv(saveFileDialog.FileName);
                    MessageBox.Show("数据导出成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"导出失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void ExportToCsv(string fileName)
        {
            var csv = new StringBuilder();
            
            // 添加标题行
            csv.AppendLine("数据ID,设备ID,设备名称,温度(℃),湿度(%),记录时间");
            
            // 获取所有数据
            var allData = DataRepository.GetDataByTimeRange(
                currentDeviceId, 
                dtpStartTime.Value, 
                dtpEndTime.Value);
            
            foreach (var data in allData)
            {
                csv.AppendLine($"{data.DataID},{data.DeviceID},{data.DeviceName}," +
                              $"{data.Temperature:F1},{data.Humidity:F1}," +
                              $"{data.RecordTime:yyyy-MM-dd HH:mm:ss}");
            }
            
            File.WriteAllText(fileName, csv.ToString(), Encoding.UTF8);
        }
    }
}
