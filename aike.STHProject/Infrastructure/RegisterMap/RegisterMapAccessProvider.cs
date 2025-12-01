using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Mappers;
using aike.STHProject.Infrastructure.DataBase;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Models;
using aike.STHProject.Shared;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.HistoryArchive
{
    /// <summary>
    /// RegisterMap数据存档 ACCESS类型实现
    /// </summary>
    public class RegisterMapAccessProvider : IRegisterMapProvider
    {
        private const string CREATE_TABLE_SQL = @"CREATE TABLE RegisterMap(
                        Id AUTOINCREMENT PRIMARY KEY,
                        RecordTime DATETIME,
                        NodePath TEXT,
                        TagName TEXT,
                        RegisterAddress INTEGER,
                        DataType TEXT,
                        RawValue DOUBLE,
                        EngineeringValue DOUBLE,
                        Unit TEXT,
                        Coefficient DOUBLE,
                        CONSTRAINT UK_TimeTag UNIQUE(RecordTime,TagName)
                        )";

        private const string INSERT_SQL = @"INSERT INTO RegisterMap(RecordTime,NodePath,TagName,RegisterAddress,DataType,RawValue,EngineeringValue,Unit,Coefficient)
                        VALUES(@RecordTime,@NodePath,@tagName,@RegisterAddress,@DataType,@RawValue,@EngineeringValue,@Unit,@Coefficient)";

        /// <summary>
        /// 文件名
        /// </summary>
        private string FileName { get; } = $"RegisterMap_{DateTime.Now:yyyy-MM-dd}.accdb";

        /// <summary>
        /// Access数据库实例
        /// </summary>
        private  OleDbHelper AccessDB { get;  }

        /// <summary>
        /// 日志实例
        /// </summary>
        private ILogger Logger { get;  }
        
        /// <summary>
        /// 初始化ACCESS类型
        /// </summary>
        public RegisterMapAccessProvider(ILogger logger)
        {
            Logger = logger;

            AccessDB = new OleDbHelper(BuildFilePath());

            if (!AccessDB.IsTableExists("RegisterMap"))
                AccessDB.CreateTable(CREATE_TABLE_SQL);
            
        }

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
        /// 批量写入RegisterMap数据
        /// </summary>
        /// <param name="day"></param>
        /// <param name="batch"></param>
        public void InsertBatch(List<RegisterMap> batch)
        {
            var rows = batch.Select(r => new (string, object)[]
                {
                    ("@RecordTime",r.RecordTime),
                    ("@NodePath",r.NodePath),
                    ("@tagName",r.TagName),
                    ("@RegisterAddress",r.RegisterAddress),
                    ("@DataType",r.DataType),
                    ("@RawValue",Convert.ToDouble( r.RawValue)),
                    ("@EngineeringValue",Convert.ToDouble( r.EngineeringValue)),
                    ("@Unit",r.Unit),
                    ("@Coefficient",Convert.ToDouble(r.Coefficient)),
                });
            try
            {
                int affected = AccessDB.TransactionBatch(INSERT_SQL, rows);
                Logger.Info(LogType.RegisterMap, $"ACCESS类型存档RegisterMap数据{affected}条。");
            }
            catch (Exception)
            {

                
            }
            
            
        }

        /// <summary>
        /// 按页读取RegisterMap数据
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="tagPattern"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public List<RegisterMap> QueryPage(DateTime start, DateTime end, string tagPattern, int page, int pageSize)
        {
            throw new NotImplementedException();
        }
    }
}
