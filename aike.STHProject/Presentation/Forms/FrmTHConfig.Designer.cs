namespace aike.STHProject.Presentation.Forms
{
    partial class FrmTHConfig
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
            this.Coil = new System.Windows.Forms.Panel();
            this.btnCannelModify = new System.Windows.Forms.Button();
            this.nuHumidityAlarm = new System.Windows.Forms.NumericUpDown();
            this.nuTemperatureAlarm = new System.Windows.Forms.NumericUpDown();
            this.nuHumidityHys = new System.Windows.Forms.NumericUpDown();
            this.nuTemperatureHys = new System.Windows.Forms.NumericUpDown();
            this.btnSaveTHConfig = new System.Windows.Forms.Button();
            this.nuHumiditySet = new System.Windows.Forms.NumericUpDown();
            this.nuTemperatureSet = new System.Windows.Forms.NumericUpDown();
            this.label24 = new System.Windows.Forms.Label();
            this.label23 = new System.Windows.Forms.Label();
            this.label21 = new System.Windows.Forms.Label();
            this.label22 = new System.Windows.Forms.Label();
            this.label20 = new System.Windows.Forms.Label();
            this.label19 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.Coil.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuHumidityAlarm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTemperatureAlarm)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuHumidityHys)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTemperatureHys)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuHumiditySet)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTemperatureSet)).BeginInit();
            this.SuspendLayout();
            // 
            // Coil
            // 
            this.Coil.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.Coil.Controls.Add(this.nuHumidityAlarm);
            this.Coil.Controls.Add(this.nuTemperatureAlarm);
            this.Coil.Controls.Add(this.nuHumidityHys);
            this.Coil.Controls.Add(this.nuTemperatureHys);
            this.Coil.Controls.Add(this.btnSaveTHConfig);
            this.Coil.Controls.Add(this.nuHumiditySet);
            this.Coil.Controls.Add(this.nuTemperatureSet);
            this.Coil.Controls.Add(this.label24);
            this.Coil.Controls.Add(this.label23);
            this.Coil.Controls.Add(this.label21);
            this.Coil.Controls.Add(this.label22);
            this.Coil.Controls.Add(this.label20);
            this.Coil.Controls.Add(this.label19);
            this.Coil.Controls.Add(this.label5);
            this.Coil.Font = new System.Drawing.Font("微软雅黑", 14.25F);
            this.Coil.Location = new System.Drawing.Point(26, 16);
            this.Coil.Name = "Coil";
            this.Coil.Size = new System.Drawing.Size(370, 383);
            this.Coil.TabIndex = 0;
            // 
            // btnCannelModify
            // 
            this.btnCannelModify.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnCannelModify.Location = new System.Drawing.Point(228, 348);
            this.btnCannelModify.Name = "btnCannelModify";
            this.btnCannelModify.Size = new System.Drawing.Size(105, 36);
            this.btnCannelModify.TabIndex = 0;
            this.btnCannelModify.Text = "取消修改";
            this.btnCannelModify.UseVisualStyleBackColor = true;
            this.btnCannelModify.Click += new System.EventHandler(this.btnCannelModify_Click);
            // 
            // nuHumidityAlarm
            // 
            this.nuHumidityAlarm.DecimalPlaces = 2;
            this.nuHumidityAlarm.Location = new System.Drawing.Point(173, 275);
            this.nuHumidityAlarm.Name = "nuHumidityAlarm";
            this.nuHumidityAlarm.Size = new System.Drawing.Size(141, 33);
            this.nuHumidityAlarm.TabIndex = 5;
            this.nuHumidityAlarm.ValueChanged += new System.EventHandler(this.nuHumidityAlarm_ValueChanged);
            // 
            // nuTemperatureAlarm
            // 
            this.nuTemperatureAlarm.DecimalPlaces = 2;
            this.nuTemperatureAlarm.Location = new System.Drawing.Point(170, 138);
            this.nuTemperatureAlarm.Name = "nuTemperatureAlarm";
            this.nuTemperatureAlarm.Size = new System.Drawing.Size(141, 33);
            this.nuTemperatureAlarm.TabIndex = 2;
            this.nuTemperatureAlarm.ValueChanged += new System.EventHandler(this.nuTemperatureAlarm_ValueChanged);
            // 
            // nuHumidityHys
            // 
            this.nuHumidityHys.DecimalPlaces = 2;
            this.nuHumidityHys.Location = new System.Drawing.Point(173, 235);
            this.nuHumidityHys.Name = "nuHumidityHys";
            this.nuHumidityHys.Size = new System.Drawing.Size(141, 33);
            this.nuHumidityHys.TabIndex = 4;
            this.nuHumidityHys.ValueChanged += new System.EventHandler(this.nuHumidityHys_ValueChanged);
            // 
            // nuTemperatureHys
            // 
            this.nuTemperatureHys.DecimalPlaces = 2;
            this.nuTemperatureHys.Location = new System.Drawing.Point(170, 98);
            this.nuTemperatureHys.Name = "nuTemperatureHys";
            this.nuTemperatureHys.Size = new System.Drawing.Size(141, 33);
            this.nuTemperatureHys.TabIndex = 1;
            this.nuTemperatureHys.ValueChanged += new System.EventHandler(this.nuTemperatureHys_ValueChanged);
            // 
            // btnSaveTHConfig
            // 
            this.btnSaveTHConfig.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnSaveTHConfig.Location = new System.Drawing.Point(52, 331);
            this.btnSaveTHConfig.Name = "btnSaveTHConfig";
            this.btnSaveTHConfig.Size = new System.Drawing.Size(105, 36);
            this.btnSaveTHConfig.TabIndex = 6;
            this.btnSaveTHConfig.Text = "保存配置";
            this.btnSaveTHConfig.UseVisualStyleBackColor = true;
            this.btnSaveTHConfig.Click += new System.EventHandler(this.btnSaveTHConfig_Click);
            // 
            // nuHumiditySet
            // 
            this.nuHumiditySet.DecimalPlaces = 2;
            this.nuHumiditySet.Location = new System.Drawing.Point(173, 195);
            this.nuHumiditySet.Name = "nuHumiditySet";
            this.nuHumiditySet.Size = new System.Drawing.Size(141, 33);
            this.nuHumiditySet.TabIndex = 3;
            this.nuHumiditySet.ValueChanged += new System.EventHandler(this.nuHumiditySet_ValueChanged);
            // 
            // nuTemperatureSet
            // 
            this.nuTemperatureSet.DecimalPlaces = 2;
            this.nuTemperatureSet.Location = new System.Drawing.Point(170, 58);
            this.nuTemperatureSet.Name = "nuTemperatureSet";
            this.nuTemperatureSet.Size = new System.Drawing.Size(141, 33);
            this.nuTemperatureSet.TabIndex = 0;
            this.nuTemperatureSet.ValueChanged += new System.EventHandler(this.nuTemperatureSet_ValueChanged);
            // 
            // label24
            // 
            this.label24.AutoSize = true;
            this.label24.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label24.Location = new System.Drawing.Point(48, 278);
            this.label24.Name = "label24";
            this.label24.Size = new System.Drawing.Size(93, 26);
            this.label24.TabIndex = 13;
            this.label24.Text = "报警湿度:";
            // 
            // label23
            // 
            this.label23.AutoSize = true;
            this.label23.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label23.Location = new System.Drawing.Point(48, 238);
            this.label23.Name = "label23";
            this.label23.Size = new System.Drawing.Size(93, 26);
            this.label23.TabIndex = 11;
            this.label23.Text = "回差湿度:";
            // 
            // label21
            // 
            this.label21.AutoSize = true;
            this.label21.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label21.Location = new System.Drawing.Point(48, 141);
            this.label21.Name = "label21";
            this.label21.Size = new System.Drawing.Size(93, 26);
            this.label21.TabIndex = 10;
            this.label21.Text = "报警温度:";
            // 
            // label22
            // 
            this.label22.AutoSize = true;
            this.label22.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label22.Location = new System.Drawing.Point(48, 198);
            this.label22.Name = "label22";
            this.label22.Size = new System.Drawing.Size(93, 26);
            this.label22.TabIndex = 11;
            this.label22.Text = "设定湿度:";
            // 
            // label20
            // 
            this.label20.AutoSize = true;
            this.label20.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label20.Location = new System.Drawing.Point(48, 101);
            this.label20.Name = "label20";
            this.label20.Size = new System.Drawing.Size(93, 26);
            this.label20.TabIndex = 12;
            this.label20.Text = "回差温度:";
            // 
            // label19
            // 
            this.label19.AutoSize = true;
            this.label19.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label19.Location = new System.Drawing.Point(48, 61);
            this.label19.Name = "label19";
            this.label19.Size = new System.Drawing.Size(93, 26);
            this.label19.TabIndex = 13;
            this.label19.Text = "设定温度:";
            // 
            // label5
            // 
            this.label5.BackColor = System.Drawing.Color.Moccasin;
            this.label5.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.label5.Dock = System.Windows.Forms.DockStyle.Top;
            this.label5.Font = new System.Drawing.Font("微软雅黑", 14.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(0, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(368, 34);
            this.label5.TabIndex = 0;
            this.label5.Text = "温湿度上下限和报警设置";
            this.label5.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // FrmTHConfig
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(434, 411);
            this.Controls.Add(this.btnCannelModify);
            this.Controls.Add(this.Coil);
            this.MaximizeBox = false;
            this.Name = "FrmTHConfig";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "温湿度参数配置";
            this.Coil.ResumeLayout(false);
            this.Coil.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nuHumidityAlarm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTemperatureAlarm)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuHumidityHys)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTemperatureHys)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuHumiditySet)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nuTemperatureSet)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Panel Coil;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.NumericUpDown nuHumidityAlarm;
        private System.Windows.Forms.NumericUpDown nuTemperatureAlarm;
        private System.Windows.Forms.NumericUpDown nuHumidityHys;
        private System.Windows.Forms.NumericUpDown nuTemperatureHys;
        private System.Windows.Forms.Button btnSaveTHConfig;
        private System.Windows.Forms.NumericUpDown nuHumiditySet;
        private System.Windows.Forms.NumericUpDown nuTemperatureSet;
        private System.Windows.Forms.Label label24;
        private System.Windows.Forms.Label label23;
        private System.Windows.Forms.Label label21;
        private System.Windows.Forms.Label label22;
        private System.Windows.Forms.Label label20;
        private System.Windows.Forms.Label label19;
        private System.Windows.Forms.Button btnCannelModify;
    }
}