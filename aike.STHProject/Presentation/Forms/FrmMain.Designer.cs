using System.Windows.Forms;

namespace aike.STHProject
{
    partial class FrmMain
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
            this.components = new System.ComponentModel.Container();
            this.warningLightTemperature = new thinger.CommonControlLib.thingerWarningLight();
            this.label2 = new System.Windows.Forms.Label();
            this.thingerHeadPanel1 = new thinger.CommonControlLib.thingerHeadPanel();
            this.equipMotor = new thinger.CommonControlLib.thingerPumpBasic();
            this.btnVertilating = new System.Windows.Forms.Button();
            this.btnHeating = new System.Windows.Forms.Button();
            this.ckbAutoControl = new System.Windows.Forms.CheckBox();
            this.label8 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.lblHumidity = new System.Windows.Forms.Label();
            this.lbltemperature = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.equipHouse = new System.Windows.Forms.PictureBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.meterHumidity = new thinger.CommonControlLib.thingerWave();
            this.meterTemperature = new thinger.CommonControlLib.thingerGauge();
            this.btnDeviceConnect = new System.Windows.Forms.Button();
            this.btnDevicePoller = new System.Windows.Forms.Button();
            this.btnStateMachinePoller = new System.Windows.Forms.Button();
            this.btnRestTemperatureAlarm = new System.Windows.Forms.Button();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.ledSerialPortState = new thinger.CommonControlLib.thingerLED();
            this.ledDevicePollerState = new thinger.CommonControlLib.thingerLED();
            this.lblStateMachinePollerState = new System.Windows.Forms.Label();
            this.ledStateMachinePollerState = new thinger.CommonControlLib.thingerLED();
            this.warningLightHunidity = new thinger.CommonControlLib.thingerWarningLight();
            this.btnResetHumidityAlarm = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.系统配置ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiSerialPortConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTHConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiPollerHostConfig = new System.Windows.Forms.ToolStripMenuItem();
            this.图表显示ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiTHChart = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDeviceData = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiDeviceDataSet = new System.Windows.Forms.ToolStripMenuItem();
            this.历史数据ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmiRegisterMap = new System.Windows.Forms.ToolStripMenuItem();
            this.设备状态ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tmsiPollerHostState = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel1 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslCurrentTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabel2 = new System.Windows.Forms.ToolStripStatusLabel();
            this.tsslRuningTime = new System.Windows.Forms.ToolStripStatusLabel();
            this.gbAlarm = new System.Windows.Forms.GroupBox();
            this.gbDevice = new System.Windows.Forms.GroupBox();
            this.label7 = new System.Windows.Forms.Label();
            this.listViewLogger = new System.Windows.Forms.ListView();
            this.Time = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Level = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.Message = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.timerRefreshUI = new System.Windows.Forms.Timer(this.components);
            this.thingerHeadPanel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.equipHouse)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.menuStrip1.SuspendLayout();
            this.statusStrip1.SuspendLayout();
            this.gbAlarm.SuspendLayout();
            this.gbDevice.SuspendLayout();
            this.SuspendLayout();
            // 
            // warningLightTemperature
            // 
            this.warningLightTemperature.IsWarning = false;
            this.warningLightTemperature.Location = new System.Drawing.Point(49, 74);
            this.warningLightTemperature.Margin = new System.Windows.Forms.Padding(5);
            this.warningLightTemperature.Name = "warningLightTemperature";
            this.warningLightTemperature.Size = new System.Drawing.Size(44, 52);
            this.warningLightTemperature.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.Font = new System.Drawing.Font("华文琥珀", 24F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.ForeColor = System.Drawing.Color.DodgerBlue;
            this.label2.Location = new System.Drawing.Point(89, 34);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(380, 40);
            this.label2.TabIndex = 5;
            this.label2.Text = "喷涂工艺温湿度控制系统";
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // thingerHeadPanel1
            // 
            this.thingerHeadPanel1.BackColor = System.Drawing.Color.FloralWhite;
            this.thingerHeadPanel1.BorderColor = System.Drawing.Color.Gray;
            this.thingerHeadPanel1.Controls.Add(this.equipMotor);
            this.thingerHeadPanel1.Controls.Add(this.btnVertilating);
            this.thingerHeadPanel1.Controls.Add(this.btnHeating);
            this.thingerHeadPanel1.Controls.Add(this.ckbAutoControl);
            this.thingerHeadPanel1.Controls.Add(this.label8);
            this.thingerHeadPanel1.Controls.Add(this.label5);
            this.thingerHeadPanel1.Controls.Add(this.lblHumidity);
            this.thingerHeadPanel1.Controls.Add(this.lbltemperature);
            this.thingerHeadPanel1.Controls.Add(this.label6);
            this.thingerHeadPanel1.Controls.Add(this.label10);
            this.thingerHeadPanel1.Controls.Add(this.label9);
            this.thingerHeadPanel1.Controls.Add(this.equipHouse);
            this.thingerHeadPanel1.Controls.Add(this.label12);
            this.thingerHeadPanel1.Controls.Add(this.label11);
            this.thingerHeadPanel1.Controls.Add(this.label3);
            this.thingerHeadPanel1.Controls.Add(this.meterHumidity);
            this.thingerHeadPanel1.Controls.Add(this.meterTemperature);
            this.thingerHeadPanel1.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.thingerHeadPanel1.HeadHeight = 30;
            this.thingerHeadPanel1.LinearGradientRate = 0.4F;
            this.thingerHeadPanel1.Location = new System.Drawing.Point(20, 94);
            this.thingerHeadPanel1.Name = "thingerHeadPanel1";
            this.thingerHeadPanel1.Size = new System.Drawing.Size(657, 617);
            this.thingerHeadPanel1.TabIndex = 1;
            this.thingerHeadPanel1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.thingerHeadPanel1.ThemeColor = System.Drawing.Color.DarkSeaGreen;
            this.thingerHeadPanel1.ThemeForeColor = System.Drawing.Color.Black;
            this.thingerHeadPanel1.TitleText = "温湿度采集可视化与设备状态";
            // 
            // equipMotor
            // 
            this.equipMotor.BackColor = System.Drawing.Color.FloralWhite;
            this.equipMotor.Color1 = System.Drawing.Color.FromArgb(((int)(((byte)(209)))), ((int)(((byte)(218)))), ((int)(((byte)(227)))));
            this.equipMotor.Color2 = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(164)))), ((int)(((byte)(173)))));
            this.equipMotor.Color3 = System.Drawing.Color.FromArgb(((int)(((byte)(195)))), ((int)(((byte)(200)))), ((int)(((byte)(207)))));
            this.equipMotor.Color4 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.equipMotor.Color5 = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(0)))), ((int)(((byte)(192)))));
            this.equipMotor.Color6 = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(128)))));
            this.equipMotor.Color7 = System.Drawing.Color.FromArgb(((int)(((byte)(92)))), ((int)(((byte)(100)))), ((int)(((byte)(111)))));
            this.equipMotor.Export = 2;
            this.equipMotor.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.equipMotor.IsRun = false;
            this.equipMotor.Location = new System.Drawing.Point(431, 427);
            this.equipMotor.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.equipMotor.Name = "equipMotor";
            this.equipMotor.Size = new System.Drawing.Size(112, 109);
            this.equipMotor.TabIndex = 4;
            this.equipMotor.Text = "thingerPumpBasic1";
            // 
            // btnVertilating
            // 
            this.btnVertilating.FlatAppearance.BorderSize = 0;
            this.btnVertilating.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnVertilating.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnVertilating.Location = new System.Drawing.Point(498, 315);
            this.btnVertilating.Name = "btnVertilating";
            this.btnVertilating.Size = new System.Drawing.Size(84, 36);
            this.btnVertilating.TabIndex = 1;
            this.btnVertilating.Text = "启动通风";
            this.btnVertilating.UseVisualStyleBackColor = true;
            this.btnVertilating.Click += new System.EventHandler(this.btnVertilating_Click);
            // 
            // btnHeating
            // 
            this.btnHeating.FlatAppearance.BorderSize = 0;
            this.btnHeating.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeating.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnHeating.Location = new System.Drawing.Point(171, 316);
            this.btnHeating.Name = "btnHeating";
            this.btnHeating.Size = new System.Drawing.Size(88, 36);
            this.btnHeating.TabIndex = 0;
            this.btnHeating.Text = "启动加热";
            this.btnHeating.UseVisualStyleBackColor = true;
            this.btnHeating.Click += new System.EventHandler(this.btnHeating_Click);
            // 
            // ckbAutoControl
            // 
            this.ckbAutoControl.AutoCheck = false;
            this.ckbAutoControl.AutoSize = true;
            this.ckbAutoControl.Location = new System.Drawing.Point(299, 320);
            this.ckbAutoControl.Name = "ckbAutoControl";
            this.ckbAutoControl.Size = new System.Drawing.Size(107, 29);
            this.ckbAutoControl.TabIndex = 3;
            this.ckbAutoControl.Text = "自动控制";
            this.ckbAutoControl.UseVisualStyleBackColor = true;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.Location = new System.Drawing.Point(577, 66);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(30, 26);
            this.label8.TabIndex = 2;
            this.label8.Text = "%";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(294, 66);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 26);
            this.label5.TabIndex = 2;
            this.label5.Text = "℃";
            // 
            // lblHumidity
            // 
            this.lblHumidity.AutoSize = true;
            this.lblHumidity.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblHumidity.Location = new System.Drawing.Point(517, 266);
            this.lblHumidity.Name = "lblHumidity";
            this.lblHumidity.Size = new System.Drawing.Size(65, 26);
            this.lblHumidity.TabIndex = 2;
            this.lblHumidity.Text = "00.00";
            // 
            // lbltemperature
            // 
            this.lbltemperature.AutoSize = true;
            this.lbltemperature.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbltemperature.Location = new System.Drawing.Point(174, 266);
            this.lbltemperature.Name = "lbltemperature";
            this.lbltemperature.Size = new System.Drawing.Size(65, 26);
            this.lbltemperature.TabIndex = 2;
            this.lbltemperature.Text = "00.00";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label6.Location = new System.Drawing.Point(442, 266);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(69, 26);
            this.label6.TabIndex = 2;
            this.label6.Text = "湿度：";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.Location = new System.Drawing.Point(424, 320);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(55, 26);
            this.label10.TabIndex = 2;
            this.label10.Text = "通风:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(110, 323);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(55, 26);
            this.label9.TabIndex = 2;
            this.label9.Text = "加热:";
            // 
            // equipHouse
            // 
            this.equipHouse.Image = global::aike.STHProject.Properties.Resources.off;
            this.equipHouse.Location = new System.Drawing.Point(13, 376);
            this.equipHouse.Name = "equipHouse";
            this.equipHouse.Size = new System.Drawing.Size(418, 178);
            this.equipHouse.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.equipHouse.TabIndex = 0;
            this.equipHouse.TabStop = false;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label12.Location = new System.Drawing.Point(345, 580);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(196, 26);
            this.label12.TabIndex = 2;
            this.label12.Text = "[停止]35~45%[开启]";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.Location = new System.Drawing.Point(77, 580);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(197, 26);
            this.label11.TabIndex = 2;
            this.label11.Text = "[加热]35~45℃[停止]";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(99, 266);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(69, 26);
            this.label3.TabIndex = 2;
            this.label3.Text = "温度：";
            // 
            // meterHumidity
            // 
            this.meterHumidity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(228)))), ((int)(((byte)(231)))), ((int)(((byte)(237)))));
            this.meterHumidity.ConerRadius = 10;
            this.meterHumidity.FillColor = System.Drawing.Color.Transparent;
            this.meterHumidity.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meterHumidity.ForeColor = System.Drawing.Color.Black;
            this.meterHumidity.IsRadius = true;
            this.meterHumidity.IsRectangle = true;
            this.meterHumidity.IsShowRect = false;
            this.meterHumidity.Location = new System.Drawing.Point(489, 66);
            this.meterHumidity.MaxValue = 100;
            this.meterHumidity.Name = "meterHumidity";
            this.meterHumidity.RectColor = System.Drawing.Color.White;
            this.meterHumidity.RectWidth = 5;
            this.meterHumidity.Size = new System.Drawing.Size(82, 171);
            this.meterHumidity.TabIndex = 1;
            this.meterHumidity.Value = 0;
            this.meterHumidity.ValueColor = System.Drawing.Color.ForestGreen;
            // 
            // meterTemperature
            // 
            this.meterTemperature.AlarmColor = System.Drawing.Color.Red;
            this.meterTemperature.BigScaleCount = 5;
            this.meterTemperature.CurrentValue = 0F;
            this.meterTemperature.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.meterTemperature.GaugeColor = System.Drawing.Color.Green;
            this.meterTemperature.IsAllowFullCircle = false;
            this.meterTemperature.IsTextVisible = true;
            this.meterTemperature.LeftGap = 10;
            this.meterTemperature.Location = new System.Drawing.Point(13, 62);
            this.meterTemperature.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.meterTemperature.Name = "meterTemperature";
            this.meterTemperature.PointerColor = System.Drawing.Color.Green;
            this.meterTemperature.PointerRadius = 5;
            this.meterTemperature.RangeAlarmMax = 80F;
            this.meterTemperature.RangeAlarmMin = 20F;
            this.meterTemperature.RangeMax = 100F;
            this.meterTemperature.RangeMin = 0F;
            this.meterTemperature.ScaleGap = 30;
            this.meterTemperature.ScaleHeight = 80;
            this.meterTemperature.ScaleWidth = 200;
            this.meterTemperature.Size = new System.Drawing.Size(335, 175);
            this.meterTemperature.SmallScaleCount = 10;
            this.meterTemperature.TabIndex = 0;
            this.meterTemperature.TextColor = System.Drawing.Color.Black;
            this.meterTemperature.TextGap = 50;
            this.meterTemperature.TopGap = 10;
            this.meterTemperature.UnitText = "℃";
            // 
            // btnDeviceConnect
            // 
            this.btnDeviceConnect.FlatAppearance.BorderSize = 0;
            this.btnDeviceConnect.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeviceConnect.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDeviceConnect.Location = new System.Drawing.Point(97, 38);
            this.btnDeviceConnect.Name = "btnDeviceConnect";
            this.btnDeviceConnect.Size = new System.Drawing.Size(114, 36);
            this.btnDeviceConnect.TabIndex = 0;
            this.btnDeviceConnect.Text = "连接设备";
            this.btnDeviceConnect.UseVisualStyleBackColor = false;
            this.btnDeviceConnect.Click += new System.EventHandler(this.btnDeviceConnect_Click);
            // 
            // btnDevicePoller
            // 
            this.btnDevicePoller.FlatAppearance.BorderSize = 0;
            this.btnDevicePoller.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDevicePoller.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnDevicePoller.Location = new System.Drawing.Point(97, 111);
            this.btnDevicePoller.Name = "btnDevicePoller";
            this.btnDevicePoller.Size = new System.Drawing.Size(114, 36);
            this.btnDevicePoller.TabIndex = 1;
            this.btnDevicePoller.Text = "启动轮询";
            this.btnDevicePoller.UseVisualStyleBackColor = true;
            this.btnDevicePoller.Click += new System.EventHandler(this.btnDevicePoller_Click);
            // 
            // btnStateMachinePoller
            // 
            this.btnStateMachinePoller.FlatAppearance.BorderSize = 0;
            this.btnStateMachinePoller.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStateMachinePoller.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnStateMachinePoller.Location = new System.Drawing.Point(96, 188);
            this.btnStateMachinePoller.Name = "btnStateMachinePoller";
            this.btnStateMachinePoller.Size = new System.Drawing.Size(116, 36);
            this.btnStateMachinePoller.TabIndex = 2;
            this.btnStateMachinePoller.Text = "启动状态机";
            this.btnStateMachinePoller.UseVisualStyleBackColor = true;
            this.btnStateMachinePoller.Click += new System.EventHandler(this.btnStateMachinePoller_Click);
            // 
            // btnRestTemperatureAlarm
            // 
            this.btnRestTemperatureAlarm.FlatAppearance.BorderSize = 0;
            this.btnRestTemperatureAlarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestTemperatureAlarm.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnRestTemperatureAlarm.Location = new System.Drawing.Point(27, 151);
            this.btnRestTemperatureAlarm.Name = "btnRestTemperatureAlarm";
            this.btnRestTemperatureAlarm.Size = new System.Drawing.Size(89, 36);
            this.btnRestTemperatureAlarm.TabIndex = 0;
            this.btnRestTemperatureAlarm.Text = "温度复位";
            this.btnRestTemperatureAlarm.UseVisualStyleBackColor = true;
            this.btnRestTemperatureAlarm.Click += new System.EventHandler(this.btnRestTemperatureAlarm_Click);
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = global::aike.STHProject.Properties.Resources.logo;
            this.pictureBox1.Location = new System.Drawing.Point(20, 36);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(40, 40);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            // 
            // ledSerialPortState
            // 
            this.ledSerialPortState.BorderWidth = 5;
            this.ledSerialPortState.CenterColor = System.Drawing.Color.White;
            this.ledSerialPortState.ColorList = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(77)))), ((int)(((byte)(59))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))))};
            this.ledSerialPortState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ledSerialPortState.GapWidth = 5;
            this.ledSerialPortState.IsBlink = false;
            this.ledSerialPortState.IsBorder = false;
            this.ledSerialPortState.IsHighLight = false;
            this.ledSerialPortState.LedState = 0;
            this.ledSerialPortState.Location = new System.Drawing.Point(35, 39);
            this.ledSerialPortState.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ledSerialPortState.Name = "ledSerialPortState";
            this.ledSerialPortState.Size = new System.Drawing.Size(38, 35);
            this.ledSerialPortState.TabIndex = 10;
            this.ledSerialPortState.TwinkleSpeed = 200;
            // 
            // ledDevicePollerState
            // 
            this.ledDevicePollerState.BorderWidth = 5;
            this.ledDevicePollerState.CenterColor = System.Drawing.Color.White;
            this.ledDevicePollerState.ColorList = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(77)))), ((int)(((byte)(59))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))))};
            this.ledDevicePollerState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ledDevicePollerState.GapWidth = 5;
            this.ledDevicePollerState.IsBlink = false;
            this.ledDevicePollerState.IsBorder = false;
            this.ledDevicePollerState.IsHighLight = false;
            this.ledDevicePollerState.LedState = 0;
            this.ledDevicePollerState.Location = new System.Drawing.Point(35, 112);
            this.ledDevicePollerState.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ledDevicePollerState.Name = "ledDevicePollerState";
            this.ledDevicePollerState.Size = new System.Drawing.Size(38, 35);
            this.ledDevicePollerState.TabIndex = 10;
            this.ledDevicePollerState.TwinkleSpeed = 200;
            // 
            // lblStateMachinePollerState
            // 
            this.lblStateMachinePollerState.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lblStateMachinePollerState.Location = new System.Drawing.Point(111, 246);
            this.lblStateMachinePollerState.Name = "lblStateMachinePollerState";
            this.lblStateMachinePollerState.Size = new System.Drawing.Size(101, 28);
            this.lblStateMachinePollerState.TabIndex = 11;
            this.lblStateMachinePollerState.Text = "系统状态";
            this.lblStateMachinePollerState.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // ledStateMachinePollerState
            // 
            this.ledStateMachinePollerState.BorderWidth = 5;
            this.ledStateMachinePollerState.CenterColor = System.Drawing.Color.White;
            this.ledStateMachinePollerState.ColorList = new System.Drawing.Color[] {
        System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(77)))), ((int)(((byte)(59))))),
        System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))))};
            this.ledStateMachinePollerState.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.ledStateMachinePollerState.GapWidth = 5;
            this.ledStateMachinePollerState.IsBlink = false;
            this.ledStateMachinePollerState.IsBorder = false;
            this.ledStateMachinePollerState.IsHighLight = false;
            this.ledStateMachinePollerState.LedState = 0;
            this.ledStateMachinePollerState.Location = new System.Drawing.Point(35, 189);
            this.ledStateMachinePollerState.Margin = new System.Windows.Forms.Padding(5, 4, 5, 4);
            this.ledStateMachinePollerState.Name = "ledStateMachinePollerState";
            this.ledStateMachinePollerState.Size = new System.Drawing.Size(38, 35);
            this.ledStateMachinePollerState.TabIndex = 10;
            this.ledStateMachinePollerState.TwinkleSpeed = 200;
            // 
            // warningLightHunidity
            // 
            this.warningLightHunidity.IsWarning = false;
            this.warningLightHunidity.Location = new System.Drawing.Point(162, 74);
            this.warningLightHunidity.Margin = new System.Windows.Forms.Padding(5);
            this.warningLightHunidity.Name = "warningLightHunidity";
            this.warningLightHunidity.Size = new System.Drawing.Size(44, 52);
            this.warningLightHunidity.TabIndex = 4;
            // 
            // btnResetHumidityAlarm
            // 
            this.btnResetHumidityAlarm.FlatAppearance.BorderSize = 0;
            this.btnResetHumidityAlarm.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnResetHumidityAlarm.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnResetHumidityAlarm.Location = new System.Drawing.Point(140, 151);
            this.btnResetHumidityAlarm.Name = "btnResetHumidityAlarm";
            this.btnResetHumidityAlarm.Size = new System.Drawing.Size(89, 36);
            this.btnResetHumidityAlarm.TabIndex = 1;
            this.btnResetHumidityAlarm.Text = "湿度复位";
            this.btnResetHumidityAlarm.UseVisualStyleBackColor = true;
            this.btnResetHumidityAlarm.Click += new System.EventHandler(this.btnResetHumidityAlarm_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(27, 43);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(88, 25);
            this.label1.TabIndex = 11;
            this.label1.Text = "温度报警";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(140, 43);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 25);
            this.label4.TabIndex = 11;
            this.label4.Text = "湿度报警";
            // 
            // menuStrip1
            // 
            this.menuStrip1.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.系统配置ToolStripMenuItem,
            this.图表显示ToolStripMenuItem,
            this.历史数据ToolStripMenuItem,
            this.设备状态ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(1000, 29);
            this.menuStrip1.TabIndex = 12;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // 系统配置ToolStripMenuItem
            // 
            this.系统配置ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiSerialPortConfig,
            this.tsmiTHConfig,
            this.tsmiPollerHostConfig});
            this.系统配置ToolStripMenuItem.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.系统配置ToolStripMenuItem.Name = "系统配置ToolStripMenuItem";
            this.系统配置ToolStripMenuItem.Size = new System.Drawing.Size(86, 25);
            this.系统配置ToolStripMenuItem.Text = "系统配置";
            // 
            // tsmiSerialPortConfig
            // 
            this.tsmiSerialPortConfig.Name = "tsmiSerialPortConfig";
            this.tsmiSerialPortConfig.Size = new System.Drawing.Size(160, 26);
            this.tsmiSerialPortConfig.Text = "串口配置";
            this.tsmiSerialPortConfig.Click += new System.EventHandler(this.tsmiSerialPortConfig_Click);
            // 
            // tsmiTHConfig
            // 
            this.tsmiTHConfig.Name = "tsmiTHConfig";
            this.tsmiTHConfig.Size = new System.Drawing.Size(160, 26);
            this.tsmiTHConfig.Text = "温湿度配置";
            this.tsmiTHConfig.Click += new System.EventHandler(this.tsmiTHConfig_Click);
            // 
            // tsmiPollerHostConfig
            // 
            this.tsmiPollerHostConfig.Name = "tsmiPollerHostConfig";
            this.tsmiPollerHostConfig.Size = new System.Drawing.Size(160, 26);
            this.tsmiPollerHostConfig.Text = "轮询配置";
            this.tsmiPollerHostConfig.Click += new System.EventHandler(this.tsmiPollerHostConfig_Click);
            // 
            // 图表显示ToolStripMenuItem
            // 
            this.图表显示ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiTHChart,
            this.tsmiDeviceData,
            this.tsmiDeviceDataSet});
            this.图表显示ToolStripMenuItem.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.图表显示ToolStripMenuItem.Name = "图表显示ToolStripMenuItem";
            this.图表显示ToolStripMenuItem.Size = new System.Drawing.Size(86, 25);
            this.图表显示ToolStripMenuItem.Text = "图表显示";
            // 
            // tsmiTHChart
            // 
            this.tsmiTHChart.Name = "tsmiTHChart";
            this.tsmiTHChart.Size = new System.Drawing.Size(176, 26);
            this.tsmiTHChart.Text = "温湿度图表";
            this.tsmiTHChart.Click += new System.EventHandler(this.tsmiTHChart_Click);
            // 
            // tsmiDeviceData
            // 
            this.tsmiDeviceData.Name = "tsmiDeviceData";
            this.tsmiDeviceData.Size = new System.Drawing.Size(176, 26);
            this.tsmiDeviceData.Text = "设备数据";
            this.tsmiDeviceData.Click += new System.EventHandler(this.tsmiDeviceData_Click);
            // 
            // tsmiDeviceDataSet
            // 
            this.tsmiDeviceDataSet.Name = "tsmiDeviceDataSet";
            this.tsmiDeviceDataSet.Size = new System.Drawing.Size(176, 26);
            this.tsmiDeviceDataSet.Text = "设备数据设置";
            this.tsmiDeviceDataSet.Click += new System.EventHandler(this.tsmiDeviceDataSet_Click);
            // 
            // 历史数据ToolStripMenuItem
            // 
            this.历史数据ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmiRegisterMap});
            this.历史数据ToolStripMenuItem.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.历史数据ToolStripMenuItem.Name = "历史数据ToolStripMenuItem";
            this.历史数据ToolStripMenuItem.Size = new System.Drawing.Size(86, 25);
            this.历史数据ToolStripMenuItem.Text = "历史数据";
            // 
            // tsmiRegisterMap
            // 
            this.tsmiRegisterMap.Name = "tsmiRegisterMap";
            this.tsmiRegisterMap.Size = new System.Drawing.Size(160, 26);
            this.tsmiRegisterMap.Text = "寄存器数据";
            this.tsmiRegisterMap.Click += new System.EventHandler(this.tsmiRegisterMap_Click);
            // 
            // 设备状态ToolStripMenuItem
            // 
            this.设备状态ToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tmsiPollerHostState});
            this.设备状态ToolStripMenuItem.Name = "设备状态ToolStripMenuItem";
            this.设备状态ToolStripMenuItem.Size = new System.Drawing.Size(86, 25);
            this.设备状态ToolStripMenuItem.Text = "设备状态";
            // 
            // tmsiPollerHostState
            // 
            this.tmsiPollerHostState.Name = "tmsiPollerHostState";
            this.tmsiPollerHostState.Size = new System.Drawing.Size(160, 26);
            this.tmsiPollerHostState.Text = "轮询器状态";
            this.tmsiPollerHostState.Click += new System.EventHandler(this.tmsiPollerHostState_Click);
            // 
            // statusStrip1
            // 
            this.statusStrip1.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel1,
            this.tsslCurrentTime,
            this.toolStripStatusLabel2,
            this.tsslRuningTime});
            this.statusStrip1.Location = new System.Drawing.Point(0, 829);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1000, 26);
            this.statusStrip1.TabIndex = 13;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            this.toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            this.toolStripStatusLabel1.Size = new System.Drawing.Size(90, 21);
            this.toolStripStatusLabel1.Text = "当前时间：";
            // 
            // tsslCurrentTime
            // 
            this.tsslCurrentTime.Name = "tsslCurrentTime";
            this.tsslCurrentTime.Size = new System.Drawing.Size(189, 21);
            this.tsslCurrentTime.Text = "yyyy-MM-dd HH:mm:ss";
            // 
            // toolStripStatusLabel2
            // 
            this.toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            this.toolStripStatusLabel2.Size = new System.Drawing.Size(90, 21);
            this.toolStripStatusLabel2.Text = "运行时长：";
            // 
            // tsslRuningTime
            // 
            this.tsslRuningTime.Name = "tsslRuningTime";
            this.tsslRuningTime.Size = new System.Drawing.Size(86, 21);
            this.tsslRuningTime.Text = "HH:mm:ss";
            // 
            // gbAlarm
            // 
            this.gbAlarm.Controls.Add(this.warningLightTemperature);
            this.gbAlarm.Controls.Add(this.warningLightHunidity);
            this.gbAlarm.Controls.Add(this.btnRestTemperatureAlarm);
            this.gbAlarm.Controls.Add(this.label4);
            this.gbAlarm.Controls.Add(this.btnResetHumidityAlarm);
            this.gbAlarm.Controls.Add(this.label1);
            this.gbAlarm.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbAlarm.Location = new System.Drawing.Point(706, 94);
            this.gbAlarm.Name = "gbAlarm";
            this.gbAlarm.Size = new System.Drawing.Size(247, 199);
            this.gbAlarm.TabIndex = 2;
            this.gbAlarm.TabStop = false;
            this.gbAlarm.Text = "报警复位";
            // 
            // gbDevice
            // 
            this.gbDevice.Controls.Add(this.ledSerialPortState);
            this.gbDevice.Controls.Add(this.btnDeviceConnect);
            this.gbDevice.Controls.Add(this.ledDevicePollerState);
            this.gbDevice.Controls.Add(this.btnDevicePoller);
            this.gbDevice.Controls.Add(this.ledStateMachinePollerState);
            this.gbDevice.Controls.Add(this.btnStateMachinePoller);
            this.gbDevice.Controls.Add(this.label7);
            this.gbDevice.Controls.Add(this.lblStateMachinePollerState);
            this.gbDevice.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.gbDevice.Location = new System.Drawing.Point(706, 332);
            this.gbDevice.Name = "gbDevice";
            this.gbDevice.Size = new System.Drawing.Size(247, 298);
            this.gbDevice.TabIndex = 0;
            this.gbDevice.TabStop = false;
            this.gbDevice.Text = "设备启动";
            // 
            // label7
            // 
            this.label7.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(6, 246);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(99, 28);
            this.label7.TabIndex = 11;
            this.label7.Text = "系统状态：";
            this.label7.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // listViewLogger
            // 
            this.listViewLogger.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.Time,
            this.Level,
            this.Message});
            this.listViewLogger.Font = new System.Drawing.Font("微软雅黑", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.listViewLogger.FullRowSelect = true;
            this.listViewLogger.GridLines = true;
            this.listViewLogger.HeaderStyle = System.Windows.Forms.ColumnHeaderStyle.None;
            this.listViewLogger.HideSelection = false;
            this.listViewLogger.Location = new System.Drawing.Point(20, 717);
            this.listViewLogger.Name = "listViewLogger";
            this.listViewLogger.Size = new System.Drawing.Size(968, 105);
            this.listViewLogger.TabIndex = 3;
            this.listViewLogger.UseCompatibleStateImageBehavior = false;
            this.listViewLogger.View = System.Windows.Forms.View.Details;
            // 
            // Time
            // 
            this.Time.Text = "时间";
            this.Time.Width = 180;
            // 
            // Level
            // 
            this.Level.Text = "级别";
            this.Level.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.Level.Width = 100;
            // 
            // Message
            // 
            this.Message.Text = "消息";
            this.Message.Width = 650;
            // 
            // timerRefreshUI
            // 
            this.timerRefreshUI.Enabled = true;
            this.timerRefreshUI.Interval = 500;
            this.timerRefreshUI.Tick += new System.EventHandler(this.TimerRefreshUI_Tick);
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.Control;
            this.ClientSize = new System.Drawing.Size(1000, 855);
            this.Controls.Add(this.listViewLogger);
            this.Controls.Add(this.gbDevice);
            this.Controls.Add(this.gbAlarm);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.thingerHeadPanel1);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MainMenuStrip = this.menuStrip1;
            this.MaximizeBox = false;
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "初学上位机实战案例[基于Modbu协议]";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmMain_FormClosing);
            this.Load += new System.EventHandler(this.FrmMain_Load);
            this.thingerHeadPanel1.ResumeLayout(false);
            this.thingerHeadPanel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.equipHouse)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            this.gbAlarm.ResumeLayout(false);
            this.gbAlarm.PerformLayout();
            this.gbDevice.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pictureBox1;
        private thinger.CommonControlLib.thingerWarningLight warningLightTemperature;
        private System.Windows.Forms.Label label2;
        private thinger.CommonControlLib.thingerHeadPanel thingerHeadPanel1;
        private thinger.CommonControlLib.thingerWave meterHumidity;
        private thinger.CommonControlLib.thingerGauge meterTemperature;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label lblHumidity;
        private System.Windows.Forms.Label lbltemperature;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.CheckBox ckbAutoControl;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.PictureBox equipHouse;
        private thinger.CommonControlLib.thingerPumpBasic equipMotor;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.Label label11;
        private Button btnDeviceConnect;
        private Button btnDevicePoller;
        private Button btnVertilating;
        private Button btnHeating;
        private Button btnStateMachinePoller;
        private Button btnRestTemperatureAlarm;
        private thinger.CommonControlLib.thingerLED ledSerialPortState;
        private thinger.CommonControlLib.thingerLED ledDevicePollerState;
        private Label lblStateMachinePollerState;
        private thinger.CommonControlLib.thingerLED ledStateMachinePollerState;
        private thinger.CommonControlLib.thingerWarningLight warningLightHunidity;
        private Button btnResetHumidityAlarm;
        private Label label1;
        private Label label4;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem 系统配置ToolStripMenuItem;
        private ToolStripMenuItem 图表显示ToolStripMenuItem;
        private ToolStripMenuItem 历史数据ToolStripMenuItem;
        private ToolStripMenuItem tsmiSerialPortConfig;
        private ToolStripMenuItem tsmiTHConfig;
        private ToolStripMenuItem tsmiPollerHostConfig;
        private ToolStripMenuItem tsmiTHChart;
        private ToolStripMenuItem tsmiDeviceData;
        private ToolStripMenuItem tsmiRegisterMap;
        private StatusStrip statusStrip1;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel tsslCurrentTime;
        private ToolStripMenuItem 设备状态ToolStripMenuItem;
        private ToolStripMenuItem tmsiPollerHostState;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripStatusLabel tsslRuningTime;
        private GroupBox gbAlarm;
        private GroupBox gbDevice;
        private ColumnHeader Time;
        private ColumnHeader Level;
        private ColumnHeader Message;
        private ListView listViewLogger;
        private Timer timerRefreshUI;
        private Label label7;
        private ToolStripMenuItem tsmiDeviceDataSet;
    }
}

