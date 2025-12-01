using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject.Infrastructure.Winforms
{
    /// <summary>
    /// DataGridView工具类，用于显示行标题和显示样式
    /// </summary>
    public class DataGridViewHelper
    {
        /// <summary>
        /// 给DataGridView添加行号
        /// </summary>
        /// <param name="dgv">dgv控件</param>
        /// <param name="e">dgv参数</param>
        public void RowPostPaint(DataGridView dgv, DataGridViewRowPostPaintEventArgs e)
        {
            try
            {
                //添加行号 
                SolidBrush solidBrush = new SolidBrush(dgv.RowHeadersDefaultCellStyle.ForeColor);
                string lineNo = (e.RowIndex + 1).ToString();

                e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

                StringFormat sf = new StringFormat();
                sf.LineAlignment = StringAlignment.Center;
                sf.Alignment = StringAlignment.Center;

                e.Graphics.DrawString(lineNo, e.InheritedRowStyle.Font, solidBrush, new Rectangle(e.RowBounds.Location.X, e.RowBounds.Location.Y, dgv.RowHeadersWidth, dgv.RowTemplate.Height), sf);
            }
            catch (Exception ex)
            {
                throw new Exception("添加行号时发生错误，错误信息：" + ex.Message);
            }
        }

        /// <summary>
        /// 普通的样式
        /// </summary>        
        public void DgvStyle1(DataGridView dgv)
        {
            //奇数行的背景色
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(128, 255, 255);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.Blue;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 128, 255);
            //标题行字体
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft YaHei", 10.5F, FontStyle.Bold, GraphicsUnit.Point, 134);
            //默认的行样式
            dgv.RowsDefaultCellStyle.BackColor = Color.FromArgb(255, 255, 192);
            dgv.RowsDefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 128, 255);
            dgv.RowsDefaultCellStyle.SelectionForeColor = Color.Blue;
            // 设置单元格的默认字体样式
            dgv.DefaultCellStyle.Font = new Font("Microsoft YaHei", 10.5F, FontStyle.Regular, GraphicsUnit.Point, 134);//好像不起作用

            //数据网格颜色
            dgv.GridColor = Color.FromArgb(0, 0, 192);
            //列标题的宽度
            dgv.ColumnHeadersHeight = 30;

        }
        /// <summary>
        /// 凹凸样式
        /// </summary>
        /// 需要手动设置this.RowTemplate.DividerHeight = 2;    
        public void DgvStyle2(DataGridView dgv)
        {
            //奇数行的背景色
            // this.AlternatingRowsDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            //单元格边框样式
            dgv.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.Sunken;
            //列标题的边框样式
            dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dgv.ColumnHeadersDefaultCellStyle.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(128)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            dgv.ColumnHeadersHeight = 28;
            //行的边框样式
            dgv.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Sunken;
            dgv.DefaultCellStyle.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            //this.DefaultCellStyle.ForeColor = System.Drawing.Color.Black;
            //this.DefaultCellStyle.BackColor = System.Drawing.SystemColors.ButtonFace;
            dgv.RowTemplate.DividerHeight = 1;
            ////禁止当前默认的视觉样式
            dgv.EnableHeadersVisualStyles = false;

            //自动调整列宽
            // this.AutoResizeColumns();
        }
        /// <summary>
        /// 华丽的样式
        /// </summary>
        public void DgvStyle3(DataGridView dgv)
        {
            //未显示数据时的背景色
            dgv.BackgroundColor = System.Drawing.SystemColors.ButtonFace;
            //显示数据时的背景色
            dgv.RowsDefaultCellStyle.BackColor = System.Drawing.Color.Black;
            //数据网格颜色
            dgv.GridColor = System.Drawing.Color.Red;
            //列标题的边框样式
            dgv.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            //行的边框样式
            dgv.RowHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.Single;
            ////禁止当前默认的视觉样式
            dgv.EnableHeadersVisualStyles = false;
            //列标题的宽度
            dgv.ColumnHeadersHeight = 35;

            //列标题的字体颜色
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = System.Drawing.Color.Blue;
            //列标题的背景颜色
            dgv.ColumnHeadersDefaultCellStyle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            //所有数据字体的颜色
            int RowsCount = dgv.Columns.Count;
            for (int i = 0; i < RowsCount; i++)
            {
                dgv.Columns[i].DefaultCellStyle.ForeColor = System.Drawing.Color.Yellow;
            }
        }



    }
}
