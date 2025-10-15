namespace Forms
{
    partial class HistoryDataForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnExport = new Button();
            btnQuery = new Button();
            dtpEndTime = new DateTimePicker();
            dtpStartTime = new DateTimePicker();
            cboDevice = new ComboBox();
            lblEndTime = new Label();
            lblStartTime = new Label();
            lblDevice = new Label();
            groupBox2 = new GroupBox();
            lblTotalRecords = new Label();
            dataGridView1 = new DataGridView();
            DataID = new DataGridViewTextBoxColumn();
            DeviceID = new DataGridViewTextBoxColumn();
            DeviceName = new DataGridViewTextBoxColumn();
            Temperature = new DataGridViewTextBoxColumn();
            Humidity = new DataGridViewTextBoxColumn();
            RecordTime = new DataGridViewTextBoxColumn();
            groupBox3 = new GroupBox();
            lblAvgHumidity = new Label();
            lblAvgTemperature = new Label();
            lblMaxHumidity = new Label();
            lblMaxTemperature = new Label();
            lblMinHumidity = new Label();
            lblMinTemperature = new Label();
            lblAvgHumidityValue = new Label();
            lblAvgTemperatureValue = new Label();
            lblMaxHumidityValue = new Label();
            lblMaxTemperatureValue = new Label();
            lblMinHumidityValue = new Label();
            lblMinTemperatureValue = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnExport);
            groupBox1.Controls.Add(btnQuery);
            groupBox1.Controls.Add(dtpEndTime);
            groupBox1.Controls.Add(dtpStartTime);
            groupBox1.Controls.Add(cboDevice);
            groupBox1.Controls.Add(lblEndTime);
            groupBox1.Controls.Add(lblStartTime);
            groupBox1.Controls.Add(lblDevice);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 5, 4, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 5, 4, 5);
            groupBox1.Size = new Size(1500, 133);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "查询条件";
            // 
            // btnExport
            // 
            btnExport.Location = new Point(934, 49);
            btnExport.Margin = new Padding(4, 5, 4, 5);
            btnExport.Name = "btnExport";
            btnExport.Size = new Size(112, 38);
            btnExport.TabIndex = 7;
            btnExport.Text = "导出数据";
            btnExport.UseVisualStyleBackColor = true;
            btnExport.Click += btnExport_Click;
            // 
            // btnQuery
            // 
            btnQuery.Location = new Point(771, 49);
            btnQuery.Margin = new Padding(4, 5, 4, 5);
            btnQuery.Name = "btnQuery";
            btnQuery.Size = new Size(112, 38);
            btnQuery.TabIndex = 6;
            btnQuery.Text = "查询";
            btnQuery.UseVisualStyleBackColor = true;
            btnQuery.Click += btnQuery_Click;
            // 
            // dtpEndTime
            // 
            dtpEndTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpEndTime.Format = DateTimePickerFormat.Custom;
            dtpEndTime.Location = new Point(525, 75);
            dtpEndTime.Margin = new Padding(4, 5, 4, 5);
            dtpEndTime.Name = "dtpEndTime";
            dtpEndTime.Size = new Size(193, 27);
            dtpEndTime.TabIndex = 5;
            // 
            // dtpStartTime
            // 
            dtpStartTime.CustomFormat = "yyyy-MM-dd HH:mm:ss";
            dtpStartTime.Format = DateTimePickerFormat.Custom;
            dtpStartTime.Location = new Point(525, 30);
            dtpStartTime.Margin = new Padding(4, 5, 4, 5);
            dtpStartTime.Name = "dtpStartTime";
            dtpStartTime.Size = new Size(193, 27);
            dtpStartTime.TabIndex = 4;
            // 
            // cboDevice
            // 
            cboDevice.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDevice.FormattingEnabled = true;
            cboDevice.Location = new Point(105, 53);
            cboDevice.Margin = new Padding(4, 5, 4, 5);
            cboDevice.Name = "cboDevice";
            cboDevice.Size = new Size(223, 28);
            cboDevice.TabIndex = 3;
            // 
            // lblEndTime
            // 
            lblEndTime.AutoSize = true;
            lblEndTime.Location = new Point(450, 83);
            lblEndTime.Margin = new Padding(4, 0, 4, 0);
            lblEndTime.Name = "lblEndTime";
            lblEndTime.Size = new Size(54, 20);
            lblEndTime.TabIndex = 2;
            lblEndTime.Text = "结束：";
            // 
            // lblStartTime
            // 
            lblStartTime.AutoSize = true;
            lblStartTime.Location = new Point(450, 38);
            lblStartTime.Margin = new Padding(4, 0, 4, 0);
            lblStartTime.Name = "lblStartTime";
            lblStartTime.Size = new Size(54, 20);
            lblStartTime.TabIndex = 1;
            lblStartTime.Text = "开始：";
            // 
            // lblDevice
            // 
            lblDevice.AutoSize = true;
            lblDevice.Location = new Point(30, 58);
            lblDevice.Margin = new Padding(4, 0, 4, 0);
            lblDevice.Name = "lblDevice";
            lblDevice.Size = new Size(54, 20);
            lblDevice.TabIndex = 0;
            lblDevice.Text = "设备：";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(lblTotalRecords);
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 133);
            groupBox2.Margin = new Padding(4, 5, 4, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 5, 4, 5);
            groupBox2.Size = new Size(1500, 583);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "历史数据";
            // 
            // lblTotalRecords
            // 
            lblTotalRecords.AutoSize = true;
            lblTotalRecords.Location = new Point(30, 533);
            lblTotalRecords.Margin = new Padding(4, 0, 4, 0);
            lblTotalRecords.Name = "lblTotalRecords";
            lblTotalRecords.Size = new Size(84, 20);
            lblTotalRecords.TabIndex = 6;
            lblTotalRecords.Text = "总记录数：";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { DataID, DeviceID, DeviceName, Temperature, Humidity, RecordTime });
            dataGridView1.Location = new Point(4, 25);
            dataGridView1.Margin = new Padding(4, 5, 4, 5);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 23;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1492, 490);
            dataGridView1.TabIndex = 0;
            // 
            // DataID
            // 
            DataID.HeaderText = "数据ID";
            DataID.MinimumWidth = 6;
            DataID.Name = "DataID";
            DataID.ReadOnly = true;
            // 
            // DeviceID
            // 
            DeviceID.HeaderText = "设备ID";
            DeviceID.MinimumWidth = 6;
            DeviceID.Name = "DeviceID";
            DeviceID.ReadOnly = true;
            // 
            // DeviceName
            // 
            DeviceName.HeaderText = "设备名称";
            DeviceName.MinimumWidth = 6;
            DeviceName.Name = "DeviceName";
            DeviceName.ReadOnly = true;
            // 
            // Temperature
            // 
            Temperature.HeaderText = "温度(℃)";
            Temperature.MinimumWidth = 6;
            Temperature.Name = "Temperature";
            Temperature.ReadOnly = true;
            // 
            // Humidity
            // 
            Humidity.HeaderText = "湿度(%)";
            Humidity.MinimumWidth = 6;
            Humidity.Name = "Humidity";
            Humidity.ReadOnly = true;
            // 
            // RecordTime
            // 
            RecordTime.HeaderText = "记录时间";
            RecordTime.MinimumWidth = 6;
            RecordTime.Name = "RecordTime";
            RecordTime.ReadOnly = true;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(lblAvgHumidity);
            groupBox3.Controls.Add(lblAvgTemperature);
            groupBox3.Controls.Add(lblMaxHumidity);
            groupBox3.Controls.Add(lblMaxTemperature);
            groupBox3.Controls.Add(lblMinHumidity);
            groupBox3.Controls.Add(lblMinTemperature);
            groupBox3.Controls.Add(lblAvgHumidityValue);
            groupBox3.Controls.Add(lblAvgTemperatureValue);
            groupBox3.Controls.Add(lblMaxHumidityValue);
            groupBox3.Controls.Add(lblMaxTemperatureValue);
            groupBox3.Controls.Add(lblMinHumidityValue);
            groupBox3.Controls.Add(lblMinTemperatureValue);
            groupBox3.Dock = DockStyle.Bottom;
            groupBox3.Location = new Point(0, 716);
            groupBox3.Margin = new Padding(4, 5, 4, 5);
            groupBox3.Name = "groupBox3";
            groupBox3.Padding = new Padding(4, 5, 4, 5);
            groupBox3.Size = new Size(1500, 117);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "统计信息";
            // 
            // lblAvgHumidity
            // 
            lblAvgHumidity.AutoSize = true;
            lblAvgHumidity.Location = new Point(750, 75);
            lblAvgHumidity.Margin = new Padding(4, 0, 4, 0);
            lblAvgHumidity.Name = "lblAvgHumidity";
            lblAvgHumidity.Size = new Size(73, 20);
            lblAvgHumidity.TabIndex = 11;
            lblAvgHumidity.Text = "平均湿度:";
            // 
            // lblAvgTemperature
            // 
            lblAvgTemperature.AutoSize = true;
            lblAvgTemperature.Location = new Point(750, 25);
            lblAvgTemperature.Margin = new Padding(4, 0, 4, 0);
            lblAvgTemperature.Name = "lblAvgTemperature";
            lblAvgTemperature.Size = new Size(73, 20);
            lblAvgTemperature.TabIndex = 10;
            lblAvgTemperature.Text = "平均温度:";
            // 
            // lblMaxHumidity
            // 
            lblMaxHumidity.AutoSize = true;
            lblMaxHumidity.Location = new Point(405, 25);
            lblMaxHumidity.Margin = new Padding(4, 0, 4, 0);
            lblMaxHumidity.Name = "lblMaxHumidity";
            lblMaxHumidity.Size = new Size(73, 20);
            lblMaxHumidity.TabIndex = 9;
            lblMaxHumidity.Text = "最大湿度:";
            // 
            // lblMaxTemperature
            // 
            lblMaxTemperature.AutoSize = true;
            lblMaxTemperature.Location = new Point(30, 25);
            lblMaxTemperature.Margin = new Padding(4, 0, 4, 0);
            lblMaxTemperature.Name = "lblMaxTemperature";
            lblMaxTemperature.Size = new Size(73, 20);
            lblMaxTemperature.TabIndex = 8;
            lblMaxTemperature.Text = "最大温度:";
            // 
            // lblMinHumidity
            // 
            lblMinHumidity.AutoSize = true;
            lblMinHumidity.Location = new Point(405, 75);
            lblMinHumidity.Margin = new Padding(4, 0, 4, 0);
            lblMinHumidity.Name = "lblMinHumidity";
            lblMinHumidity.Size = new Size(73, 20);
            lblMinHumidity.TabIndex = 7;
            lblMinHumidity.Text = "最小湿度:";
            // 
            // lblMinTemperature
            // 
            lblMinTemperature.AutoSize = true;
            lblMinTemperature.Location = new Point(30, 75);
            lblMinTemperature.Margin = new Padding(4, 0, 4, 0);
            lblMinTemperature.Name = "lblMinTemperature";
            lblMinTemperature.Size = new Size(73, 20);
            lblMinTemperature.TabIndex = 6;
            lblMinTemperature.Text = "最小温度:";
            // 
            // lblAvgHumidityValue
            // 
            lblAvgHumidityValue.AutoSize = true;
            lblAvgHumidityValue.ForeColor = Color.Blue;
            lblAvgHumidityValue.Location = new Point(840, 75);
            lblAvgHumidityValue.Margin = new Padding(4, 0, 4, 0);
            lblAvgHumidityValue.Name = "lblAvgHumidityValue";
            lblAvgHumidityValue.Size = new Size(31, 20);
            lblAvgHumidityValue.TabIndex = 5;
            lblAvgHumidityValue.Text = "0%";
            // 
            // lblAvgTemperatureValue
            // 
            lblAvgTemperatureValue.AutoSize = true;
            lblAvgTemperatureValue.ForeColor = Color.Blue;
            lblAvgTemperatureValue.Location = new Point(840, 25);
            lblAvgTemperatureValue.Margin = new Padding(4, 0, 4, 0);
            lblAvgTemperatureValue.Name = "lblAvgTemperatureValue";
            lblAvgTemperatureValue.Size = new Size(33, 20);
            lblAvgTemperatureValue.TabIndex = 4;
            lblAvgTemperatureValue.Text = "0℃";
            // 
            // lblMaxHumidityValue
            // 
            lblMaxHumidityValue.AutoSize = true;
            lblMaxHumidityValue.ForeColor = Color.Red;
            lblMaxHumidityValue.Location = new Point(495, 25);
            lblMaxHumidityValue.Margin = new Padding(4, 0, 4, 0);
            lblMaxHumidityValue.Name = "lblMaxHumidityValue";
            lblMaxHumidityValue.Size = new Size(31, 20);
            lblMaxHumidityValue.TabIndex = 3;
            lblMaxHumidityValue.Text = "0%";
            // 
            // lblMaxTemperatureValue
            // 
            lblMaxTemperatureValue.AutoSize = true;
            lblMaxTemperatureValue.ForeColor = Color.Red;
            lblMaxTemperatureValue.Location = new Point(120, 25);
            lblMaxTemperatureValue.Margin = new Padding(4, 0, 4, 0);
            lblMaxTemperatureValue.Name = "lblMaxTemperatureValue";
            lblMaxTemperatureValue.Size = new Size(33, 20);
            lblMaxTemperatureValue.TabIndex = 2;
            lblMaxTemperatureValue.Text = "0℃";
            // 
            // lblMinHumidityValue
            // 
            lblMinHumidityValue.AutoSize = true;
            lblMinHumidityValue.ForeColor = Color.Green;
            lblMinHumidityValue.Location = new Point(495, 75);
            lblMinHumidityValue.Margin = new Padding(4, 0, 4, 0);
            lblMinHumidityValue.Name = "lblMinHumidityValue";
            lblMinHumidityValue.Size = new Size(31, 20);
            lblMinHumidityValue.TabIndex = 1;
            lblMinHumidityValue.Text = "0%";
            // 
            // lblMinTemperatureValue
            // 
            lblMinTemperatureValue.AutoSize = true;
            lblMinTemperatureValue.ForeColor = Color.Green;
            lblMinTemperatureValue.Location = new Point(120, 75);
            lblMinTemperatureValue.Margin = new Padding(4, 0, 4, 0);
            lblMinTemperatureValue.Name = "lblMinTemperatureValue";
            lblMinTemperatureValue.Size = new Size(33, 20);
            lblMinTemperatureValue.TabIndex = 0;
            lblMinTemperatureValue.Text = "0℃";
            // 
            // HistoryDataForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1500, 833);
            Controls.Add(groupBox2);
            Controls.Add(groupBox3);
            Controls.Add(groupBox1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "HistoryDataForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "历史数据查询";
            Load += HistoryDataForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnQuery;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.ComboBox cboDevice;
        private System.Windows.Forms.Label lblEndTime;
        private System.Windows.Forms.Label lblStartTime;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.Label lblTotalRecords;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblAvgHumidity;
        private System.Windows.Forms.Label lblAvgTemperature;
        private System.Windows.Forms.Label lblMaxHumidity;
        private System.Windows.Forms.Label lblMaxTemperature;
        private System.Windows.Forms.Label lblMinHumidity;
        private System.Windows.Forms.Label lblMinTemperature;
        private System.Windows.Forms.Label lblAvgHumidityValue;
        private System.Windows.Forms.Label lblAvgTemperatureValue;
        private System.Windows.Forms.Label lblMaxHumidityValue;
        private System.Windows.Forms.Label lblMaxTemperatureValue;
        private System.Windows.Forms.Label lblMinHumidityValue;
        private System.Windows.Forms.Label lblMinTemperatureValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Temperature;
        private System.Windows.Forms.DataGridViewTextBoxColumn Humidity;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecordTime;
    }
}
