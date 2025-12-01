using aike.STHProject.Infrastructure.DataBase;
using aike.STHProject.Infrastructure.Excel;
using aike.STHProject.Infrastructure.Winforms;
using aike.STHProject.Application.Services;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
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
    public partial class FrmRegisterMap : Form
    {
        public FrmRegisterMap(IRegisterMapArchive archive)
        {
            Archive = archive;
            InitializeComponent();
            this.dtpStartTime.Value = this.dtpStartTime.Value.AddHours(-8);
            this.dgvHistoryData.Columns["RecordTime"].DefaultCellStyle.Format = "yyyy-MM-dd HH:mm:ss.fff";
            SetDataGridView(dgvHistoryData);
        }

        private IRegisterMapArchive Archive { get; set; }

        private void btnQueryHistoryData_Click(object sender, EventArgs e)
        {

            string tagName = txtTagName.Text.Trim();
            int pageIndex = (int)nudPageIndex.Value;
            int pageSize = (int)nudPageSize.Value;

            var result = Archive.QueryPage(dtpStartTime.Value, dtpEndTime.Value, tagName, pageIndex, pageSize);
            if (!result.IsSuccess)
            {
                MessageHelper.Information(result.Message, "查询历史数据!");
                return;
            }
            dgvHistoryData.DataSource = result.Data;
        }

        /// <summary>
        /// 设置DGV显示样式及行号
        /// </summary>
        private void SetDataGridView(DataGridView dataGridView)
        {
            dataGridView.AutoGenerateColumns = false;
            dataGridView.RowPostPaint += (sender, e) => new DataGridViewHelper().RowPostPaint(dataGridView, e);
            new DataGridViewHelper().DgvStyle1(dataGridView);
        }

        private void nudPageIndex_ValueChanged(object sender, EventArgs e)
        {
            btnQueryHistoryData.PerformClick();
        }

        private void nudPageSize_ValueChanged(object sender, EventArgs e)
        {
            btnQueryHistoryData.PerformClick();
        }

        private void btnExportHistoryData_Click(object sender, EventArgs e)
        {
            if (dgvHistoryData.Rows.Count == 0)
            {
                MessageHelper.Information("没有可导出的数据!", "导出历史数据");
                return;
            }

            string filePath = FileDialogHelper.SaveExcelFile("历史数据");
            if (string.IsNullOrEmpty(filePath))
                return;

            var result = EPPlusHelper.ExportToExcel(filePath, dgvHistoryData);
            if (!result.IsSuccess)
                MessageHelper.Warning(message: result.Message, title: "导出历史数据!");

        }
    }
}
