namespace Forms
{
    partial class AlarmForm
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
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            groupBox1 = new GroupBox();
            btnHandleAlarm = new Button();
            btnRefreshAlarms = new Button();
            dataGridView1 = new DataGridView();
            AlarmID = new DataGridViewTextBoxColumn();
            DeviceID = new DataGridViewTextBoxColumn();
            DeviceName = new DataGridViewTextBoxColumn();
            AlarmType = new DataGridViewTextBoxColumn();
            AlarmValue = new DataGridViewTextBoxColumn();
            AlarmTime = new DataGridViewTextBoxColumn();
            IsHandled = new DataGridViewCheckBoxColumn();
            tabPage2 = new TabPage();
            groupBox2 = new GroupBox();
            btnSaveSetting = new Button();
            btnDeleteSetting = new Button();
            btnEditSetting = new Button();
            btnAddSetting = new Button();
            numMaxHumidity = new NumericUpDown();
            numMinHumidity = new NumericUpDown();
            numMaxTemperature = new NumericUpDown();
            numMinTemperature = new NumericUpDown();
            cboDevice = new ComboBox();
            lblMaxHumidity = new Label();
            lblMinHumidity = new Label();
            lblMaxTemperature = new Label();
            lblMinTemperature = new Label();
            lblDevice = new Label();
            dataGridView2 = new DataGridView();
            SettingID = new DataGridViewTextBoxColumn();
            DeviceID2 = new DataGridViewTextBoxColumn();
            DeviceName2 = new DataGridViewTextBoxColumn();
            MinTemperature = new DataGridViewTextBoxColumn();
            MaxTemperature = new DataGridViewTextBoxColumn();
            MinHumidity = new DataGridViewTextBoxColumn();
            MaxHumidity = new DataGridViewTextBoxColumn();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage2.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxHumidity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinHumidity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMaxTemperature).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numMinTemperature).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(4, 5, 4, 5);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1350, 833);
            tabControl1.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Location = new Point(4, 29);
            tabPage1.Margin = new Padding(4, 5, 4, 5);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(4, 5, 4, 5);
            tabPage1.Size = new Size(1342, 800);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "报警记录";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnHandleAlarm);
            groupBox1.Controls.Add(btnRefreshAlarms);
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Dock = DockStyle.Fill;
            groupBox1.Location = new Point(4, 5);
            groupBox1.Margin = new Padding(4, 5, 4, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 5, 4, 5);
            groupBox1.Size = new Size(1334, 790);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "报警记录列表";
            // 
            // btnHandleAlarm
            // 
            btnHandleAlarm.Location = new Point(143, 30);
            btnHandleAlarm.Margin = new Padding(4, 5, 4, 5);
            btnHandleAlarm.Name = "btnHandleAlarm";
            btnHandleAlarm.Size = new Size(112, 38);
            btnHandleAlarm.TabIndex = 2;
            btnHandleAlarm.Text = "处理报警";
            btnHandleAlarm.UseVisualStyleBackColor = true;
            btnHandleAlarm.Click += btnHandleAlarm_Click;
            // 
            // btnRefreshAlarms
            // 
            btnRefreshAlarms.Location = new Point(8, 30);
            btnRefreshAlarms.Margin = new Padding(4, 5, 4, 5);
            btnRefreshAlarms.Name = "btnRefreshAlarms";
            btnRefreshAlarms.Size = new Size(112, 38);
            btnRefreshAlarms.TabIndex = 1;
            btnRefreshAlarms.Text = "刷新";
            btnRefreshAlarms.UseVisualStyleBackColor = true;
            btnRefreshAlarms.Click += btnRefreshAlarms_Click;
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { AlarmID, DeviceID, DeviceName, AlarmType, AlarmValue, AlarmTime, IsHandled });
            dataGridView1.Location = new Point(0, 78);
            dataGridView1.Margin = new Padding(4, 5, 4, 5);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 23;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1342, 717);
            dataGridView1.TabIndex = 0;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
            // 
            // AlarmID
            // 
            AlarmID.HeaderText = "报警ID";
            AlarmID.MinimumWidth = 6;
            AlarmID.Name = "AlarmID";
            AlarmID.ReadOnly = true;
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
            // AlarmType
            // 
            AlarmType.HeaderText = "报警类型";
            AlarmType.MinimumWidth = 6;
            AlarmType.Name = "AlarmType";
            AlarmType.ReadOnly = true;
            // 
            // AlarmValue
            // 
            AlarmValue.HeaderText = "报警值";
            AlarmValue.MinimumWidth = 6;
            AlarmValue.Name = "AlarmValue";
            AlarmValue.ReadOnly = true;
            // 
            // AlarmTime
            // 
            AlarmTime.HeaderText = "报警时间";
            AlarmTime.MinimumWidth = 6;
            AlarmTime.Name = "AlarmTime";
            AlarmTime.ReadOnly = true;
            // 
            // IsHandled
            // 
            IsHandled.HeaderText = "已处理";
            IsHandled.MinimumWidth = 6;
            IsHandled.Name = "IsHandled";
            IsHandled.ReadOnly = true;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox2);
            tabPage2.Location = new Point(4, 29);
            tabPage2.Margin = new Padding(4, 5, 4, 5);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(4, 5, 4, 5);
            tabPage2.Size = new Size(1342, 800);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "报警设置";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnSaveSetting);
            groupBox2.Controls.Add(btnDeleteSetting);
            groupBox2.Controls.Add(btnEditSetting);
            groupBox2.Controls.Add(btnAddSetting);
            groupBox2.Controls.Add(numMaxHumidity);
            groupBox2.Controls.Add(numMinHumidity);
            groupBox2.Controls.Add(numMaxTemperature);
            groupBox2.Controls.Add(numMinTemperature);
            groupBox2.Controls.Add(cboDevice);
            groupBox2.Controls.Add(lblMaxHumidity);
            groupBox2.Controls.Add(lblMinHumidity);
            groupBox2.Controls.Add(lblMaxTemperature);
            groupBox2.Controls.Add(lblMinTemperature);
            groupBox2.Controls.Add(lblDevice);
            groupBox2.Controls.Add(dataGridView2);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(4, 5);
            groupBox2.Margin = new Padding(4, 5, 4, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 5, 4, 5);
            groupBox2.Size = new Size(1334, 790);
            groupBox2.TabIndex = 0;
            groupBox2.TabStop = false;
            groupBox2.Text = "报警设置管理";
            // 
            // btnSaveSetting
            // 
            btnSaveSetting.Location = new Point(393, 107);
            btnSaveSetting.Margin = new Padding(4, 5, 4, 5);
            btnSaveSetting.Name = "btnSaveSetting";
            btnSaveSetting.Size = new Size(112, 38);
            btnSaveSetting.TabIndex = 14;
            btnSaveSetting.Text = "保存";
            btnSaveSetting.UseVisualStyleBackColor = true;
            btnSaveSetting.Click += btnSaveSetting_Click;
            // 
            // btnDeleteSetting
            // 
            btnDeleteSetting.Location = new Point(273, 107);
            btnDeleteSetting.Margin = new Padding(4, 5, 4, 5);
            btnDeleteSetting.Name = "btnDeleteSetting";
            btnDeleteSetting.Size = new Size(112, 38);
            btnDeleteSetting.TabIndex = 13;
            btnDeleteSetting.Text = "删除";
            btnDeleteSetting.UseVisualStyleBackColor = true;
            btnDeleteSetting.Click += btnDeleteSetting_Click;
            // 
            // btnEditSetting
            // 
            btnEditSetting.Location = new Point(153, 107);
            btnEditSetting.Margin = new Padding(4, 5, 4, 5);
            btnEditSetting.Name = "btnEditSetting";
            btnEditSetting.Size = new Size(112, 38);
            btnEditSetting.TabIndex = 12;
            btnEditSetting.Text = "修改";
            btnEditSetting.UseVisualStyleBackColor = true;
            btnEditSetting.Click += btnEditSetting_Click;
            // 
            // btnAddSetting
            // 
            btnAddSetting.Location = new Point(33, 107);
            btnAddSetting.Margin = new Padding(4, 5, 4, 5);
            btnAddSetting.Name = "btnAddSetting";
            btnAddSetting.Size = new Size(112, 38);
            btnAddSetting.TabIndex = 11;
            btnAddSetting.Text = "添加";
            btnAddSetting.UseVisualStyleBackColor = true;
            btnAddSetting.Click += btnAddSetting_Click;
            // 
            // numMaxHumidity
            // 
            numMaxHumidity.DecimalPlaces = 1;
            numMaxHumidity.Location = new Point(724, 55);
            numMaxHumidity.Margin = new Padding(4, 5, 4, 5);
            numMaxHumidity.Name = "numMaxHumidity";
            numMaxHumidity.Size = new Size(90, 27);
            numMaxHumidity.TabIndex = 10;
            numMaxHumidity.Value = new decimal(new int[] { 80, 0, 0, 0 });
            // 
            // numMinHumidity
            // 
            numMinHumidity.DecimalPlaces = 1;
            numMinHumidity.Location = new Point(604, 55);
            numMinHumidity.Margin = new Padding(4, 5, 4, 5);
            numMinHumidity.Name = "numMinHumidity";
            numMinHumidity.Size = new Size(90, 27);
            numMinHumidity.TabIndex = 9;
            numMinHumidity.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // numMaxTemperature
            // 
            numMaxTemperature.DecimalPlaces = 1;
            numMaxTemperature.Location = new Point(484, 55);
            numMaxTemperature.Margin = new Padding(4, 5, 4, 5);
            numMaxTemperature.Minimum = new decimal(new int[] { -50, 0, 0, int.MinValue });
            numMaxTemperature.Name = "numMaxTemperature";
            numMaxTemperature.Size = new Size(90, 27);
            numMaxTemperature.TabIndex = 8;
            numMaxTemperature.Value = new decimal(new int[] { 35, 0, 0, 0 });
            // 
            // numMinTemperature
            // 
            numMinTemperature.DecimalPlaces = 1;
            numMinTemperature.Location = new Point(364, 55);
            numMinTemperature.Margin = new Padding(4, 5, 4, 5);
            numMinTemperature.Minimum = new decimal(new int[] { -50, 0, 0, int.MinValue });
            numMinTemperature.Name = "numMinTemperature";
            numMinTemperature.Size = new Size(90, 27);
            numMinTemperature.TabIndex = 7;
            numMinTemperature.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // cboDevice
            // 
            cboDevice.DropDownStyle = ComboBoxStyle.DropDownList;
            cboDevice.FormattingEnabled = true;
            cboDevice.Location = new Point(95, 52);
            cboDevice.Margin = new Padding(4, 5, 4, 5);
            cboDevice.Name = "cboDevice";
            cboDevice.Size = new Size(223, 28);
            cboDevice.TabIndex = 6;
            // 
            // lblMaxHumidity
            // 
            lblMaxHumidity.AutoSize = true;
            lblMaxHumidity.Location = new Point(724, 25);
            lblMaxHumidity.Margin = new Padding(4, 0, 4, 0);
            lblMaxHumidity.Name = "lblMaxHumidity";
            lblMaxHumidity.Size = new Size(73, 20);
            lblMaxHumidity.TabIndex = 5;
            lblMaxHumidity.Text = "最大湿度:";
            // 
            // lblMinHumidity
            // 
            lblMinHumidity.AutoSize = true;
            lblMinHumidity.Location = new Point(604, 25);
            lblMinHumidity.Margin = new Padding(4, 0, 4, 0);
            lblMinHumidity.Name = "lblMinHumidity";
            lblMinHumidity.Size = new Size(73, 20);
            lblMinHumidity.TabIndex = 4;
            lblMinHumidity.Text = "最小湿度:";
            // 
            // lblMaxTemperature
            // 
            lblMaxTemperature.AutoSize = true;
            lblMaxTemperature.Location = new Point(484, 25);
            lblMaxTemperature.Margin = new Padding(4, 0, 4, 0);
            lblMaxTemperature.Name = "lblMaxTemperature";
            lblMaxTemperature.Size = new Size(73, 20);
            lblMaxTemperature.TabIndex = 3;
            lblMaxTemperature.Text = "最大温度:";
            // 
            // lblMinTemperature
            // 
            lblMinTemperature.AutoSize = true;
            lblMinTemperature.Location = new Point(364, 25);
            lblMinTemperature.Margin = new Padding(4, 0, 4, 0);
            lblMinTemperature.Name = "lblMinTemperature";
            lblMinTemperature.Size = new Size(73, 20);
            lblMinTemperature.TabIndex = 2;
            lblMinTemperature.Text = "最小温度:";
            // 
            // lblDevice
            // 
            lblDevice.AutoSize = true;
            lblDevice.Location = new Point(33, 55);
            lblDevice.Margin = new Padding(4, 0, 4, 0);
            lblDevice.Name = "lblDevice";
            lblDevice.Size = new Size(54, 20);
            lblDevice.TabIndex = 1;
            lblDevice.Text = "设备：";
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { SettingID, DeviceID2, DeviceName2, MinTemperature, MaxTemperature, MinHumidity, MaxHumidity });
            dataGridView2.Location = new Point(0, 171);
            dataGridView2.Margin = new Padding(4, 5, 4, 5);
            dataGridView2.MultiSelect = false;
            dataGridView2.Name = "dataGridView2";
            dataGridView2.ReadOnly = true;
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.RowTemplate.Height = 23;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(1334, 624);
            dataGridView2.TabIndex = 0;
            dataGridView2.SelectionChanged += dataGridView2_SelectionChanged;
            // 
            // SettingID
            // 
            SettingID.HeaderText = "设置ID";
            SettingID.MinimumWidth = 6;
            SettingID.Name = "SettingID";
            SettingID.ReadOnly = true;
            // 
            // DeviceID2
            // 
            DeviceID2.HeaderText = "设备ID";
            DeviceID2.MinimumWidth = 6;
            DeviceID2.Name = "DeviceID2";
            DeviceID2.ReadOnly = true;
            // 
            // DeviceName2
            // 
            DeviceName2.HeaderText = "设备名称";
            DeviceName2.MinimumWidth = 6;
            DeviceName2.Name = "DeviceName2";
            DeviceName2.ReadOnly = true;
            // 
            // MinTemperature
            // 
            MinTemperature.HeaderText = "最小温度";
            MinTemperature.MinimumWidth = 6;
            MinTemperature.Name = "MinTemperature";
            MinTemperature.ReadOnly = true;
            // 
            // MaxTemperature
            // 
            MaxTemperature.HeaderText = "最大温度";
            MaxTemperature.MinimumWidth = 6;
            MaxTemperature.Name = "MaxTemperature";
            MaxTemperature.ReadOnly = true;
            // 
            // MinHumidity
            // 
            MinHumidity.HeaderText = "最小湿度";
            MinHumidity.MinimumWidth = 6;
            MinHumidity.Name = "MinHumidity";
            MinHumidity.ReadOnly = true;
            // 
            // MaxHumidity
            // 
            MaxHumidity.HeaderText = "最大湿度";
            MaxHumidity.MinimumWidth = 6;
            MaxHumidity.Name = "MaxHumidity";
            MaxHumidity.ReadOnly = true;
            // 
            // AlarmForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1350, 833);
            Controls.Add(tabControl1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "AlarmForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "报警管理";
            Load += AlarmForm_Load;
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage2.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numMaxHumidity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinHumidity).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMaxTemperature).EndInit();
            ((System.ComponentModel.ISupportInitialize)numMinTemperature).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.TabPage tabPage2;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridView dataGridView2;
        private System.Windows.Forms.Button btnRefreshAlarms;
        private System.Windows.Forms.Button btnHandleAlarm;
        private System.Windows.Forms.Button btnSaveSetting;
        private System.Windows.Forms.Button btnDeleteSetting;
        private System.Windows.Forms.Button btnEditSetting;
        private System.Windows.Forms.Button btnAddSetting;
        private System.Windows.Forms.NumericUpDown numMaxHumidity;
        private System.Windows.Forms.NumericUpDown numMinHumidity;
        private System.Windows.Forms.NumericUpDown numMaxTemperature;
        private System.Windows.Forms.NumericUpDown numMinTemperature;
        private System.Windows.Forms.ComboBox cboDevice;
        private System.Windows.Forms.Label lblMaxHumidity;
        private System.Windows.Forms.Label lblMinHumidity;
        private System.Windows.Forms.Label lblMaxTemperature;
        private System.Windows.Forms.Label lblMinTemperature;
        private System.Windows.Forms.Label lblDevice;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlarmID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceName;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlarmType;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlarmValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn AlarmTime;
        private System.Windows.Forms.DataGridViewCheckBoxColumn IsHandled;
        private System.Windows.Forms.DataGridViewTextBoxColumn SettingID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceID2;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceName2;
        private System.Windows.Forms.DataGridViewTextBoxColumn MinTemperature;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaxTemperature;
        private System.Windows.Forms.DataGridViewTextBoxColumn MinHumidity;
        private System.Windows.Forms.DataGridViewTextBoxColumn MaxHumidity;
    }
}
