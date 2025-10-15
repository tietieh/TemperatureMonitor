namespace Forms
{
    partial class DeviceManagerForm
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
            btnTest = new Button();
            btnDelete = new Button();
            btnEdit = new Button();
            btnAdd = new Button();
            chkIsActive = new CheckBox();
            numSlaveID = new NumericUpDown();
            numPort = new NumericUpDown();
            txtIPAddress = new TextBox();
            txtDeviceName = new TextBox();
            lblSlaveID = new Label();
            lblPort = new Label();
            lblIPAddress = new Label();
            lblDeviceName = new Label();
            groupBox2 = new GroupBox();
            dataGridView1 = new DataGridView();
            DeviceID = new DataGridViewTextBoxColumn();
            DeviceName = new DataGridViewTextBoxColumn();
            IPAddress = new DataGridViewTextBoxColumn();
            Port = new DataGridViewTextBoxColumn();
            SlaveID = new DataGridViewTextBoxColumn();
            IsActive = new DataGridViewCheckBoxColumn();
            CreatedTime = new DataGridViewTextBoxColumn();
            btnRefresh = new Button();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numSlaveID).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numPort).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnTest);
            groupBox1.Controls.Add(btnDelete);
            groupBox1.Controls.Add(btnEdit);
            groupBox1.Controls.Add(btnAdd);
            groupBox1.Controls.Add(chkIsActive);
            groupBox1.Controls.Add(numSlaveID);
            groupBox1.Controls.Add(numPort);
            groupBox1.Controls.Add(txtIPAddress);
            groupBox1.Controls.Add(txtDeviceName);
            groupBox1.Controls.Add(lblSlaveID);
            groupBox1.Controls.Add(lblPort);
            groupBox1.Controls.Add(lblIPAddress);
            groupBox1.Controls.Add(lblDeviceName);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(4, 5, 4, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4, 5, 4, 5);
            groupBox1.Size = new Size(1200, 154);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "设备信息";
            // 
            // btnTest
            // 
            btnTest.Location = new Point(739, 27);
            btnTest.Margin = new Padding(4, 5, 4, 5);
            btnTest.Name = "btnTest";
            btnTest.Size = new Size(112, 38);
            btnTest.TabIndex = 12;
            btnTest.Text = "测试连接";
            btnTest.UseVisualStyleBackColor = true;
            btnTest.Click += btnTest_Click;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(617, 27);
            btnDelete.Margin = new Padding(4, 5, 4, 5);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(112, 38);
            btnDelete.TabIndex = 11;
            btnDelete.Text = "删除";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += btnDelete_Click;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(496, 27);
            btnEdit.Margin = new Padding(4, 5, 4, 5);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(112, 38);
            btnEdit.TabIndex = 10;
            btnEdit.Text = "修改";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += btnEdit_Click;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(375, 27);
            btnAdd.Margin = new Padding(4, 5, 4, 5);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(112, 38);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "添加";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += btnAdd_Click;
            // 
            // chkIsActive
            // 
            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Location = new Point(505, 113);
            chkIsActive.Margin = new Padding(4, 5, 4, 5);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.Size = new Size(61, 24);
            chkIsActive.TabIndex = 8;
            chkIsActive.Text = "启用";
            chkIsActive.UseVisualStyleBackColor = true;
            // 
            // numSlaveID
            // 
            numSlaveID.Location = new Point(375, 110);
            numSlaveID.Margin = new Padding(4, 5, 4, 5);
            numSlaveID.Maximum = new decimal(new int[] { 255, 0, 0, 0 });
            numSlaveID.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numSlaveID.Name = "numSlaveID";
            numSlaveID.Size = new Size(90, 27);
            numSlaveID.TabIndex = 7;
            numSlaveID.Value = new decimal(new int[] { 1, 0, 0, 0 });
            // 
            // numPort
            // 
            numPort.Location = new Point(247, 110);
            numPort.Margin = new Padding(4, 5, 4, 5);
            numPort.Maximum = new decimal(new int[] { 65535, 0, 0, 0 });
            numPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numPort.Name = "numPort";
            numPort.Size = new Size(90, 27);
            numPort.TabIndex = 6;
            numPort.Value = new decimal(new int[] { 9600, 0, 0, 0 });
            // 
            // txtIPAddress
            // 
            txtIPAddress.Location = new Point(117, 110);
            txtIPAddress.Margin = new Padding(4, 5, 4, 5);
            txtIPAddress.Name = "txtIPAddress";
            txtIPAddress.Size = new Size(118, 27);
            txtIPAddress.TabIndex = 5;
            txtIPAddress.Text = "COM1";
            // 
            // txtDeviceName
            // 
            txtDeviceName.Location = new Point(118, 33);
            txtDeviceName.Margin = new Padding(4, 5, 4, 5);
            txtDeviceName.Name = "txtDeviceName";
            txtDeviceName.Size = new Size(223, 27);
            txtDeviceName.TabIndex = 4;
            // 
            // lblSlaveID
            // 
            lblSlaveID.AutoSize = true;
            lblSlaveID.Location = new Point(375, 80);
            lblSlaveID.Margin = new Padding(4, 0, 4, 0);
            lblSlaveID.Name = "lblSlaveID";
            lblSlaveID.Size = new Size(58, 20);
            lblSlaveID.TabIndex = 3;
            lblSlaveID.Text = "从站ID:";
            // 
            // lblPort
            // 
            lblPort.AutoSize = true;
            lblPort.Location = new Point(247, 80);
            lblPort.Margin = new Padding(4, 0, 4, 0);
            lblPort.Name = "lblPort";
            lblPort.Size = new Size(58, 20);
            lblPort.TabIndex = 2;
            lblPort.Text = "波特率:";
            // 
            // lblIPAddress
            // 
            lblIPAddress.AutoSize = true;
            lblIPAddress.Location = new Point(117, 80);
            lblIPAddress.Margin = new Padding(4, 0, 4, 0);
            lblIPAddress.Name = "lblIPAddress";
            lblIPAddress.Size = new Size(58, 20);
            lblIPAddress.TabIndex = 1;
            lblIPAddress.Text = "串口号:";
            // 
            // lblDeviceName
            // 
            lblDeviceName.AutoSize = true;
            lblDeviceName.Location = new Point(30, 38);
            lblDeviceName.Margin = new Padding(4, 0, 4, 0);
            lblDeviceName.Name = "lblDeviceName";
            lblDeviceName.Size = new Size(73, 20);
            lblDeviceName.TabIndex = 0;
            lblDeviceName.Text = "设备名称:";
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(dataGridView1);
            groupBox2.Controls.Add(btnRefresh);
            groupBox2.Dock = DockStyle.Fill;
            groupBox2.Location = new Point(0, 154);
            groupBox2.Margin = new Padding(4, 5, 4, 5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4, 5, 4, 5);
            groupBox2.Size = new Size(1200, 596);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "设备列表";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { DeviceID, DeviceName, IPAddress, Port, SlaveID, IsActive, CreatedTime });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(4, 72);
            dataGridView1.Margin = new Padding(4, 5, 4, 5);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 23;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1192, 519);
            dataGridView1.TabIndex = 1;
            dataGridView1.SelectionChanged += dataGridView1_SelectionChanged;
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
            // IPAddress
            // 
            IPAddress.HeaderText = "串口号";
            IPAddress.MinimumWidth = 6;
            IPAddress.Name = "IPAddress";
            IPAddress.ReadOnly = true;
            // 
            // Port
            // 
            Port.HeaderText = "波特率";
            Port.MinimumWidth = 6;
            Port.Name = "Port";
            Port.ReadOnly = true;
            // 
            // SlaveID
            // 
            SlaveID.HeaderText = "从站ID";
            SlaveID.MinimumWidth = 6;
            SlaveID.Name = "SlaveID";
            SlaveID.ReadOnly = true;
            // 
            // IsActive
            // 
            IsActive.HeaderText = "启用";
            IsActive.MinimumWidth = 6;
            IsActive.Name = "IsActive";
            IsActive.ReadOnly = true;
            // 
            // CreatedTime
            // 
            CreatedTime.HeaderText = "创建时间";
            CreatedTime.MinimumWidth = 6;
            CreatedTime.Name = "CreatedTime";
            CreatedTime.ReadOnly = true;
            // 
            // btnRefresh
            // 
            btnRefresh.Dock = DockStyle.Top;
            btnRefresh.Location = new Point(4, 25);
            btnRefresh.Margin = new Padding(4, 5, 4, 5);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(1192, 47);
            btnRefresh.TabIndex = 0;
            btnRefresh.Text = "刷新";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // DeviceManagerForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1200, 750);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Margin = new Padding(4, 5, 4, 5);
            Name = "DeviceManagerForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "设备管理";
            Load += DeviceManagerForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numSlaveID).EndInit();
            ((System.ComponentModel.ISupportInitialize)numPort).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.Label lblDeviceName;
        private System.Windows.Forms.Label lblIPAddress;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.Label lblSlaveID;
        private System.Windows.Forms.TextBox txtDeviceName;
        private System.Windows.Forms.TextBox txtIPAddress;
        private System.Windows.Forms.NumericUpDown numPort;
        private System.Windows.Forms.NumericUpDown numSlaveID;
        private System.Windows.Forms.CheckBox chkIsActive;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnTest;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceName;
        private System.Windows.Forms.DataGridViewTextBoxColumn IPAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn Port;
        private System.Windows.Forms.DataGridViewTextBoxColumn SlaveID;
        private System.Windows.Forms.DataGridViewCheckBoxColumn IsActive;
        private System.Windows.Forms.DataGridViewTextBoxColumn CreatedTime;
    }
}
