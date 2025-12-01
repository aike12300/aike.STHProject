using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace aike.STHProject.Infrastructure.Winforms
{
    public class ChartHelper
    {
        // 原始湿度缓存，用来恢复
        private static readonly System.Collections.Generic.List<DataPoint> _rawHumidity = new System.Collections.Generic.List<DataPoint>();

        /// <summary>
        /// 让游标吸附到最近的线上点
        /// mode = 0：必须精确点在点上（HitTest）
        /// mode = 1：附近即可吸附（距离计算）
        /// </summary>
        public static void SnapCursorToLine(Chart chart, int mode = 0)
        {
            chart.MouseMove += (s, e) =>
            {
                if (chart.Series.Count == 0) return;

                var area = chart.ChartAreas[0];
                var ser = chart.Series[0];

                double xPos = 0, yPos = 0;
                bool found = false;

                if (mode == 0)                // 精确 HitTest
                {
                    var hit = chart.HitTest(e.X, e.Y);
                    if (hit.PointIndex >= 0)
                    {
                        var dp = ser.Points[hit.PointIndex];
                        xPos = dp.XValue;
                        yPos = dp.YValues[0];
                        found = true;
                    }
                }
                else                          // 附近吸附
                {
                    double mouseX = area.AxisX.PixelPositionToValue(e.X);
                    double mouseY = area.AxisY.PixelPositionToValue(e.Y);

                    double minDist = double.MaxValue;
                    foreach (DataPoint dp in ser.Points)
                    {
                        double dist = Math.Abs(dp.XValue - mouseX) +
                                      Math.Abs(dp.YValues[0] - mouseY);
                        if (dist < minDist)
                        {
                            minDist = dist;
                            xPos = dp.XValue;
                            yPos = dp.YValues[0];
                            found = true;
                        }
                    }
                }

                if (found)
                {
                    area.CursorX.SetCursorPosition(xPos);
                    area.CursorY.SetCursorPosition(yPos);
                }
            };

        }

        #region 还原缩放
        /// <summary>
        /// 把图表还原到原始大小（X、Y 轴一起）
        /// 可在任何事件里调用，也可手动绑定
        /// </summary>
        private static void ResetZoom(Chart chart)
        {
            chart.ChartAreas[0].AxisX.ScaleView.ZoomReset();
            chart.ChartAreas[0].AxisY.ScaleView.ZoomReset();
        }
        /// <summary>
        /// 启用滚轮缩放
        /// </summary>
        public static void EnableZoom(Chart chart)
        {
            var ca = chart.ChartAreas[0];
            ca.CursorX.IsUserEnabled = true;
            ca.CursorX.IsUserSelectionEnabled = true;
            ca.CursorY.IsUserEnabled = true;
            ca.CursorY.IsUserSelectionEnabled = true;
            ca.AxisX.ScaleView.Zoomable = true;
            ca.AxisY.ScaleView.Zoomable = true;
            ca.AxisY2.ScaleView.Zoomable = true;
        }

        /// <summary>
        /// 把 ResetZoom 绑定到右键双击事件
        /// 只需调用一次即可
        /// </summary>
        public static void ResetZoomOnRightDoubleClick(Chart chart)
        {
            chart.MouseDoubleClick += (s, e) =>
            {
                if (e.Button == MouseButtons.Right)
                    ResetZoom(chart);
            };
        }
        #endregion

        /// <summary>
        /// 初始化图表
        /// </summary>
        /// <param name="chart"></param>
        public static void InitializeChart(Chart chart)
        {
            
            //标题
            chart.Titles.Clear();
            chart.Titles.Add("温湿度图表");
            var c = chart.Titles[0];
            c.Font = new Font("微软雅黑", 16, FontStyle.Bold);
            c.ForeColor = Color.Blue;
            c.Alignment = ContentAlignment.MiddleCenter;

            //图表区域
            if (chart.ChartAreas.Count == 0) chart.ChartAreas.Add("温湿度图表");
            var area = chart.ChartAreas[0];
            area.BackColor = Color.Wheat;

            //X轴
            var ax = area.AxisX;
            ax.Title = "时间(ms)";
            ax.Interval = 1;
            ax.TitleFont = new Font("微软雅黑", 11);
            ax.TitleAlignment = StringAlignment.Far;
            ax.MajorGrid.LineColor = Color.LightGray;
            ax.ArrowStyle = AxisArrowStyle.Triangle;



            //左Y轴（温度）
            var ay = area.AxisY;
            ay.Title = "温度(℃)";
            ay.TitleFont = new Font("微软雅黑", 11);
            ay.TitleAlignment = StringAlignment.Far;
            ay.MajorGrid.LineColor = Color.LightGray;
            ay.ArrowStyle = AxisArrowStyle.Triangle;
            ay.Interval = 5;
            ay.Minimum = 15;
            ay.Maximum = 85;

            //右Y轴（湿度）
            var ay2 = area.AxisY2;
            ay2.Title = "湿度(%)";
            ay2.TitleFont = new Font("微软雅黑", 11);
            ay2.TitleAlignment = StringAlignment.Near;
            ay2.MajorGrid.LineColor = Color.LightGreen;
            ay2.ArrowStyle = AxisArrowStyle.Triangle;
            ay2.Interval = 5;
            ay2.Minimum = 15;
            ay2.Maximum = 85;

            //图例
            if (chart.Legends.Count == 0) chart.Legends.Add("图例");
            var lg = chart.Legends[0];
            lg.Font = new Font("微软雅黑", 11);
            lg.Docking = Docking.Right;
            lg.Alignment = StringAlignment.Near;
            lg.Title = "图例";
            lg.TitleFont = new Font("微软雅黑", 12, FontStyle.Bold);
            lg.TitleAlignment = StringAlignment.Center;
            lg.BorderColor = Color.Black;
            lg.BorderWidth = 1;
            lg.BackColor = Color.LightYellow;
            lg.DockedToChartArea = area.Name;
            lg.IsDockedInsideChartArea = true;
            lg.LegendStyle = LegendStyle.Column;


            //数据序列
            chart.Series.Clear();
            Series temp = new Series("温度")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Red,
                BorderWidth = 2,
                IsValueShownAsLabel = true,
                LegendText = "温度(℃)",
                XValueType = ChartValueType.DateTime,
                YValueType = ChartValueType.Double,
                IsVisibleInLegend = true,
                ChartArea = area.Name,
                YAxisType = AxisType.Primary,
            };
            chart.Series.Add(temp);

            Series humi = new Series("湿度")
            {
                ChartType = SeriesChartType.Line,
                Color = Color.Blue,
                BorderWidth = 2,
                IsValueShownAsLabel = true,
                LegendText = "湿度(%)",
                XValueType = ChartValueType.DateTime,
                YValueType = ChartValueType.Double,
                IsVisibleInLegend = true,
                ChartArea = area.Name,
                YAxisType = AxisType.Secondary,
            };
            chart.Series.Add(humi);



        }


        /// <summary>
        /// 为指定 Chart 注册“点击图例切换曲线显示/隐藏”
        /// </summary>
        public static void EnableLegendToggle(Chart chart)
        {
            chart.MouseClick += (s, e) =>
            {
                HitTestResult hit = chart.HitTest(e.X, e.Y);
                if (hit.ChartElementType != ChartElementType.LegendItem) return;

                LegendItem item = (LegendItem)hit.Object;
                Series series = chart.Series[item.SeriesName];
                if (series == null) return;

                // 用 Tag 记录当前状态
                bool hidden = (series.Tag as bool?) ?? false;
                if (hidden)
                {
                    // 恢复
                    series.Color = Color.FromArgb(255, series.Color);
                    foreach (DataPoint p in series.Points)
                        p.Color = Color.FromArgb(255, p.Color);
                    series.Tag = false;
                }
                else
                {
                    // 隐藏：把 Alpha 设 0
                    series.Color = Color.FromArgb(0, series.Color);
                    foreach (DataPoint p in series.Points)
                        p.Color = Color.FromArgb(0, p.Color);
                    series.Tag = true;
                }
            };
        }


        /// <summary>
        /// 恢复湿度原始值
        /// </summary>
        public static void RestoreHumidity(Chart chart)
        {
            var hum = chart.Series["湿度"];
            if (hum == null || _rawHumidity.Count == 0) return;
            hum.Points.Clear();
            foreach (var p in _rawHumidity)
                hum.Points.Add(p);
        }

        
        /// <summary>
        /// 十字标线
        /// </summary>
        public static void EnableCursor(Chart chart)
        {
            var ca = chart.ChartAreas[0];
            ca.CursorX.LineColor = Color.Gray;
            ca.CursorX.LineDashStyle = ChartDashStyle.Dash;
            ca.CursorY.LineColor = Color.Gray;
            ca.CursorY.LineDashStyle = ChartDashStyle.Dash;

            chart.MouseMove += (s, e) =>
            {
                HitTestResult hit = chart.HitTest(e.X, e.Y);
                if (hit.ChartElementType == ChartElementType.DataPoint)
                {
                    var dp = hit.Object as DataPoint;
                    chart.ChartAreas[0].CursorX.SetCursorPosition(dp.XValue);
                    chart.ChartAreas[0].CursorY.SetCursorPosition(dp.YValues[0]);
                }
            };
        }

        /// <summary>
        /// 平滑/折线切换
        /// </summary>
        public static void ToggleSmooth(Chart chart)
        {
            foreach (Series s in chart.Series)
            {
                s.ChartType = s.ChartType == SeriesChartType.Line
                            ? SeriesChartType.Spline
                            : SeriesChartType.Line;
            }
        }

        /// <summary>
        /// 清空所有数据
        /// </summary>
        public static void Clear(Chart chart)
        {
            foreach (Series s in chart.Series)
                s.Points.Clear();
            _rawHumidity.Clear();
        }

        /// <summary>
        /// 保存为 PNG
        /// </summary>
        public static void SaveAsImage(Chart chart, string path)
        {
            chart.SaveImage(path, ImageFormat.Png);
        }
    }
}
