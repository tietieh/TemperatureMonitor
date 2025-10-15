namespace Forms
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            menuStrip1 = new MenuStrip();
            设备管理ToolStripMenuItem = new ToolStripMenuItem();
            添加设备ToolStripMenuItem = new ToolStripMenuItem();
            设备列表ToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            退出ToolStripMenuItem = new ToolStripMenuItem();
            监控ToolStripMenuItem = new ToolStripMenuItem();
            开始监控ToolStripMenuItem = new ToolStripMenuItem();
            停止监控ToolStripMenuItem = new ToolStripMenuItem();
            报警ToolStripMenuItem = new ToolStripMenuItem();
            报警设置ToolStripMenuItem = new ToolStripMenuItem();
            报警记录ToolStripMenuItem = new ToolStripMenuItem();
            数据ToolStripMenuItem = new ToolStripMenuItem();
            历史数据ToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            statusLabel = new ToolStripStatusLabel();
            monitoringStatusLabel = new ToolStripStatusLabel();
            dataGridView1 = new DataGridView();
            DeviceID = new DataGridViewTextBoxColumn();
            DeviceName = new DataGridViewTextBoxColumn();
            Temperature = new DataGridViewTextBoxColumn();
            Humidity = new DataGridViewTextBoxColumn();
            RecordTime = new DataGridViewTextBoxColumn();
            Status = new DataGridViewTextBoxColumn();
            timer1 = new System.Windows.Forms.Timer(components);
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 设备管理ToolStripMenuItem, 监控ToolStripMenuItem, 报警ToolStripMenuItem, 数据ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(9, 3, 0, 3);
            menuStrip1.Size = new Size(1103, 30);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // 设备管理ToolStripMenuItem
            // 
            设备管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 添加设备ToolStripMenuItem, 设备列表ToolStripMenuItem, toolStripSeparator1, 退出ToolStripMenuItem });
            设备管理ToolStripMenuItem.Name = "设备管理ToolStripMenuItem";
            设备管理ToolStripMenuItem.Size = new Size(83, 24);
            设备管理ToolStripMenuItem.Text = "设备管理";
            // 
            // 添加设备ToolStripMenuItem
            // 
            添加设备ToolStripMenuItem.Name = "添加设备ToolStripMenuItem";
            添加设备ToolStripMenuItem.Size = new Size(224, 26);
            添加设备ToolStripMenuItem.Text = "添加设备";
            添加设备ToolStripMenuItem.Click += 添加设备ToolStripMenuItem_Click;
            // 
            // 设备列表ToolStripMenuItem
            // 
            设备列表ToolStripMenuItem.Name = "设备列表ToolStripMenuItem";
            设备列表ToolStripMenuItem.Size = new Size(224, 26);
            设备列表ToolStripMenuItem.Text = "设备列表";
            设备列表ToolStripMenuItem.Click += 设备列表ToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(221, 6);
            // 
            // 退出ToolStripMenuItem
            // 
            退出ToolStripMenuItem.Name = "退出ToolStripMenuItem";
            退出ToolStripMenuItem.Size = new Size(224, 26);
            退出ToolStripMenuItem.Text = "退出";
            退出ToolStripMenuItem.Click += 退出ToolStripMenuItem_Click;
            // 
            // 监控ToolStripMenuItem
            // 
            监控ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 开始监控ToolStripMenuItem, 停止监控ToolStripMenuItem });
            监控ToolStripMenuItem.Name = "监控ToolStripMenuItem";
            监控ToolStripMenuItem.Size = new Size(53, 24);
            监控ToolStripMenuItem.Text = "监控";
            // 
            // 开始监控ToolStripMenuItem
            // 
            开始监控ToolStripMenuItem.Name = "开始监控ToolStripMenuItem";
            开始监控ToolStripMenuItem.Size = new Size(152, 26);
            开始监控ToolStripMenuItem.Text = "开始监控";
            开始监控ToolStripMenuItem.Click += 开始监控ToolStripMenuItem_Click;
            // 
            // 停止监控ToolStripMenuItem
            // 
            停止监控ToolStripMenuItem.Name = "停止监控ToolStripMenuItem";
            停止监控ToolStripMenuItem.Size = new Size(152, 26);
            停止监控ToolStripMenuItem.Text = "停止监控";
            停止监控ToolStripMenuItem.Click += 停止监控ToolStripMenuItem_Click;
            // 
            // 报警ToolStripMenuItem
            // 
            报警ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 报警设置ToolStripMenuItem, 报警记录ToolStripMenuItem });
            报警ToolStripMenuItem.Name = "报警ToolStripMenuItem";
            报警ToolStripMenuItem.Size = new Size(53, 24);
            报警ToolStripMenuItem.Text = "报警";
            // 
            // 报警设置ToolStripMenuItem
            // 
            报警设置ToolStripMenuItem.Name = "报警设置ToolStripMenuItem";
            报警设置ToolStripMenuItem.Size = new Size(152, 26);
            报警设置ToolStripMenuItem.Text = "报警设置";
            报警设置ToolStripMenuItem.Click += 报警设置ToolStripMenuItem_Click;
            // 
            // 报警记录ToolStripMenuItem
            // 
            报警记录ToolStripMenuItem.Name = "报警记录ToolStripMenuItem";
            报警记录ToolStripMenuItem.Size = new Size(152, 26);
            报警记录ToolStripMenuItem.Text = "报警记录";
            报警记录ToolStripMenuItem.Click += 报警记录ToolStripMenuItem_Click;
            // 
            // 数据ToolStripMenuItem
            // 
            数据ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 历史数据ToolStripMenuItem });
            数据ToolStripMenuItem.Name = "数据ToolStripMenuItem";
            数据ToolStripMenuItem.Size = new Size(53, 24);
            数据ToolStripMenuItem.Text = "数据";
            // 
            // 历史数据ToolStripMenuItem
            // 
            历史数据ToolStripMenuItem.Name = "历史数据ToolStripMenuItem";
            历史数据ToolStripMenuItem.Size = new Size(152, 26);
            历史数据ToolStripMenuItem.Text = "历史数据";
            历史数据ToolStripMenuItem.Click += 历史数据ToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { statusLabel, monitoringStatusLabel });
            statusStrip1.Location = new Point(0, 724);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(2, 0, 21, 0);
            statusStrip1.Size = new Size(1103, 26);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // statusLabel
            // 
            statusLabel.Name = "statusLabel";
            statusLabel.Size = new Size(39, 20);
            statusLabel.Text = "就绪";
            // 
            // monitoringStatusLabel
            // 
            monitoringStatusLabel.Name = "monitoringStatusLabel";
            monitoringStatusLabel.Size = new Size(114, 20);
            monitoringStatusLabel.Text = "监控状态：停止";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { DeviceID, DeviceName, Temperature, Humidity, RecordTime, Status });
            dataGridView1.Dock = DockStyle.Fill;
            dataGridView1.Location = new Point(0, 30);
            dataGridView1.Margin = new Padding(4, 5, 4, 5);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.RowTemplate.Height = 23;
            dataGridView1.Size = new Size(1103, 694);
            dataGridView1.TabIndex = 2;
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
            // Status
            // 
            Status.HeaderText = "状态";
            Status.MinimumWidth = 6;
            Status.Name = "Status";
            Status.ReadOnly = true;
            // 
            // timer1
            // 
            timer1.Interval = 5000;
            timer1.Tick += timer1_Tick;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1103, 750);
            Controls.Add(dataGridView1);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(4, 5, 4, 5);
            Name = "MainForm";
            Text = "温度监控系统";
            FormClosing += MainForm_FormClosing;
            Load += MainForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 设备管理ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 添加设备ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 设备列表ToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem 退出ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 监控ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 开始监控ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 停止监控ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 报警ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 报警设置ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 报警记录ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 数据ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 历史数据ToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
        private System.Windows.Forms.ToolStripStatusLabel monitoringStatusLabel;
        private System.Windows.Forms.DataGridView dataGridView1;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceID;
        private System.Windows.Forms.DataGridViewTextBoxColumn DeviceName;
        private System.Windows.Forms.DataGridViewTextBoxColumn Temperature;
        private System.Windows.Forms.DataGridViewTextBoxColumn Humidity;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecordTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn Status;
        private System.Windows.Forms.Timer timer1;
    }
}