using aike.STHProject.Core.Mappers;
using aike.STHProject.Shared;
using OfficeOpenXml;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using OfficeOpenXml.FormulaParsing.ExpressionGraph;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject.Infrastructure.Excel
{
    /// <summary>
    /// EPPlus文件操作帮助类
    /// </summary>
    public class EPPlusHelper
    {
        /// <summary>
        /// 输出为 Excel 文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public static ResultHelper<bool> ExportToExcel(string filePath, DataGridView data)
        {
            if (data == null)
                return ResultHelper<bool>.Error("没有可导出的数据！");

            var table = DataTabletHelper.ConvertToDataTable(data);
            return ExportToExcel(filePath, table);
        }
        /// <summary>
        /// 输出为 Excel 文件
        /// </summary>
        /// <param name="filePath"></param>
        /// <param name="table"></param>
        /// <returns></returns>
        public static ResultHelper<bool> ExportToExcel(string filePath, DataTable table)
        {
            if (table == null || table.Rows.Count == 0)
                return ResultHelper<bool>.Error("没有可导出的数据！");

            var fileInfo = new System.IO.FileInfo(filePath);
            var package = new ExcelPackage(fileInfo);
            var worksheet = package.Workbook.Worksheets.Add("HistoryData");

            //// 添加列标题
            //for (int col = 0; col < table.Columns.Count; col++)
            //{
            //    worksheet.Cells[1, col + 1].Value = table.Columns[col].ColumnName;
            //}
            //// 添加数据行
            //for (int row = 0; row < table.Rows.Count; row++)
            //{
            //    for (int col = 0; col < table.Columns.Count; col++)
            //    {
            //        worksheet.Cells[row + 2, col + 1].Value = table.Rows[row][col];
            //    }
            //}
            worksheet.Cells["A1"].LoadFromDataTable(table, PrintHeaders: true);

            worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();
            worksheet.Row(1).Style.Font.Bold = true;

            var timeColumn = table.Columns.Contains("采集时间") ? table.Columns["采集时间"].Ordinal + 1 : -1;
            worksheet.Column(timeColumn).Style.Numberformat.Format = "yyyy-mm-dd hh:mm:ss.000";
            worksheet.Column(timeColumn).AutoFit();

            package.Save();
            return ResultHelper<bool>.OK(true, "导出成功！");
        }

        /// <summary>
        /// 加载 Excel 文件，返回寄存器映射列表
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static List<RegisterMap> LoadRegisterMap(string filePath)
        {
            //var list = new List<RegisterMap>();
            //using (var package = new OfficeOpenXml.ExcelPackage(new System.IO.FileInfo(filePath)))
            //{
            //    var worksheet = package.Workbook.Worksheets[1];
            //    int rowCount = worksheet.Dimension.Rows;
            //    int colCount = worksheet.Dimension.Columns;
            //    for (int row = 2; row <= rowCount; row++)
            //    {
            //        int column = 1;
            //        var registerMap = new RegisterMap
            //        {
            //            SerialNumber = worksheet.Cells[row, column++].Text,
            //            NodePath = worksheet.Cells[row, column++].Text,
            //            TagName = worksheet.Cells[row, column++].Text,
            //            RegisterAddress = ushort.Parse(worksheet.Cells[row, column++].Text),
            //            DataType = worksheet.Cells[row, column++].Text,
            //            RawValue = worksheet.Cells[row, column++].Text,
            //            EngineeringValue = worksheet.Cells[row, column++].Text,
            //            Unit = worksheet.Cells[row, column++].Text,
            //            Coefficient = double.Parse(worksheet.Cells[row, column++].Text),
            //            ReadOnly = Convert.ToBoolean(worksheet.Cells[row, column++].Value)
            //        };
            //        list.Add(registerMap);
            //    }
            //}
            //return list;

            return ConvertToObject(ImportFromExcel(filePath));

        }

        /// <summary>
        /// 导入 Excel 文件，返回数据表
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static DataTable ImportFromExcel(string filePath)
        {
            using (var package = new OfficeOpenXml.ExcelPackage(new System.IO.FileInfo(filePath)))
            {
                var worksheet = package.Workbook.Worksheets[1];
                if (worksheet == null) return null;

                var range = worksheet.Cells[worksheet.Dimension.Address];

                return range.ToDataTable(firstRowIsHeader: true);

            }
        }
        /// <summary>
        /// 数据表转换为对象列表
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        private static List<RegisterMap> ConvertToObject(DataTable table)
        {
            var list = new List<RegisterMap>();

            foreach (DataRow row in table.Rows)
            {
                var registerMap = new RegisterMap()
                {
                    SerialNumber = Convert.ToInt32(row["序号"]),
                    NodePath = row["节点路径"].ToString(),
                    TagName = row["标签名"].ToString(),
                    RegisterAddress = (ushort)Convert.ToInt32(row["寄存器地址"]),
                    DataType = row["类型"].ToString(),
                    RawValue = row["数值"],
                    EngineeringValue = row["工程值"],
                    Unit = row["单位"].ToString(),
                    Coefficient = Convert.ToDouble(row["系数"]),
                    ReadOnly = Convert.ToBoolean(row["只读"])
                };
                list.Add(registerMap);
            }

            return list;
        }

    }

    /// <summary>
    /// EPPlus 扩展方法
    /// </summary>
    public static class EPPlusExtensions
    {
        /// <summary>
        /// ExcelRange → DataTable（首行当列名）
        /// </summary>
        public static DataTable ToDataTable(this ExcelRange range, bool firstRowIsHeader = true)
        {
            if (range == null) return null;

            var table = new DataTable();
            int startRow = range.Start.Row;
            int startCol = range.Start.Column;
            int endRow = range.End.Row;
            int endCol = range.End.Column;

            // ① 列头
            for (int col = startCol; col <= endCol; col++)
            {
                string colName = firstRowIsHeader
                    ? range[startRow, col].Text
                    : $"Column{col}";
                table.Columns.Add(colName);
            }

            // ② 数据行
            int dataStartRow = firstRowIsHeader ? startRow + 1 : startRow;
            for (int row = dataStartRow; row <= endRow; row++)
            {
                var dr = table.NewRow();
                for (int col = startCol; col <= endCol; col++)
                    dr[col - startCol] = range[row, col].Value;
                table.Rows.Add(dr);
            }
            return table;
        }
    }
}
