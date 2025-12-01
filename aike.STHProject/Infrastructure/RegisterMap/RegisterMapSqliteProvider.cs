using aike.STHProject.Models;
using aike.STHProject.Infrastructure.Logging;
using OfficeOpenXml.FormulaParsing.Excel.Functions.DateTime;
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aike.STHProject.Core.Interface;
using aike.STHProject.Application.Services;
using aike.STHProject.Core.Enums;
using aike.STHProject.Infrastructure.DataBase;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Core.Mappers;
using aike.STHProject.Shared;

namespace aike.STHProject.Infrastructure.HistoryArchive
{
    /// <summary>
    /// RegisterMap数据存档 SQLite类型实现
    /// </summary>
    public class RegisterMapSqliteProvider : IRegisterMapProvider
    {

        private const string CREATE_TABLE_SQL = @"CREATE TABLE IF NOT EXISTS RegisterMap(
                        Id Integer Primary Key AutoIncrement, 
                        RecordTime TEXT,
                        NodePath TEXT,
                        TagName TEXT,
                        RegisterAddress INTEGER,
                        DataType TEXT,
                        RawValue REAL,
                        EngineeringValue REAL,
                        Unit TEXT,
                        Coefficient REAL
                        
                        )";


        private const string INSERT_SQL = @"INSERT OR IGNORE INTO RegisterMap(RecordTime,NodePath,TagName,RegisterAddress,DataType,RawValue,EngineeringValue,Unit,Coefficient)
                        VALUES(@RecordTime,@NodePath,@tagName,@RegisterAddress,@DataType,@RawValue,@EngineeringValue,@Unit,@Coefficient)";

        /// <summary>
        /// Sqlite实例
        /// </summary>
        private SqliteHelper SqliteDB { get; }

        /// <summary>
        /// 日志实例
        /// </summary>
        private ILogger Logger { get; }

        /// <summary>
        /// 文件名
        /// </summary>
        private string FileName { get; } = $"RegisterMap_{DateTime.Now:yyyy-MM-dd}.db";

        /// <summary>
        /// 初始化SQLite类型
        /// </summary>
        public RegisterMapSqliteProvider(ILogger logger)
        {
            SqliteDB = new SqliteHelper(BuildFilePath());
            Logger = logger;
            if (!SqliteDB.IsExistTable("RegisterMap"))
                SqliteDB.CreateTable(CREATE_TABLE_SQL);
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
        /// 数据库文件是否存在
        /// </summary>
        /// <param name="date"></param>
        /// <returns></returns>
        public static bool IsExistDatabaseFile(DateTime date)
        {
            Directory.CreateDirectory(ConfigFilePath.DBFolder);
            string fileName = $"RegisterMap_{date:yyyy-MM-dd}.db";
            string filePath = Path.Combine(ConfigFilePath.DBFolder, fileName);
            return File.Exists(filePath);
        }

        /// <summary>
        /// 插入一批RegisterMap数据
        /// </summary>
        /// <param name="batch"></param>
        public void InsertBatch(List<RegisterMap> batch)
        {

            var rows = batch.Select(r => new (string, object)[]
                {

                    ("@RecordTime",r.RecordTime.ToString("yyyy-MM-dd HH:mm:ss.fff")),
                    ("@NodePath",r.NodePath),
                    ("@tagName",r.TagName),
                    ("@RegisterAddress",r.RegisterAddress),
                    ("@DataType",r.DataType),
                    ("@RawValue",r.RawValue),
                    ("@EngineeringValue", r.EngineeringValue),
                    ("@Unit",r.Unit),
                    ("@Coefficient",r.Coefficient),

                });
            int affected = SqliteDB.TransactionBatch(INSERT_SQL, rows);
            Logger.Info(LogType.RegisterMap, $"Sqlite类型存档RegisterMap数据{affected}条。");
        }

        /// <summary>
        /// 读取分页RegisterMap数据
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="tagPattern"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public List<RegisterMap> QueryPage(DateTime start, DateTime end, string tagPattern, int pageIndex, int pageSize)
        {
            // 1. 先探库是否存在
            if (!IsExistDatabaseFile(start))
                throw new Exception($"当前日期[{start}]数据库文件不存在！");
            // 2. 库存在，再探表
            if (!SqliteDB.IsExistTable("RegisterMap"))
                throw new Exception($"当前数据库没有改数据表！");

            string sql = "SELECT * FROM RegisterMap WHERE RecordTime>=@start AND RecordTime<=@end";
            var parameters = new List<(string, object)>
                {
                    ("@start", start.ToString("yyyy-MM-dd HH:mm:ss.fff")),
                    ("@end", end.ToString("yyyy-MM-dd HH:mm:ss.fff"))
                };
            if (!string.IsNullOrEmpty(tagPattern))
            {
                sql += " AND TagName LIKE @tagPatten";
                parameters.Add(("@tagPatten", $"%{tagPattern}%"));
            }
            sql += " ORDER BY Id LIMIT @limit OFFSET @offset";
            parameters.Add(("@limit", pageSize));
            parameters.Add(("@offset", (pageIndex - 1) * pageSize));


            var table = SqliteDB.ExecuteReader(sql, parameters);
            return ConvertToObject(table);

        }

        /// <summary>
        /// SQLite 跨天查询：按天拆库，结果合并，支持分页
        /// </summary>
        public List<RegisterMap> QueryPage2(DateTime start, DateTime end, string tagPattern, int page, int pageSize)
        {
            var all = new List<RegisterMap>();

            // ① 生成日期区间
            for (var day = start.Date; day <= end.Date; day = day.AddDays(1))
            {
                if (!IsExistDatabaseFile(day)) continue;   // 当天无库，跳过

                // ② 当天库内分页查询
                var dayStart = day.Date;
                var dayEnd = day.Date.AddDays(1).AddMilliseconds(-1);
                var dayData = QueryPage(dayStart, dayEnd, tagPattern, 1, int.MaxValue); // 先拿全部 
                all.AddRange(dayData);
            }

            // ③ 内存级合并 + 最终分页
            return all.OrderBy(r => r.RecordTime)
                      .Skip((page - 1) * pageSize)
                      .Take(pageSize)
                      .ToList();
        }


        /// <summary>
        /// 转换DataTable为对象列表
        /// </summary>
        /// <param name="table"></param>
        /// <returns></returns>
        private static List<RegisterMap> ConvertToObject(DataTable table)
        {
            var result = new List<RegisterMap>();
            
            foreach (DataRow row in table.Rows)
            {
                result.Add(new RegisterMap
                {
                    SerialNumber = Convert.ToInt32(row["Id"]),
                    RecordTime = DateTime.Parse(row["RecordTime"].ToString()),
                    NodePath = row["NodePath"].ToString(),
                    TagName = row["TagName"].ToString(),
                    RegisterAddress = (ushort)Convert.ToInt32(row["RegisterAddress"]),
                    DataType = row["DataType"].ToString(),
                    RawValue = Convert.ToDouble(row["RawValue"]),
                    EngineeringValue = Convert.ToDouble(row["EngineeringValue"]),
                    Unit = row["Unit"].ToString(),
                    Coefficient = Convert.ToDouble(row["Coefficient"])
                });

            }
            return result;
        }
    }
}
