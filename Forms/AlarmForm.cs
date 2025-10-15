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
    public partial class AlarmForm : Form
    {
        private int currentAlarmId = 0;
        private int currentSettingId = 0;
        
        public AlarmForm()
        {
            InitializeComponent();
        }
        
        private void AlarmForm_Load(object sender, EventArgs e)
        {
            LoadAlarms();
            LoadDevices();
            LoadAlarmSettings();
        }
        
        private void LoadAlarms()
        {
            try
            {
                var alarms = AlarmManager.GetAllAlarms();
                dataGridView1.Rows.Clear();
                
                foreach (var alarm in alarms)
                {
                    var row = new DataGridViewRow();
                    row.CreateCells(dataGridView1);
                    row.Cells[0].Value = alarm.Id;
                    row.Cells[1].Value = alarm.DeviceId;
                    row.Cells[2].Value = ""; // 设备名称需要单独获取
                    row.Cells[3].Value = alarm.AlarmType;
                    row.Cells[4].Value = alarm.AlarmValue.ToString("F1");
                    row.Cells[5].Value = alarm.AlarmTime.ToString("yyyy-MM-dd HH:mm:ss");
                    row.Cells[6].Value = alarm.IsHandled;
                    
                    // 根据处理状态设置行颜色
                    if (!alarm.IsHandled)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightPink;
                    }
                    
                    dataGridView1.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载报警记录失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void LoadDevices()
        {
            try
            {
                var devices = DeviceRepository.GetAllDevices();
                cboDevice.Items.Clear();
                
                foreach (var device in devices)
                {
                    cboDevice.Items.Add(new { Value = device.DeviceID, Text = device.DeviceName });
                }
                
                if (cboDevice.Items.Count > 0)
                {
                    cboDevice.DisplayMember = "Text";
                    cboDevice.ValueMember = "Value";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载设备列表失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void LoadAlarmSettings()
        {
            try
            {
                var settings = AlarmManager.GetAllAlarmSettings();
                dataGridView2.Rows.Clear();
                
                foreach (var setting in settings)
                {
                    var device = DeviceRepository.GetDeviceById(setting.DeviceID);
                    var deviceName = device != null ? device.DeviceName : "未知设备";
                    
                    var row = new DataGridViewRow();
                    row.CreateCells(dataGridView2);
                    row.Cells[0].Value = setting.SettingID;
                    row.Cells[1].Value = setting.DeviceID;
                    row.Cells[2].Value = deviceName;
                    row.Cells[3].Value = setting.MinTemperature.ToString("F1");
                    row.Cells[4].Value = setting.MaxTemperature.ToString("F1");
                    row.Cells[5].Value = setting.MinHumidity.ToString("F1");
                    row.Cells[6].Value = setting.MaxHumidity.ToString("F1");
                    
                    dataGridView2.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载报警设置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                currentAlarmId = (int)Convert.ToInt64(row.Cells[0].Value);
            }
        }
        
        private void dataGridView2_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView2.SelectedRows.Count > 0)
            {
                var row = dataGridView2.SelectedRows[0];
                currentSettingId = Convert.ToInt32(row.Cells[0].Value);
                
                // 加载选中设置到表单
                var deviceId = Convert.ToInt32(row.Cells[1].Value);
                var setting = AlarmManager.GetAlarmSettingByDeviceId(deviceId);
                
                if (setting != null)
                {
                    // 设置设备选择
                    for (int i = 0; i < cboDevice.Items.Count; i++)
                    {
                        var item = cboDevice.Items[i];
                        if (item.GetType().GetProperty("Value").GetValue(item).ToString() == deviceId.ToString())
                        {
                            cboDevice.SelectedIndex = i;
                            break;
                        }
                    }
                    
                    numMinTemperature.Value = setting.MinTemperature;
                    numMaxTemperature.Value = setting.MaxTemperature;
                    numMinHumidity.Value = setting.MinHumidity;
                    numMaxHumidity.Value = setting.MaxHumidity;
                }
            }
        }
        
        private void btnRefreshAlarms_Click(object sender, EventArgs e)
        {
            LoadAlarms();
        }
        
        private void btnHandleAlarm_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentAlarmId == 0)
                {
                    MessageBox.Show("请选择要处理的报警记录", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var result = MessageBox.Show("确定要处理选中的报警记录吗？", "确认处理", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    if (AlarmManager.HandleAlarm(currentAlarmId, Environment.UserName))
                    {
                        MessageBox.Show("报警处理成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAlarms();
                    }
                    else
                    {
                        MessageBox.Show("报警处理失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"处理报警失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnAddSetting_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateAlarmSettingInput())
                    return;
                
                var selectedItem = cboDevice.SelectedItem;
                if (selectedItem == null)
                {
                    MessageBox.Show("请选择设备", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var deviceId = Convert.ToInt32(selectedItem.GetType().GetProperty("Value").GetValue(selectedItem));
                
                var setting = new AlarmSetting
                {
                    DeviceID = deviceId,
                    MinTemperature = numMinTemperature.Value,
                    MaxTemperature = numMaxTemperature.Value,
                    MinHumidity = numMinHumidity.Value,
                    MaxHumidity = numMaxHumidity.Value
                };
                
                if (AlarmManager.SaveAlarmSetting(setting))
                {
                    MessageBox.Show("报警设置添加成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAlarmSettings();
                    ClearAlarmSettingForm();
                }
                else
                {
                    MessageBox.Show("报警设置添加失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加报警设置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnEditSetting_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentSettingId == 0)
                {
                    MessageBox.Show("请选择要修改的报警设置", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (!ValidateAlarmSettingInput())
                    return;
                
                var selectedItem = cboDevice.SelectedItem;
                if (selectedItem == null)
                {
                    MessageBox.Show("请选择设备", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var deviceId = Convert.ToInt32(selectedItem.GetType().GetProperty("Value").GetValue(selectedItem));
                
                var setting = new AlarmSetting
                {
                    SettingID = currentSettingId,
                    DeviceID = deviceId,
                    MinTemperature = numMinTemperature.Value,
                    MaxTemperature = numMaxTemperature.Value,
                    MinHumidity = numMinHumidity.Value,
                    MaxHumidity = numMaxHumidity.Value
                };
                
                if (AlarmManager.SaveAlarmSetting(setting))
                {
                    MessageBox.Show("报警设置修改成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadAlarmSettings();
                    ClearAlarmSettingForm();
                }
                else
                {
                    MessageBox.Show("报警设置修改失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"修改报警设置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnDeleteSetting_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentSettingId == 0)
                {
                    MessageBox.Show("请选择要删除的报警设置", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var result = MessageBox.Show("确定要删除选中的报警设置吗？", "确认删除", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    if (AlarmManager.DeleteAlarmSetting(currentSettingId))
                    {
                        MessageBox.Show("报警设置删除成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadAlarmSettings();
                        ClearAlarmSettingForm();
                    }
                    else
                    {
                        MessageBox.Show("报警设置删除失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除报警设置失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnSaveSetting_Click(object sender, EventArgs e)
        {
            if (currentSettingId == 0)
            {
                btnAddSetting_Click(sender, e);
            }
            else
            {
                btnEditSetting_Click(sender, e);
            }
        }
        //初始化
        private void ClearAlarmSettingForm()
        {
            currentSettingId = 0;
            cboDevice.SelectedIndex = -1;
            numMinTemperature.Value = 10;
            numMaxTemperature.Value = 35;
            numMinHumidity.Value = 20;
            numMaxHumidity.Value = 80;
        }
        //报警设置验证
        private bool ValidateAlarmSettingInput()
        {
            if (cboDevice.SelectedItem == null)
            {
                MessageBox.Show("请选择设备", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cboDevice.Focus();
                return false;
            }
            
            if (numMinTemperature.Value >= numMaxTemperature.Value)
            {
                MessageBox.Show("最小温度必须小于最大温度", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMinTemperature.Focus();
                return false;
            }
            
            if (numMinHumidity.Value >= numMaxHumidity.Value)
            {
                MessageBox.Show("最小湿度必须小于最大湿度", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMinHumidity.Focus();
                return false;
            }
            
            if (numMinTemperature.Value < -50 || numMaxTemperature.Value > 100)
            {
                MessageBox.Show("温度范围应在-50℃到100℃之间", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMinTemperature.Focus();
                return false;
            }
            
            if (numMinHumidity.Value < 0 || numMaxHumidity.Value > 100)
            {
                MessageBox.Show("湿度范围应在0%到100%之间", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numMinHumidity.Focus();
                return false;
            }
            
            return true;
        }
    }
}
