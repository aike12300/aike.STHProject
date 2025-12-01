using Microsoft.Data.Sqlite;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.DataBase
{
    /// <summary>
    /// Sqlite数据库操作辅助类
    /// </summary>
    public class SqliteHelper
    {
        private string ConnectionString { get; set; }


        /// <summary>
        /// 初始化Sqlite实例
        /// </summary>
        /// <param name="date"></param>
        public SqliteHelper(string filePath)
        {
            ConnectionString = $"Data Source={filePath};Mode=ReadWriteCreate;Pooling=true;Cache=Shared";
            //
            // Data Source={filePath}  告诉驱动“我要连这个文件”
            // Mode=ReadWriteCreate  若文件不存在，则自动创建空库
            // Cache=Shared  可选性能优化


        }


        /// <summary>
        /// 数据表是否存在
        /// </summary>
        /// <param name="tableName"></param>
        /// <returns></returns>
        public bool IsExistTable(string tableName)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (var cmd = connection.CreateCommand())
                {
                    cmd.CommandText = "SELECT count(*) FROM sqlite_master WHERE type='table' AND name=@tableName;";
                    cmd.Parameters.AddWithValue("@tableName", tableName);
                    return (long)cmd.ExecuteScalar() > 0;
                }
            }


        }

        /// <summary>
        /// 通用执行：INSERT、UPDATE、DELETE
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public int ExcuteNonQuery(string sql, params object[] parameters)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    return command.ExecuteNonQuery();
                }

            }

        }

        /// <summary>
        /// 通用执行：INSERT、UPDATE、DELETE
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parmeters"></param>
        /// <returns></returns>
        public int ExcuteNonQuery(string sql, IEnumerable<(string name, object value)> parmeters = null)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parmeters != null)
                        foreach (var (n, v) in parmeters)
                            command.Parameters.AddWithValue(n, v ?? DBNull.Value);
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
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (var transaction = connection.BeginTransaction())
                    try
                    {
                        int totalRows = 0;
                        foreach (var rowParameters in batchParmeters)
                        {
                            using (var command = connection.CreateCommand())
                            {
                                command.CommandText = sql;
                                command.Transaction = transaction;

                                foreach (var (name, value) in rowParameters)
                                    command.Parameters.AddWithValue(name, value ?? DBNull.Value);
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

        public async Task<int> TransactionBatchAsync(string sql, IEnumerable<IEnumerable<(string name, object value)>> batchParameters, CancellationToken token = default)
        {
            // 用连接池 + 异步打开
            using (var connection = new SqliteConnection(ConnectionString))
            {
                await connection.OpenAsync(token);

                using (var transaction = connection.BeginTransaction())
                {
                    try
                    {
                        int totalRows = 0;
                        foreach (var rowParams in batchParameters)
                        {
                            using (var cmd = connection.CreateCommand())
                            {
                                cmd.Transaction = transaction;
                                cmd.CommandText = sql;

                                foreach (var (name, value) in rowParams)
                                    cmd.Parameters.AddWithValue(name, value ?? DBNull.Value);

                                // 真正异步 IO
                                totalRows += await cmd.ExecuteNonQueryAsync(token);
                            }
                        }

                        transaction.Commit();
                        return totalRows;
                    }
                    catch
                    {
                        transaction.Rollback();
                        throw;
                    }
                }
            }
        }

        /// <summary>
        /// 读取数据，返回DataTable
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parmeters"></param>
        /// <returns></returns>
        public DataTable ExecuteReader(string sql, IEnumerable<(string name, object value)> parmeters = null)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parmeters != null)
                        foreach (var (n, v) in parmeters)
                            command.Parameters.AddWithValue(n, v ?? DBNull.Value);
                    using (var reader = command.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        return dataTable;
                    }
                }
            }
        }

        /// <summary>
        /// 读取数据，返回对象集合
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="mapFunc"></param>
        /// <param name="parmeters"></param>
        /// <returns></returns>
        public List<T> ExecuteReader<T>(string sql, Func<IDataRecord, T> mapFunc, IEnumerable<(string name, object value)> parmeters = null)
        {//Func<SqliteDataReader, T> mapper
            var result = new List<T>();
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parmeters != null)
                        foreach (var (n, v) in parmeters)
                            command.Parameters.AddWithValue(n, v ?? DBNull.Value);
                    using (var reader = command.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            result.Add(mapFunc(reader));
                        }
                    }
                }
            }
            return result;
        }
        /// <summary>
        /// 读取数据，返回DataTable
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parameters"></param>
        /// <returns></returns>
        public DataTable ExecuteReader(string sql, params object[] parameters)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parameters != null)
                        command.Parameters.AddRange(parameters);
                    using (var reader = command.ExecuteReader())
                    {
                        var dataTable = new DataTable();
                        dataTable.Load(reader);
                        return dataTable;
                    }
                }
            }
        }
        /// <summary>
        /// 查询单个值
        /// </summary>
        /// <param name="sql"></param>
        /// <param name="parmeters"></param>
        /// <returns></returns>
        public object ExecuteScalar(string sql, IEnumerable<(string name, object value)> parmeters = null)
        {
            using (var connection = new SqliteConnection(ConnectionString))
            {
                connection.Open();
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = sql;
                    if (parmeters != null)
                        foreach (var (n, v) in parmeters)
                            command.Parameters.AddWithValue(n, v ?? DBNull.Value);
                    return command.ExecuteScalar();
                }
            }
        }
        /// <summary>
        /// 查询单个值，返回指定类型
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="sql"></param>
        /// <param name="parmeters"></param>
        /// <returns></returns>
        public T ExecuteScalar<T>(string sql, IEnumerable<(string name, object value)> parmeters = null)
        {
            var result = ExecuteScalar(sql, parmeters);
            if (result == null || result == DBNull.Value)
                return default(T);
            return (T)Convert.ChangeType(result, typeof(T));
        }

        /// <summary>
        /// 创建数据表（语义化方法）
        /// </summary>
        /// <param name="createTableSql"></param>
        public void CreateTable(string createTableSql)
        {
            ExcuteNonQuery(createTableSql);
        }


    }
}
