using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.DataBase;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Shared;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.ModbusADU
{
    /// <summary>
    /// ModbusADU存档 Sqlite格式存档
    /// </summary>
    public class ModbusAduSqliteProvider : IModbusAduProvider
    {
        /// <summary>
        /// 初始化Sqlite类型
        /// </summary>
        public ModbusAduSqliteProvider(ILogger logger)
        {
            SqliteHelper = new SqliteHelper(BuildFilePath());

            if (!SqliteHelper.IsExistTable("ModbusADU"))
                SqliteHelper.CreateTable(CREATE_TABLE_SQL);
            Logger = logger;
        }

        private const string CREATE_TABLE_SQL = @"CREATE TABLE IF NOT EXISTS ModbusADU(
                        Id Integer Primary Key AutoIncrement,
                        RecordTime TEXT,
                        Direction TEXT,
                        FrameData Text
                        
                        )";
        private const string INSERT_SQL = @"INSERT OR IGNORE INTO ModbusADU(RecordTime,Direction,FrameData)
                        VALUES(@RecordTime,@Direction,@FrameData)";
        private string FileName { get; } = $"ModbusADU_{DateTime.Now:yyyy-MM-dd}.db";

        /// <summary>
        /// Sqlite实例
        /// </summary>
        private SqliteHelper SqliteHelper { get; }

        ILogger Logger { get; }

        /// <summary>
        /// 创建数据库文件路径
        /// </summary>
        /// <returns></returns>
        public string BuildFilePath()
        {
            Directory.CreateDirectory(ConfigFilePath.DBFolder);
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFilePath.DBFolder, FileName);
        }

        /// <summary>
        /// 插入一批数据
        /// </summary>
        /// <param name="batch"></param>
        public void InsertBatch(List<ModbusAdu> batch)
        {
            var rows = batch.SelectMany(r =>
            {

                return new[]
                {
                    //请求行
                    new (string, object)[]
                    {
                        ("@RecordTime",r.RecordTime.ToString("yyyy-MM-dd HH:mm:ss.fff")),
                        ("@Direction","Request"),
                        ("@FrameData",BitConverter.ToString( r.Request.ToArray()).Replace('-',' ')),

                    },
                    //响应行
                    new (string, object)[]
                    {
                        ("@RecordTime",r.RecordTime.ToString("yyyy-MM-dd HH:mm:ss.fff")),
                        ("@Direction","Response"),
                        ("@FrameData",BitConverter.ToString( r.Response.ToArray()).Replace('-',' ')),

                    }
                };


            });
            int affected = SqliteHelper.TransactionBatch(INSERT_SQL, rows);
            Logger.Info(LogType.HistoryData, $"Sqlite类型存档ModbusADU数据{affected}条。");
        }
    }
}
