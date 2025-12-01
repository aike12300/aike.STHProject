namespace aike.STHProject
{
    partial class FrmRegisterMap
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvHistoryData = new System.Windows.Forms.DataGridView();
            this.SerialNumber = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RecordTime = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.NodePath = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.TagName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RegisterAddress = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.DataType = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.RawValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.EngineeringValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Unit = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Coefficient = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.btnQueryHistoryData = new System.Windows.Forms.Button();
            this.dtpStartTime = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.dtpEndTime = new System.Windows.Forms.DateTimePicker();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtTagName = new System.Windows.Forms.TextBox();
            this.nudPageSize = new System.Windows.Forms.NumericUpDown();
            this.nudPageIndex = new System.Windows.Forms.NumericUpDown();
            this.btnExportHistoryData = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryData)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPageSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPageIndex)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvHistoryData
            // 
            this.dgvHistoryData.AllowUserToAddRows = false;
            this.dgvHistoryData.AllowUserToDeleteRows = false;
            this.dgvHistoryData.AllowUserToResizeColumns = false;
            this.dgvHistoryData.AllowUserToResizeRows = false;
            this.dgvHistoryData.BackgroundColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("SimSun", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvHistoryData.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvHistoryData.ColumnHeadersHeight = 30;
            this.dgvHistoryData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.SerialNumber,
            this.RecordTime,
            this.NodePath,
            this.TagName,
            this.RegisterAddress,
            this.DataType,
            this.RawValue,
            this.EngineeringValue,
            this.Unit,
            this.Coefficient});
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleCenter;
            dataGridViewCellStyle2.BackColor = System.Drawing.SystemColors.Window;
            dataGridViewCellStyle2.Font = new System.Drawing.Font("SimSun", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvHistoryData.DefaultCellStyle = dataGridViewCellStyle2;
            this.dgvHistoryData.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvHistoryData.EnableHeadersVisualStyles = false;
            this.dgvHistoryData.Location = new System.Drawing.Point(0, 134);
            this.dgvHistoryData.Name = "dgvHistoryData";
            this.dgvHistoryData.ReadOnly = true;
            this.dgvHistoryData.RowTemplate.Height = 23;
            this.dgvHistoryData.Size = new System.Drawing.Size(1184, 827);
            this.dgvHistoryData.TabIndex = 0;
            // 
            // SerialNumber
            // 
            this.SerialNumber.DataPropertyName = "SerialNumber";
            this.SerialNumber.HeaderText = "序号";
            this.SerialNumber.Name = "SerialNumber";
            this.SerialNumber.ReadOnly = true;
            this.SerialNumber.Width = 80;
            // 
            // RecordTime
            // 
            this.RecordTime.DataPropertyName = "RecordTime";
            this.RecordTime.HeaderText = "采集时间";
            this.RecordTime.Name = "RecordTime";
            this.RecordTime.ReadOnly = true;
            this.RecordTime.Width = 200;
            // 
            // NodePath
            // 
            this.NodePath.DataPropertyName = "NodePath";
            this.NodePath.HeaderText = "节点路径";
            this.NodePath.Name = "NodePath";
            this.NodePath.ReadOnly = true;
            this.NodePath.Width = 150;
            // 
            // TagName
            // 
            this.TagName.DataPropertyName = "TagName";
            this.TagName.HeaderText = "标签名";
            this.TagName.Name = "TagName";
            this.TagName.ReadOnly = true;
            this.TagName.Width = 120;
            // 
            // RegisterAddress
            // 
            this.RegisterAddress.DataPropertyName = "RegisterAddress";
            this.RegisterAddress.HeaderText = "寄存器地址";
            this.RegisterAddress.Name = "RegisterAddress";
            this.RegisterAddress.ReadOnly = true;
            this.RegisterAddress.Width = 110;
            // 
            // DataType
            // 
            this.DataType.DataPropertyName = "DataType";
            this.DataType.HeaderText = "数据类型";
            this.DataType.Name = "DataType";
            this.DataType.ReadOnly = true;
            // 
            // RawValue
            // 
            this.RawValue.DataPropertyName = "RawValue";
            this.RawValue.HeaderText = "原始值";
            this.RawValue.Name = "RawValue";
            this.RawValue.ReadOnly = true;
            // 
            // EngineeringValue
            // 
            this.EngineeringValue.DataPropertyName = "EngineeringValue";
            this.EngineeringValue.HeaderText = "工程值";
            this.EngineeringValue.Name = "EngineeringValue";
            this.EngineeringValue.ReadOnly = true;
            // 
            // Unit
            // 
            this.Unit.DataPropertyName = "Unit";
            this.Unit.HeaderText = "单位";
            this.Unit.Name = "Unit";
            this.Unit.ReadOnly = true;
            // 
            // Coefficient
            // 
            this.Coefficient.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;
            this.Coefficient.DataPropertyName = "Coefficient";
            this.Coefficient.HeaderText = "系数";
            this.Coefficient.Name = "Coefficient";
            this.Coefficient.ReadOnly = true;
            // 
            // btnQueryHistoryData
            // 
            this.btnQueryHistoryData.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnQueryHistoryData.Location = new System.Drawing.Point(872, 9);
            this.btnQueryHistoryData.Name = "btnQueryHistoryData";
            this.btnQueryHistoryData.Size = new System.Drawing.Size(118, 36);
            this.btnQueryHistoryData.TabIndex = 11;
            this.btnQueryHistoryData.Text = "查询历史数据";
            this.btnQueryHistoryData.UseVisualStyleBackColor = true;
            this.btnQueryHistoryData.Click += new System.EventHandler(this.btnQueryHistoryData_Click);
            // 
            // dtpStartTime
            // 
            this.dtpStartTime.CustomFormat = "yyy-MM-dd HH:mm:ss";
            this.dtpStartTime.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.dtpStartTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpStartTime.Location = new System.Drawing.Point(106, 20);
            this.dtpStartTime.Name = "dtpStartTime";
            this.dtpStartTime.Size = new System.Drawing.Size(194, 29);
            this.dtpStartTime.TabIndex = 13;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.label1.Location = new System.Drawing.Point(12, 24);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(90, 21);
            this.label1.TabIndex = 14;
            this.label1.Text = "开始时间：";
            // 
            // dtpEndTime
            // 
            this.dtpEndTime.CustomFormat = "yyy-MM-dd HH:mm:ss";
            this.dtpEndTime.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.dtpEndTime.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpEndTime.Location = new System.Drawing.Point(106, 66);
            this.dtpEndTime.Name = "dtpEndTime";
            this.dtpEndTime.Size = new System.Drawing.Size(194, 29);
            this.dtpEndTime.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.label2.Location = new System.Drawing.Point(12, 70);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(90, 21);
            this.label2.TabIndex = 14;
            this.label2.Text = "截止时间：";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.label3.Location = new System.Drawing.Point(324, 24);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(74, 21);
            this.label3.TabIndex = 14;
            this.label3.Text = "当前页：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.label4.Location = new System.Drawing.Point(324, 70);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(74, 21);
            this.label4.TabIndex = 14;
            this.label4.Text = "页行数：";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.label5.Location = new System.Drawing.Point(503, 24);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(74, 21);
            this.label5.TabIndex = 14;
            this.label5.Text = "标签名：";
            // 
            // txtTagName
            // 
            this.txtTagName.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.txtTagName.Location = new System.Drawing.Point(581, 20);
            this.txtTagName.Name = "txtTagName";
            this.txtTagName.Size = new System.Drawing.Size(107, 29);
            this.txtTagName.TabIndex = 15;
            // 
            // nudPageSize
            // 
            this.nudPageSize.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.nudPageSize.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.nudPageSize.Location = new System.Drawing.Point(392, 66);
            this.nudPageSize.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.nudPageSize.Minimum = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudPageSize.Name = "nudPageSize";
            this.nudPageSize.Size = new System.Drawing.Size(73, 29);
            this.nudPageSize.TabIndex = 16;
            this.nudPageSize.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.nudPageSize.ValueChanged += new System.EventHandler(this.nudPageSize_ValueChanged);
            // 
            // nudPageIndex
            // 
            this.nudPageIndex.Font = new System.Drawing.Font("Microsoft YaHei", 12F);
            this.nudPageIndex.Location = new System.Drawing.Point(392, 20);
            this.nudPageIndex.Maximum = new decimal(new int[] {
            200,
            0,
            0,
            0});
            this.nudPageIndex.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPageIndex.Name = "nudPageIndex";
            this.nudPageIndex.Size = new System.Drawing.Size(73, 29);
            this.nudPageIndex.TabIndex = 17;
            this.nudPageIndex.Value = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.nudPageIndex.ValueChanged += new System.EventHandler(this.nudPageIndex_ValueChanged);
            // 
            // btnExportHistoryData
            // 
            this.btnExportHistoryData.Font = new System.Drawing.Font("Microsoft YaHei", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.btnExportHistoryData.Location = new System.Drawing.Point(872, 55);
            this.btnExportHistoryData.Name = "btnExportHistoryData";
            this.btnExportHistoryData.Size = new System.Drawing.Size(118, 36);
            this.btnExportHistoryData.TabIndex = 11;
            this.btnExportHistoryData.Text = "导出历史数据";
            this.btnExportHistoryData.UseVisualStyleBackColor = true;
            this.btnExportHistoryData.Click += new System.EventHandler(this.btnExportHistoryData_Click);
            // 
            // FrmHistoryData
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 961);
            this.Controls.Add(this.nudPageSize);
            this.Controls.Add(this.nudPageIndex);
            this.Controls.Add(this.txtTagName);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.dtpEndTime);
            this.Controls.Add(this.dtpStartTime);
            this.Controls.Add(this.btnExportHistoryData);
            this.Controls.Add(this.btnQueryHistoryData);
            this.Controls.Add(this.dgvHistoryData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmHistoryData";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "历史数据查询";
            ((System.ComponentModel.ISupportInitialize)(this.dgvHistoryData)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPageSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudPageIndex)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvHistoryData;
        private System.Windows.Forms.Button btnQueryHistoryData;
        private System.Windows.Forms.DateTimePicker dtpStartTime;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker dtpEndTime;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtTagName;
        private System.Windows.Forms.NumericUpDown nudPageSize;
        private System.Windows.Forms.NumericUpDown nudPageIndex;
        private System.Windows.Forms.DataGridViewTextBoxColumn SerialNumber;
        private System.Windows.Forms.DataGridViewTextBoxColumn RecordTime;
        private System.Windows.Forms.DataGridViewTextBoxColumn NodePath;
        private System.Windows.Forms.DataGridViewTextBoxColumn TagName;
        private System.Windows.Forms.DataGridViewTextBoxColumn RegisterAddress;
        private System.Windows.Forms.DataGridViewTextBoxColumn DataType;
        private System.Windows.Forms.DataGridViewTextBoxColumn RawValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn EngineeringValue;
        private System.Windows.Forms.DataGridViewTextBoxColumn Unit;
        private System.Windows.Forms.DataGridViewTextBoxColumn Coefficient;
        private System.Windows.Forms.Button btnExportHistoryData;
    }
}