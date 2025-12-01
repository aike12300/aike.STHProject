namespace aike.STHProject
{
    partial class FrmTHDataChart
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.chartTHData = new System.Windows.Forms.DataVisualization.Charting.Chart();
            ((System.ComponentModel.ISupportInitialize)(this.chartTHData)).BeginInit();
            this.SuspendLayout();
            // 
            // chartTHData
            // 
            chartArea1.Name = "ChartArea1";
            this.chartTHData.ChartAreas.Add(chartArea1);
            this.chartTHData.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chartTHData.Legends.Add(legend1);
            this.chartTHData.Location = new System.Drawing.Point(0, 0);
            this.chartTHData.Name = "chartTHData";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartTHData.Series.Add(series1);
            this.chartTHData.Size = new System.Drawing.Size(1381, 867);
            this.chartTHData.TabIndex = 0;
            this.chartTHData.Text = "chart1";
            // 
            // FrmTHDataChart
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1381, 867);
            this.Controls.Add(this.chartTHData);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Name = "FrmTHDataChart";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "温湿度图表";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.FrmTHDataChart_FormClosing);
            this.Load += new System.EventHandler(this.FrmTHDataChart_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartTHData)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartTHData;
    }
}