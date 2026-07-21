namespace DSJH_ADC_Open
{
    partial class Form1
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所必需的方法，不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.grpSerialConfig = new System.Windows.Forms.GroupBox();
            this.btnRefreshPort = new System.Windows.Forms.Button();
            this.btnOpen = new System.Windows.Forms.Button();
            this.cmbBaudRate = new System.Windows.Forms.ComboBox();
            this.lblBaudRate = new System.Windows.Forms.Label();
            this.cmbPort = new System.Windows.Forms.ComboBox();
            this.lblPort = new System.Windows.Forms.Label();
            this.grpDataDisplay = new System.Windows.Forms.GroupBox();
            this.lblAdValue = new System.Windows.Forms.Label();
            this.lblWeightValue = new System.Windows.Forms.Label();
            this.lblAdTitle = new System.Windows.Forms.Label();
            this.lblWeightTitle = new System.Windows.Forms.Label();
            this.lblDecimalPlaces = new System.Windows.Forms.Label();
            this.numDecimalPlaces = new System.Windows.Forms.NumericUpDown();
            this.grpReceiveLog = new System.Windows.Forms.GroupBox();
            this.btnClearLog = new System.Windows.Forms.Button();
            this.txtReceive = new System.Windows.Forms.TextBox();
            this.grpControl = new System.Windows.Forms.GroupBox();
            this.btnSendCustom = new System.Windows.Forms.Button();
            this.txtCustomCmd = new System.Windows.Forms.TextBox();
            this.lblCustomCmd = new System.Windows.Forms.Label();
            this.cmbUnit = new System.Windows.Forms.ComboBox();
            this.lblUnit = new System.Windows.Forms.Label();
            this.txtStandardValue = new System.Windows.Forms.TextBox();
            this.lblStandardValue = new System.Windows.Forms.Label();
            this.btnCalibrate = new System.Windows.Forms.Button();
            this.btnSetZero = new System.Windows.Forms.Button();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.statusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.grpSerialConfig.SuspendLayout();
            this.grpDataDisplay.SuspendLayout();
            this.grpReceiveLog.SuspendLayout();
            this.grpControl.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDecimalPlaces)).BeginInit();
            this.SuspendLayout();
            // 
            // grpSerialConfig
            // 
            this.grpSerialConfig.Controls.Add(this.btnRefreshPort);
            this.grpSerialConfig.Controls.Add(this.btnOpen);
            this.grpSerialConfig.Controls.Add(this.cmbBaudRate);
            this.grpSerialConfig.Controls.Add(this.lblBaudRate);
            this.grpSerialConfig.Controls.Add(this.cmbPort);
            this.grpSerialConfig.Controls.Add(this.lblPort);
            this.grpSerialConfig.Location = new System.Drawing.Point(12, 12);
            this.grpSerialConfig.Name = "grpSerialConfig";
            this.grpSerialConfig.Size = new System.Drawing.Size(960, 75);
            this.grpSerialConfig.TabIndex = 0;
            this.grpSerialConfig.TabStop = false;
            this.grpSerialConfig.Text = "串口配置";
            // 
            // btnRefreshPort
            // 
            this.btnRefreshPort.Location = new System.Drawing.Point(330, 30);
            this.btnRefreshPort.Name = "btnRefreshPort";
            this.btnRefreshPort.Size = new System.Drawing.Size(75, 25);
            this.btnRefreshPort.TabIndex = 5;
            this.btnRefreshPort.Text = "刷新";
            this.btnRefreshPort.UseVisualStyleBackColor = true;
            this.btnRefreshPort.Click += new System.EventHandler(this.btnRefreshPort_Click);
            // 
            // btnOpen
            // 
            this.btnOpen.BackColor = System.Drawing.Color.LightGreen;
            this.btnOpen.Font = new System.Drawing.Font("微软雅黑", 9F, System.Drawing.FontStyle.Bold);
            this.btnOpen.Location = new System.Drawing.Point(850, 30);
            this.btnOpen.Name = "btnOpen";
            this.btnOpen.Size = new System.Drawing.Size(95, 25);
            this.btnOpen.TabIndex = 4;
            this.btnOpen.Text = "打开串口";
            this.btnOpen.UseVisualStyleBackColor = false;
            this.btnOpen.Click += new System.EventHandler(this.btnOpen_Click);
            // 
            // cmbBaudRate
            // 
            this.cmbBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbBaudRate.FormattingEnabled = true;
            this.cmbBaudRate.Items.AddRange(new object[] {
            "1200",
            "2400",
            "4800",
            "9600",
            "19200",
            "38400",
            "57600",
            "115200",
            "230400",
            "460800",
            "921600"});
            this.cmbBaudRate.Location = new System.Drawing.Point(720, 31);
            this.cmbBaudRate.Name = "cmbBaudRate";
            this.cmbBaudRate.Size = new System.Drawing.Size(110, 25);
            this.cmbBaudRate.TabIndex = 3;
            // 
            // lblBaudRate
            // 
            this.lblBaudRate.AutoSize = true;
            this.lblBaudRate.Location = new System.Drawing.Point(660, 34);
            this.lblBaudRate.Name = "lblBaudRate";
            this.lblBaudRate.Size = new System.Drawing.Size(47, 17);
            this.lblBaudRate.TabIndex = 2;
            this.lblBaudRate.Text = "波特率:";
            // 
            // cmbPort
            // 
            this.cmbPort.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPort.FormattingEnabled = true;
            this.cmbPort.Location = new System.Drawing.Point(210, 31);
            this.cmbPort.Name = "cmbPort";
            this.cmbPort.Size = new System.Drawing.Size(110, 25);
            this.cmbPort.TabIndex = 1;
            // 
            // lblPort
            // 
            this.lblPort.AutoSize = true;
            this.lblPort.Location = new System.Drawing.Point(150, 34);
            this.lblPort.Name = "lblPort";
            this.lblPort.Size = new System.Drawing.Size(35, 17);
            this.lblPort.TabIndex = 0;
            this.lblPort.Text = "串口:";
            //
            // grpDataDisplay
            //
            this.grpDataDisplay.Controls.Add(this.numDecimalPlaces);
            this.grpDataDisplay.Controls.Add(this.lblDecimalPlaces);
            this.grpDataDisplay.Controls.Add(this.lblAdValue);
            this.grpDataDisplay.Controls.Add(this.lblWeightValue);
            this.grpDataDisplay.Controls.Add(this.lblAdTitle);
            this.grpDataDisplay.Controls.Add(this.lblWeightTitle);
            this.grpDataDisplay.Location = new System.Drawing.Point(12, 93);
            this.grpDataDisplay.Name = "grpDataDisplay";
            this.grpDataDisplay.Size = new System.Drawing.Size(960, 140);
            this.grpDataDisplay.TabIndex = 1;
            this.grpDataDisplay.TabStop = false;
            this.grpDataDisplay.Text = "实时数据显示";
            //
            // lblDecimalPlaces
            //
            this.lblDecimalPlaces.AutoSize = true;
            this.lblDecimalPlaces.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblDecimalPlaces.Location = new System.Drawing.Point(20, 28);
            this.lblDecimalPlaces.Name = "lblDecimalPlaces";
            this.lblDecimalPlaces.Size = new System.Drawing.Size(68, 20);
            this.lblDecimalPlaces.TabIndex = 6;
            this.lblDecimalPlaces.Text = "小数位:";
            //
            // numDecimalPlaces
            //
            this.numDecimalPlaces.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.numDecimalPlaces.Location = new System.Drawing.Point(90, 25);
            this.numDecimalPlaces.Maximum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numDecimalPlaces.Minimum = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numDecimalPlaces.Name = "numDecimalPlaces";
            this.numDecimalPlaces.Size = new System.Drawing.Size(60, 27);
            this.numDecimalPlaces.TabIndex = 7;
            this.numDecimalPlaces.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numDecimalPlaces.ValueChanged += new System.EventHandler(this.numDecimalPlaces_ValueChanged);
            //
            // lblAdValue
            //
            this.lblAdValue.BackColor = System.Drawing.Color.Black;
            this.lblAdValue.Font = new System.Drawing.Font("Consolas", 28F, System.Drawing.FontStyle.Bold);
            this.lblAdValue.ForeColor = System.Drawing.Color.Cyan;
            this.lblAdValue.Location = new System.Drawing.Point(580, 55);
            this.lblAdValue.Name = "lblAdValue";
            this.lblAdValue.Size = new System.Drawing.Size(370, 80);
            this.lblAdValue.TabIndex = 5;
            this.lblAdValue.Text = "0";
            this.lblAdValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblWeightValue
            //
            this.lblWeightValue.BackColor = System.Drawing.Color.Black;
            this.lblWeightValue.Font = new System.Drawing.Font("Consolas", 28F, System.Drawing.FontStyle.Bold);
            this.lblWeightValue.ForeColor = System.Drawing.Color.Lime;
            this.lblWeightValue.Location = new System.Drawing.Point(95, 55);
            this.lblWeightValue.Name = "lblWeightValue";
            this.lblWeightValue.Size = new System.Drawing.Size(380, 80);
            this.lblWeightValue.TabIndex = 3;
            this.lblWeightValue.Text = "0.000 g";
            this.lblWeightValue.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // lblAdTitle
            //
            this.lblAdTitle.AutoSize = true;
            this.lblAdTitle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblAdTitle.Location = new System.Drawing.Point(500, 90);
            this.lblAdTitle.Name = "lblAdTitle";
            this.lblAdTitle.Size = new System.Drawing.Size(72, 22);
            this.lblAdTitle.TabIndex = 4;
            this.lblAdTitle.Text = "AD内码:";
            //
            // lblWeightTitle
            //
            this.lblWeightTitle.AutoSize = true;
            this.lblWeightTitle.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold);
            this.lblWeightTitle.Location = new System.Drawing.Point(20, 90);
            this.lblWeightTitle.Name = "lblWeightTitle";
            this.lblWeightTitle.Size = new System.Drawing.Size(63, 22);
            this.lblWeightTitle.TabIndex = 2;
            this.lblWeightTitle.Text = "重量值:";
            // 
            // grpReceiveLog
            // 
            this.grpReceiveLog.Controls.Add(this.btnClearLog);
            this.grpReceiveLog.Controls.Add(this.txtReceive);
            this.grpReceiveLog.Location = new System.Drawing.Point(12, 239);
            this.grpReceiveLog.Name = "grpReceiveLog";
            this.grpReceiveLog.Size = new System.Drawing.Size(960, 200);
            this.grpReceiveLog.TabIndex = 2;
            this.grpReceiveLog.TabStop = false;
            this.grpReceiveLog.Text = "接收数据日志";
            // 
            // btnClearLog
            // 
            this.btnClearLog.Location = new System.Drawing.Point(870, 22);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(75, 25);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "清除";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.btnClearLog_Click);
            // 
            // txtReceive
            // 
            this.txtReceive.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtReceive.Location = new System.Drawing.Point(15, 25);
            this.txtReceive.Multiline = true;
            this.txtReceive.Name = "txtReceive";
            this.txtReceive.ReadOnly = true;
            this.txtReceive.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtReceive.Size = new System.Drawing.Size(845, 165);
            this.txtReceive.TabIndex = 0;
            // 
            // grpControl
            // 
            this.grpControl.Controls.Add(this.btnSendCustom);
            this.grpControl.Controls.Add(this.txtCustomCmd);
            this.grpControl.Controls.Add(this.lblCustomCmd);
            this.grpControl.Controls.Add(this.cmbUnit);
            this.grpControl.Controls.Add(this.lblUnit);
            this.grpControl.Controls.Add(this.txtStandardValue);
            this.grpControl.Controls.Add(this.lblStandardValue);
            this.grpControl.Controls.Add(this.btnCalibrate);
            this.grpControl.Controls.Add(this.btnSetZero);
            this.grpControl.Location = new System.Drawing.Point(12, 445);
            this.grpControl.Name = "grpControl";
            this.grpControl.Size = new System.Drawing.Size(960, 160);
            this.grpControl.TabIndex = 3;
            this.grpControl.TabStop = false;
            this.grpControl.Text = "控制命令";
            // 
            // btnSendCustom
            // 
            this.btnSendCustom.BackColor = System.Drawing.Color.LightGray;
            this.btnSendCustom.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.btnSendCustom.Location = new System.Drawing.Point(850, 95);
            this.btnSendCustom.Name = "btnSendCustom";
            this.btnSendCustom.Size = new System.Drawing.Size(95, 30);
            this.btnSendCustom.TabIndex = 7;
            this.btnSendCustom.Text = "发送";
            this.btnSendCustom.UseVisualStyleBackColor = false;
            this.btnSendCustom.Click += new System.EventHandler(this.btnSendCustom_Click);
            // 
            // txtCustomCmd
            // 
            this.txtCustomCmd.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.txtCustomCmd.Location = new System.Drawing.Point(108, 96);
            this.txtCustomCmd.Name = "txtCustomCmd";
            this.txtCustomCmd.Size = new System.Drawing.Size(730, 25);
            this.txtCustomCmd.TabIndex = 6;
            // 
            // lblCustomCmd
            // 
            this.lblCustomCmd.AutoSize = true;
            this.lblCustomCmd.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblCustomCmd.Location = new System.Drawing.Point(20, 100);
            this.lblCustomCmd.Name = "lblCustomCmd";
            this.lblCustomCmd.Size = new System.Drawing.Size(82, 20);
            this.lblCustomCmd.TabIndex = 5;
            this.lblCustomCmd.Text = "自定义命令:";
            // 
            // cmbUnit
            // 
            this.cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUnit.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.cmbUnit.FormattingEnabled = true;
            this.cmbUnit.Items.AddRange(new object[] {
            "g",
            "kg",
            "mg",
            "oz",
            "lb"});
            this.cmbUnit.Location = new System.Drawing.Point(440, 38);
            this.cmbUnit.Name = "cmbUnit";
            this.cmbUnit.Size = new System.Drawing.Size(45, 27);
            this.cmbUnit.TabIndex = 3;
            // 
            // lblUnit
            // 
            this.lblUnit.AutoSize = true;
            this.lblUnit.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblUnit.Location = new System.Drawing.Point(394, 42);
            this.lblUnit.Name = "lblUnit";
            this.lblUnit.Size = new System.Drawing.Size(37, 20);
            this.lblUnit.TabIndex = 3;
            this.lblUnit.Text = "单位";
            // 
            // txtStandardValue
            // 
            this.txtStandardValue.Font = new System.Drawing.Font("微软雅黑", 11F);
            this.txtStandardValue.Location = new System.Drawing.Point(268, 38);
            this.txtStandardValue.Name = "txtStandardValue";
            this.txtStandardValue.Size = new System.Drawing.Size(120, 27);
            this.txtStandardValue.TabIndex = 2;
            this.txtStandardValue.Text = "500";
            // 
            // lblStandardValue
            // 
            this.lblStandardValue.AutoSize = true;
            this.lblStandardValue.Font = new System.Drawing.Font("微软雅黑", 10F);
            this.lblStandardValue.Location = new System.Drawing.Point(180, 42);
            this.lblStandardValue.Name = "lblStandardValue";
            this.lblStandardValue.Size = new System.Drawing.Size(68, 20);
            this.lblStandardValue.TabIndex = 1;
            this.lblStandardValue.Text = "校准砝码:";
            // 
            // btnCalibrate
            // 
            this.btnCalibrate.BackColor = System.Drawing.Color.Khaki;
            this.btnCalibrate.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.btnCalibrate.Location = new System.Drawing.Point(490, 30);
            this.btnCalibrate.Name = "btnCalibrate";
            this.btnCalibrate.Size = new System.Drawing.Size(130, 45);
            this.btnCalibrate.TabIndex = 4;
            this.btnCalibrate.Text = "校准";
            this.btnCalibrate.UseVisualStyleBackColor = false;
            this.btnCalibrate.Click += new System.EventHandler(this.btnCalibrate_Click);
            // 
            // btnSetZero
            // 
            this.btnSetZero.BackColor = System.Drawing.Color.LightSkyBlue;
            this.btnSetZero.Font = new System.Drawing.Font("微软雅黑", 11F, System.Drawing.FontStyle.Bold);
            this.btnSetZero.Location = new System.Drawing.Point(25, 30);
            this.btnSetZero.Name = "btnSetZero";
            this.btnSetZero.Size = new System.Drawing.Size(130, 45);
            this.btnSetZero.TabIndex = 0;
            this.btnSetZero.Text = "置零";
            this.btnSetZero.UseVisualStyleBackColor = false;
            this.btnSetZero.Click += new System.EventHandler(this.btnSetZero_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusLabel});
            this.statusStrip1.Location = new System.Drawing.Point(0, 613);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(984, 22);
            this.statusStrip1.TabIndex = 4;
            // 
            // statusLabel
            // 
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(32, 17);
            this.statusLabel.Text = "就绪";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 635);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.grpControl);
            this.Controls.Add(this.grpReceiveLog);
            this.Controls.Add(this.grpDataDisplay);
            this.Controls.Add(this.grpSerialConfig);
            this.Font = new System.Drawing.Font("微软雅黑", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "DSJH ADC 串口工具";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.grpSerialConfig.ResumeLayout(false);
            this.grpSerialConfig.PerformLayout();
            this.grpDataDisplay.ResumeLayout(false);
            this.grpDataDisplay.PerformLayout();
            this.grpReceiveLog.ResumeLayout(false);
            this.grpReceiveLog.PerformLayout();
            this.grpControl.ResumeLayout(false);
            this.grpControl.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numDecimalPlaces)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox grpSerialConfig;
        private System.Windows.Forms.Button btnRefreshPort;
        private System.Windows.Forms.Button btnOpen;
        private System.Windows.Forms.ComboBox cmbBaudRate;
        private System.Windows.Forms.Label lblBaudRate;
        private System.Windows.Forms.ComboBox cmbPort;
        private System.Windows.Forms.Label lblPort;
        private System.Windows.Forms.GroupBox grpDataDisplay;
        private System.Windows.Forms.Label lblAdValue;
        private System.Windows.Forms.Label lblWeightValue;
        private System.Windows.Forms.Label lblAdTitle;
        private System.Windows.Forms.Label lblWeightTitle;
        private System.Windows.Forms.Label lblDecimalPlaces;
        private System.Windows.Forms.NumericUpDown numDecimalPlaces;
        private System.Windows.Forms.GroupBox grpReceiveLog;
        private System.Windows.Forms.Button btnClearLog;
        private System.Windows.Forms.TextBox txtReceive;
        private System.Windows.Forms.GroupBox grpControl;
        private System.Windows.Forms.Button btnSendCustom;
        private System.Windows.Forms.TextBox txtCustomCmd;
        private System.Windows.Forms.Label lblCustomCmd;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.TextBox txtStandardValue;
        private System.Windows.Forms.Label lblStandardValue;
        private System.Windows.Forms.Button btnCalibrate;
        private System.Windows.Forms.Button btnSetZero;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel statusLabel;
    }
}

