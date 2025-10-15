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
    public partial class DeviceManagerForm : Form
    {
        private int currentDeviceId = 0;
        
        public DeviceManagerForm()
        {
            InitializeComponent();
        }
        
        private void DeviceManagerForm_Load(object sender, EventArgs e)
        {
            LoadDevices();
            ClearForm();
        }
        
        private void LoadDevices()
        {
            try
            {
                var devices = DeviceRepository.GetAllDevices();
                dataGridView1.Rows.Clear();
                
                foreach (var device in devices)
                {
                    var row = new DataGridViewRow();
                    row.CreateCells(dataGridView1);
                    row.Cells[0].Value = device.DeviceID;
                    row.Cells[1].Value = device.DeviceName;
                    row.Cells[2].Value = device.IPAddress;
                    row.Cells[3].Value = device.Port;
                    row.Cells[4].Value = device.SlaveID;
                    row.Cells[5].Value = device.IsActive;
                    row.Cells[6].Value = device.CreatedTime.ToString("yyyy-MM-dd HH:mm:ss");
                    
                    dataGridView1.Rows.Add(row);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"加载设备列表失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void ClearForm()
        {
            currentDeviceId = 0;
            txtDeviceName.Clear();
            txtIPAddress.Text = "COM1";
            numPort.Value = 9600;
            numSlaveID.Value = 1;
            chkIsActive.Checked = true;
        }
        
        private void dataGridView1_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                var row = dataGridView1.SelectedRows[0];
                currentDeviceId = Convert.ToInt32(row.Cells[0].Value);
                txtDeviceName.Text = row.Cells[1].Value.ToString();
                txtIPAddress.Text = row.Cells[2].Value.ToString();
                numPort.Value = Convert.ToDecimal(row.Cells[3].Value);
                numSlaveID.Value = Convert.ToDecimal(row.Cells[4].Value);
                chkIsActive.Checked = Convert.ToBoolean(row.Cells[5].Value);
            }
        }
        
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                if (!ValidateInput())
                    return;
                
                var device = new Device
                {
                    DeviceName = txtDeviceName.Text.Trim(),
                    IPAddress = txtIPAddress.Text.Trim(),
                    Port = (int)numPort.Value,
                    SlaveID = (byte)numSlaveID.Value,
                    IsActive = chkIsActive.Checked,
                    CreatedTime = DateTime.Now
                };
                if (DeviceRepository.DeviceNameExists(device.DeviceName))
                {
                    MessageBox.Show("设备名称已存在，请使用其他名称", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                int deviceId = DeviceRepository.AddDevice(device);
                if (deviceId > 0)
                {
                    MessageBox.Show("设备添加成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDevices();
                    ClearForm();
                    this.DialogResult = DialogResult.OK;
                }
                else
                {
                    MessageBox.Show("设备添加失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"添加设备失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentDeviceId == 0)
                {
                    MessageBox.Show("请选择要修改的设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (!ValidateInput())
                    return;
                
                var device = new Device
                {
                    DeviceID = currentDeviceId,
                    DeviceName = txtDeviceName.Text.Trim(),
                    IPAddress = txtIPAddress.Text.Trim(),
                    Port = (int)numPort.Value,
                    SlaveID = (byte)numSlaveID.Value,
                    IsActive = chkIsActive.Checked
                };
                
                if (DeviceRepository.DeviceNameExists(device.DeviceName, device.DeviceID))
                {
                    MessageBox.Show("设备名称已存在，请使用其他名称", "错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                if (DeviceRepository.UpdateDevice(device))
                {
                    MessageBox.Show("设备修改成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDevices();
                    ClearForm();
                }
                else
                {
                    MessageBox.Show("设备修改失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"修改设备失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentDeviceId == 0)
                {
                    MessageBox.Show("请选择要删除的设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var result = MessageBox.Show("确定要删除选中的设备吗？", "确认删除", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (result == DialogResult.Yes)
                {
                    if (DeviceRepository.DeleteDevice(currentDeviceId))
                    {
                        MessageBox.Show("设备删除成功", "成功", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadDevices();
                        ClearForm();
                    }
                    else
                    {
                        MessageBox.Show("设备删除失败", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"删除设备失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnTest_Click(object sender, EventArgs e)
        {
            try
            {
                if (currentDeviceId == 0)
                {
                    MessageBox.Show("请选择要测试的设备", "提示", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                
                var device = DeviceRepository.GetDeviceById(currentDeviceId);
                if (device != null)
                {
                    var monitoring = new Monitoring();
                    bool isConnected = monitoring.TestDeviceConnection(device.DeviceID);
                    monitoring.Dispose();
                    
                    if (isConnected)
                    {
                        MessageBox.Show("设备连接测试成功", "测试结果", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("设备连接测试失败", "测试结果", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"测试设备连接失败: {ex.Message}", "错误", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadDevices();
        }
        
        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                MessageBox.Show("请输入设备名称", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtDeviceName.Focus();
                return false;
            }
            
            if (string.IsNullOrWhiteSpace(txtIPAddress.Text))
            {
                MessageBox.Show("请输入串口号", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtIPAddress.Focus();
                return false;
            }
            
            if (numPort.Value <= 0)
            {
                MessageBox.Show("请输入有效的波特率", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numPort.Focus();
                return false;
            }
            
            if (numSlaveID.Value <= 0 || numSlaveID.Value > 255)
            {
                MessageBox.Show("从站ID必须在1-255之间", "验证错误", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                numSlaveID.Focus();
                return false;
            }
            
            return true;
        }
    }
}
