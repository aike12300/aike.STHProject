using aike.STHProject.Infrastructure.ObjectTree;
using aike.STHProject.Infrastructure.Winforms;
using aike.STHProject.Models;
using aike.STHProject.Application.Services;
using aike.STHProject.Infrastructure.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using aike.STHProject.Core.Interface;

namespace aike.STHProject
{
    public partial class FrmTHDataChart : Form
    {
        public FrmTHDataChart(ITagManager tagManager)
        {
            InitializeComponent();

            ChartHelper.ResetZoomOnRightDoubleClick(chartTHData);

            ChartHelper.InitializeChart(chartTHData);

            ChartHelper.EnableZoom(chartTHData);
            ChartHelper.ToggleSmooth(chartTHData);

            ChartHelper.EnableLegendToggle(chartTHData);
            TagManager = tagManager;
        }

        private const int MAXCOUNT = 50;
        TagNode Node => TagManager.GetTreeNode("风机占位");
        private ITagManager TagManager { get; set; }

        /// <summary>
        /// 订阅事件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmTHDataChart_Load(object sender, EventArgs e)
        {

            Node.NodeTagChanged += Node_TagChanged;
        }

        private void Node_TagChanged(string tagName, object engineeringValue, object rawValue)
        {
            BeginInvoke(new Action(() =>
            {
                double data = Convert.ToDouble(engineeringValue) - 100;
                string now = DateTime.Now.ToString("HH-mm-ss.fff");
                switch (tagName)
                {
                    case "AI3数值3":
                        chartTHData.Series["温度"].Points.AddXY(now, data); break;
                    case "AI4数值3":
                        chartTHData.Series["湿度"].Points.AddXY(now, data); break;
                }
                while (chartTHData.Series["温度"].Points.Count > MAXCOUNT)
                    chartTHData.Series["温度"].Points.RemoveAt(0);
                while (chartTHData.Series["湿度"].Points.Count > MAXCOUNT)
                    chartTHData.Series["湿度"].Points.RemoveAt(0);
            }));
            
        }

        /// <summary>
        /// 取消事件订阅
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void FrmTHDataChart_FormClosing(object sender, FormClosingEventArgs e)
        {

            Node.NodeTagChanged -= Node_TagChanged;

        }



    }
}
