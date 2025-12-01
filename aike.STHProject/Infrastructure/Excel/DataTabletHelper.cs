using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace aike.STHProject
{
    public class DataTabletHelper
    {
        /// <summary>
        /// DataGridView转换为DataTable
        /// </summary>
        /// <param name="dataGridView"></param>
        /// <returns></returns>
        public static DataTable ConvertToDataTable(DataGridView dataGridView)
        {
            // 如果数据源已经是 DataTable，直接返回
            //if (dataGridView.DataSource is DataTable table)
            //{
            //    return table;
            //}

            DataTable dataTable = new DataTable();

            // 添加列
            foreach (DataGridViewColumn column in dataGridView.Columns)
            {
                Type colType = column.ValueType ?? typeof(string);

                if (colType.IsGenericType && colType.GetGenericTypeDefinition() == typeof(Nullable<>))
                {
                    colType = Nullable.GetUnderlyingType(colType);
                }
                dataTable.Columns.Add(column.HeaderText, colType);
                //dataTable.Columns.Add(column.Name);
            }

            // 添加行
            foreach (DataGridViewRow row in dataGridView.Rows)
            {
                DataRow dataRow = dataTable.NewRow();
                for (int col = 0; col < dataGridView.Columns.Count; col++)
                {
                    dataRow[col] = row.Cells[col].Value ?? DBNull.Value;
                }
                //foreach (DataGridViewCell cell in row.Cells)
                //{
                //    dataRow[cell.ColumnIndex] = cell.Value;
                //}
                dataTable.Rows.Add(dataRow);
            }

            return dataTable;
        }

        /// <summary>
        /// DataTable转换为List<T>集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="dataTable"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        public static List<T> ConvertToList<T>(DataTable dataTable) where T : new()
        {
            if (dataTable == null)
                throw new ArgumentNullException(nameof(dataTable));

            List<T> list = new List<T>();
            Type type = typeof(T);
            PropertyInfo[] properties = type.GetProperties();
            foreach (DataRow row in dataTable.Rows)
            {
                T obj = new T();
                foreach (PropertyInfo property in properties)
                {
                    string columnName = property.Name;
                    if (dataTable.Columns.Contains(columnName))
                    {
                        object value = row[columnName];
                        if (value != DBNull.Value)
                        {
                            property.SetValue(obj, Convert.ChangeType(value, property.PropertyType));
                        }
                    }
                }
                list.Add(obj);
            }
            return list;
        }


        /// <summary>
        /// List<T>集合转换为DataTable
        /// </summary>
        /// <typeparam name="T">泛型类型</typeparam>
        /// <param name="list">List集合</param>
        /// <returns>返回DataTable</returns>
        public static DataTable ConvertToDataTable<T>(List<T> list)
        {
            DataTable dataTable = new DataTable();
            //获取所有属性
            PropertyInfo[] properties = typeof(T).GetProperties();
            //添加列，排除复杂对象类型的属性
            foreach (PropertyInfo property in properties)
            {
                // 检查属性类型是否为简单类型（如 int, string, DateTime 等）或可空类型
                Type columnType = property.PropertyType;
                if (columnType.IsPrimitive ||// 检查是否为原始类型（如 int, double, bool 等）
                    columnType == typeof(string) ||// 检查是否为字符串类型
                    columnType == typeof(DateTime) ||// 检查是否为 DateTime 类型
                    columnType.IsGenericType &&
                    columnType.GetGenericTypeDefinition() == typeof(Nullable<>))// 检查是否为可空类型
                {
                    // 如果是可空类型，获取其底层类型（非可空类型）
                    columnType = Nullable.GetUnderlyingType(columnType) ?? columnType;
                    // 将属性名称和类型添加到 DataTable 的列中
                    dataTable.Columns.Add(property.Name, columnType);
                }

            }
            // 遍历列表中的每个对象，将其属性值添加到 DataTable 中
            foreach (var item in list)
            {
                DataRow dataRow = dataTable.NewRow();
                // 遍历每个属性
                foreach (PropertyInfo property in properties)
                {

                    // 检查 DataTable 是否包含该属性对应的列
                    if (dataTable.Columns.Contains(property.Name))
                    {
                        dataRow[property.Name] = property.GetValue(item, null) ?? DBNull.Value;
                    }
                }
                dataTable.Rows.Add(dataRow);
            }

            return dataTable;

        }



    }
}
