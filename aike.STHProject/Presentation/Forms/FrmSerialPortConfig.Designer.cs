namespace aike.STHProject.Presentation.Forms
{
    partial class FrmSerialPortConfig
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
            this.cbbStopBits = new System.Windows.Forms.ComboBox();
            this.cbbDataBits = new System.Windows.Forms.ComboBox();
            this.cbbParity = new System.Windows.Forms.ComboBox();
            this.cbbSlaveAddress = new System.Windows.Forms.ComboBox();
            this.cbbBaudRate = new System.Windows.Forms.ComboBox();
            this.cbbPortName = new System.Windows.Forms.ComboBox();
            this.butSaveSerialPortConfig = new System.Windows.Forms.Button();
            this.label18 = new System.Windows.Forms.Label();
            this.label17 = new System.Windows.Forms.Label();
            this.label16 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Coil = new System.Windows.Forms.Panel();
            this.btnCannelModify = new System.Windows.Forms.Button();
            this.nudWriteTimeOut = new System.Windows.Forms.NumericUpDown();
            this.nudReadTimeOut = new System.Windows.Forms.NumericUpDown();
            this.label5 = new System.Windows.Forms.Label();
            this.Coil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWriteTimeOut)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReadTimeOut)).BeginInit();
            this.SuspendLayout();
            // 
            // cbbStopBits
            // 
            this.cbbStopBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbStopBits.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbbStopBits.FormattingEnabled = true;
            this.cbbStopBits.Location = new System.Drawing.Point(107, 261);
            this.cbbStopBits.Name = "cbbStopBits";
            this.cbbStopBits.Size = new System.Drawing.Size(141, 29);
            this.cbbStopBits.TabIndex = 5;
            // 
            // cbbDataBits
            // 
            this.cbbDataBits.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbDataBits.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbbDataBits.FormattingEnabled = true;
            this.cbbDataBits.Location = new System.Drawing.Point(107, 218);
            this.cbbDataBits.Name = "cbbDataBits";
            this.cbbDataBits.Size = new System.Drawing.Size(141, 29);
            this.cbbDataBits.TabIndex = 4;
            // 
            // cbbParity
            // 
            this.cbbParity.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbParity.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbbParity.FormattingEnabled = true;
            this.cbbParity.Location = new System.Drawing.Point(107, 172);
            this.cbbParity.Name = "cbbParity";
            this.cbbParity.Size = new System.Drawing.Size(141, 29);
            this.cbbParity.TabIndex = 3;
            // 
            // cbbSlaveAddress
            // 
            this.cbbSlaveAddress.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbSlaveAddress.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbbSlaveAddress.FormattingEnabled = true;
            this.cbbSlaveAddress.Location = new System.Drawing.Point(107, 44);
            this.cbbSlaveAddress.Name = "cbbSlaveAddress";
            this.cbbSlaveAddress.Size = new System.Drawing.Size(141, 29);
            this.cbbSlaveAddress.TabIndex = 0;
            // 
            // cbbBaudRate
            // 
            this.cbbBaudRate.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbBaudRate.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbbBaudRate.FormattingEnabled = true;
            this.cbbBaudRate.Location = new System.Drawing.Point(107, 130);
            this.cbbBaudRate.Name = "cbbBaudRate";
            this.cbbBaudRate.Size = new System.Drawing.Size(141, 29);
            this.cbbBaudRate.TabIndex = 2;
            // 
            // cbbPortName
            // 
            this.cbbPortName.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbbPortName.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.cbbPortName.FormattingEnabled = true;
            this.cbbPortName.Location = new System.Drawing.Point(107, 88);
            this.cbbPortName.Name = "cbbPortName";
            this.cbbPortName.Size = new System.Drawing.Size(350, 29);
            this.cbbPortName.TabIndex = 1;
            // 
            // butSaveSerialPortConfig
            // 
            this.butSaveSerialPortConfig.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.butSaveSerialPortConfig.Location = new System.Drawing.Point(332, 276);
            this.butSaveSerialPortConfig.Name = "butSaveSerialPortConfig";
            this.butSaveSerialPortConfig.Size = new System.Drawing.Size(105, 36);
            this.butSaveSerialPortConfig.TabIndex = 8;
            this.butSaveSerialPortConfig.Text = "保存配置";
            this.butSaveSerialPortConfig.UseVisualStyleBackColor = true;
            this.butSaveSerialPortConfig.Click += new System.EventHandler(this.butSaveSerialPortConfig_Click);
            // 
            // label18
            // 
            this.label18.AutoSize = true;
            this.label18.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label18.Location = new System.Drawing.Point(23, 264);
            this.label18.Name = "label18";
            this.label18.Size = new System.Drawing.Size(74, 22);
            this.label18.TabIndex = 2;
            this.label18.Text = "停止位：";
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label17.Location = new System.Drawing.Point(23, 221);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(74, 22);
            this.label17.TabIndex = 2;
            this.label17.Text = "数据位：";
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label16.Location = new System.Drawing.Point(23, 175);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(74, 22);
            this.label16.TabIndex = 2;
            this.label16.Text = "校验位：";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label15.Location = new System.Drawing.Point(23, 133);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(74, 22);
            this.label15.TabIndex = 2;
            this.label15.Text = "波特率：";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label14.Location = new System.Drawing.Point(23, 91);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(74, 22);
            this.label14.TabIndex = 2;
            this.label14.Text = "串口号：";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label13.Location = new System.Drawing.Point(23, 47);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(74, 22);
            this.label13.TabIndex = 2;
            this.label13.Text = "站地址：";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(23, 308);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(74, 22);
            this.label1.TabIndex = 2;
            this.label1.Text = "读超时：";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(23, 356);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(74, 22);
            this.label2.TabIndex = 2;
            this.label2.Text = "写超时：";
            // 
            // Coil
            // 
            this.Coil.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Coil.Controls.Add(this.btnCannelModify);
            this.Coil.Controls.Add(this.cbbStopBits);
            this.Coil.Controls.Add(this.butSaveSerialPortConfig);
            this.Coil.Controls.Add(this.cbbDataBits);
            this.Coil.Controls.Add(this.nudWriteTimeOut);
            this.Coil.Controls.Add(this.cbbParity);
            this.Coil.Controls.Add(this.nudReadTimeOut);
            this.Coil.Controls.Add(this.cbbSlaveAddress);
            this.Coil.Controls.Add(this.cbbBaudRate);
            this.Coil.Controls.Add(this.cbbPortName);
            this.Coil.Controls.Add(this.label5);
            this.Coil.Controls.Add(this.label2);
            this.Coil.Controls.Add(this.label1);
            this.Coil.Controls.Add(this.label18);
            this.Coil.Controls.Add(this.label17);
            this.Coil.Controls.Add(this.label13);
            this.Coil.Controls.Add(this.label16);
            this.Coil.Controls.Add(this.label14);
            this.Coil.Controls.Add(this.label15);
            this.Coil.Location = new System.Drawing.Point(43, 26);
            this.Coil.Name = "Coil";
            this.Coil.Size = new System.Drawing.Size(476, 414);
            this.Coil.TabIndex = 0;
            // 
            // btnCannelModify
            // 
            this.btnCannelModify.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCannelModify.Location = new System.Drawing.Point(332, 344);
            this.btnCannelModify.Name = "btnCannelModify";
            this.btnCannelModify.Size = new System.Drawing.Size(105, 36);
            this.btnCannelModify.TabIndex = 9;
            this.btnCannelModify.Text = "取消修改";
            this.btnCannelModify.UseVisualStyleBackColor = true;
            this.btnCannelModify.Click += new System.EventHandler(this.btnCannelModify_Click);
            // 
            // nudWriteTimeOut
            // 
            this.nudWriteTimeOut.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.nudWriteTimeOut.Location = new System.Drawing.Point(107, 349);
            this.nudWriteTimeOut.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nudWriteTimeOut.Name = "nudWriteTimeOut";
            this.nudWriteTimeOut.Size = new System.Drawing.Size(141, 29);
            this.nudWriteTimeOut.TabIndex = 7;
            this.nudWriteTimeOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // nudReadTimeOut
            // 
            this.nudReadTimeOut.Font = new System.Drawing.Font("微软雅黑", 12F);
            this.nudReadTimeOut.Location = new System.Drawing.Point(107, 306);
            this.nudReadTimeOut.Maximum = new decimal(new int[] {
            5000,
            0,
            0,
            0});
            this.nudReadTimeOut.Name = "nudReadTimeOut";
            this.nudReadTimeOut.Size = new System.Drawing.Size(141, 29);
            this.nudReadTimeOut.TabIndex = 6;
            this.nudReadTimeOut.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Moccasin;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Dock = System.Windows.Forms.DockStyle.Top;
            this.label5.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(474, 34);
            this.label5.TabIndex = 13;
            this.label5.Text = "串口通讯参数配置";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmSerialPortConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(564, 481);
            this.Controls.Add(this.Coil);
            this.MaximizeBox = false;
            this.Name = "FrmSerialPortConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "串口参数配置";
            this.Coil.ResumeLayout(false);
            this.Coil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudWriteTimeOut)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudReadTimeOut)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.ComboBox cbbStopBits;
        private System.Windows.Forms.ComboBox cbbDataBits;
        private System.Windows.Forms.ComboBox cbbParity;
        private System.Windows.Forms.ComboBox cbbSlaveAddress;
        private System.Windows.Forms.ComboBox cbbBaudRate;
        private System.Windows.Forms.ComboBox cbbPortName;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label18;
        private System.Windows.Forms.Label label17;
        private System.Windows.Forms.Label label16;
        private System.Windows.Forms.Label label15;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.Button butSaveSerialPortConfig;
        private System.Windows.Forms.Panel Coil;
        private System.Windows.Forms.NumericUpDown nudWriteTimeOut;
        private System.Windows.Forms.NumericUpDown nudReadTimeOut;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnCannelModify;
    }
}