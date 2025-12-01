using System;
using System.Collections.Generic;
using System.Data;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Runtime.Remoting.Messaging;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.DataBase
{
    /// <summary>
    /// OLEDB数据访问类
    /// </summary>
    public class OleDbHelper
    {
        private  string ConnectionString { get; set; }

        public OleDbHelper(string filePath)
        {
            ConnectionString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filePath};mode=Share Deny None;";
            
            if (!File.Exists(filePath))
                CreateEmptyAccessDb(filePath);
                

        }


        /// <summary>
        /// 创建一个空的 Access 数据库文件。
        /// </summary>
        private  void CreateEmptyAccessDb(string filePath)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            // 用 ADOX 创建真正的空白 .accdb
            var catalog = new ADOX.Catalog();
            catalog.Create(ConnectionString);
            // 释放 COM 对象
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(catalog);

        }

        
        /// <summary>
        /// 数据表是否存在
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public bool IsTableExists(string tableName)
        {
            using (var conn = new OleDbConnection(ConnectionString))
            {
                conn.Open();
                // 返回当前数据库的所有用户表
                DataTable schema = conn.GetSchema("Tables");
                return schema.Select($"TABLE_NAME = '{tableName}'").Length > 0;
            }
        }

        /// <summary>
        /// 创建数据表（语义明确）
        /// </summary>
        /// <param name="createTableSql"></param>
        public void CreateTable(string createTableSql)
        {
            ExecuteNonQuery(createTableSql);
        }

        /// <summary>
        /// 查询并返回数据表
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="parameters"></param>
        /// <returns>返回数据表</returns>
        public DataTable GetDataTable(string commandText, OleDbParameter[] parameters = null)
        {
            using (OleDbConnection connection = new OleDbConnection(ConnectionString))
            {

                connection.Open();
                using (OleDbCommand command = new OleDbCommand(commandText, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        return dataTable;
                    }
                }

            }
        }
        /// <summary>
        /// 查询并返回数据集
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="tableName"></param>
        /// <param name="parameters"></param>
        /// <returns>返回数据集</returns>
        public DataSet GetDataSet(string commandText, string tableName = null, OleDbParameter[] parameters = null)
        {
            using (OleDbConnection connection = new OleDbConnection(ConnectionString))
            {
                connection.Open();
                using (OleDbCommand command = new OleDbCommand(commandText, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    using (OleDbDataAdapter adapter = new OleDbDataAdapter(command))
                    {
                        DataSet dataSet = new DataSet();
                        if (tableName != null)
                            adapter.Fill(dataSet, tableName);
                        adapter.Fill(dataSet);
                        return dataSet;
                    }
                }

            }
        }
        /// <summary>
        /// 增、删、改操作
        /// </summary>
        /// <param name="commandText"></param>
        /// <param name="parameters"></param>
        /// <returns>返回受影响的行</returns>
        public int ExecuteNonQuery(string commandText, OleDbParameter[] parameters = null)
        {
            using (OleDbConnection connection = new OleDbConnection(ConnectionString))
            {
                connection.Open();
                using (OleDbCommand command = new OleDbCommand(commandText, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    return command.ExecuteNonQuery();
                }

            }
        }

        /// <summary>
        /// 批量执行：INSERT、UPDATE、DELETE（事务处理）
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="batchParmeters"></param>
        /// <returns></returns>
        public int TransactionBatch(string sql, IEnumerable<IEnumerable<(string name, object value)>> batchParmeters)
        {
            using (var connection = new OleDbConnection(ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                    try
                    {
                        int totalRows = 0;
                        foreach (var rowParameters in batchParmeters)
                        {
                            using (var command = new OleDbCommand(sql, connection, transaction))
                            {
                                foreach (var (name, value) in rowParameters)
                                {
                                    // ① 日期字段特殊处理
                                    if (name == "@RecordTime")
                                    {
                                        command.Parameters.Add("@RecordTime", OleDbType.Date).Value = value;
                                        continue;
                                    }
                                    // ② 其他字段
                                    command.Parameters.AddWithValue(name, value ?? DBNull.Value);
                                }

                                totalRows += command.ExecuteNonQuery();

                            }

                        }
                        transaction.Commit();
                        return totalRows;
                    }
                    catch (Exception)
                    {
                        transaction.Rollback();
                        throw;

                    }

            }
        }

        /// <summary>
        /// 查询并返回单行单列
        /// </summary>
        /// <param name="query"></param>
        /// <param name="parameters"></param>
        /// <returns>返回单行单列</returns>
        public object ExecuteScalar(string query, OleDbParameter[] parameters = null)
        {
            using (OleDbConnection connection = new OleDbConnection(ConnectionString))
            {
                connection.Open();
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    return command.ExecuteScalar();
                }

            }
        }
        /// <summary>
        /// 查询并返回单行单列
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="query"></param>
        /// <param name="parameters"></param>
        /// <returns>返回单行单列</returns>
        public T ExecuteScalar<T>(string query, OleDbParameter[] parameters = null)
        {
            using (OleDbConnection connection = new OleDbConnection(ConnectionString))
            {
                connection.Open();
                using (OleDbCommand command = new OleDbCommand(query, connection))
                {
                    if (parameters != null)
                    {
                        command.Parameters.AddRange(parameters);
                    }
                    object result = command.ExecuteScalar();
                    return (T)Convert.ChangeType(result, typeof(T));
                }

            }
        }
        /// <summary>
        /// 查询并返回结果集
        /// </summary>
        /// <param name="query"></param>
        /// <param name="parameters"></param>
        /// <returns>返回结果集</returns>
        public OleDbDataReader ExecuteReader(string query, OleDbParameter[] parameters = null)
        {
            OleDbConnection connection = new OleDbConnection(ConnectionString);
            connection.Open();
            OleDbCommand command = new OleDbCommand(query, connection);

            if (parameters != null)
            { command.Parameters.AddRange(parameters); }
            return command.ExecuteReader(CommandBehavior.CloseConnection);


        }





    }











}
