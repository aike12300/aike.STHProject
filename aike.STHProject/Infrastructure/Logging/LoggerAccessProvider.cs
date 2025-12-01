using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.DataBase;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Shared;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Data.OleDb;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace aike.STHProject.Infrastructure.Logging
{
    /// <summary>
    /// Access数据库日志
    /// </summary>
    public class LoggerAccessProvider
    {
        /// <summary>
        /// Access数据库
        /// </summary>
        private static OleDbHelper OleDb { get; set; }

        private static BlockingCollection<LogItem> AccessProduce { get;  } = new BlockingCollection<LogItem>();

        static readonly Task _accConsumer = Task.Run(ConsumeLogAccess);

        

        /// <summary>
        /// 初始化数据库
        /// </summary>
        /// <param name="options"></param>
        public LoggerAccessProvider()
        {
            //如果数据库文件不存在，创建一个新的空数据库
            if (!File.Exists(LogFilePath.AccessLogFilePath))
                CreateEmptyAccessDb(LogFilePath.AccessLogFilePath);

            OleDb = new OleDbHelper(LogFilePath.AccessLogFilePath);

            CreateTableNotExists();
        }


        /// <summary>
        /// 创建一个空的 Access 数据库文件。
        /// </summary>
        /// <param name="filePath"></param>
        private static void CreateEmptyAccessDb(string filePath)
        {
            // 用 ADOX 创建真正的空白 .accdb
            var catalog = new ADOX.Catalog();
            string connectString = $@"Provider=Microsoft.ACE.OLEDB.12.0;Data Source={filePath};mode=Share Deny None";
            catalog.Create(connectString);
            // 释放 COM 对象
            System.Runtime.InteropServices.Marshal.FinalReleaseComObject(catalog);
        }
        /// <summary>
        /// 创建数据表
        /// </summary>
        private static void CreateTableNotExists()
        {

            const string createSql = @"
                create table _Log(
                ID AUTOINCREMENT PRIMARY KEY,
                LogTime DATETIME,
                LogTimeText TEXT(30),
                LogType TEXT(50),
                LogLevel TEXT(20),
                Message MEMO,
                ThreadID Text(10),
                MethodName Text(50)
                )";
            try
            {
                OleDb.ExecuteNonQuery(createSql);
            }
            catch (Exception)
            {

                /* 如果表已经存在，会抛异常，这里忽略 */
            }
        }


        /// <summary>
        /// 写到Access数据库（队列）
        /// </summary>
        /// <param name="logItem"></param>
        public void Log(LogItem logItem)
        {

            AccessProduce.Add(logItem);
        }


        /// <summary>
        /// 消费者-数据库
        /// </summary>
        private static void ConsumeLogAccess()
        {
            foreach (var item in AccessProduce.GetConsumingEnumerable())
            {
                WriteToAccess(item);
            }
        }
        /// <summary>
        /// 写Access数据库
        /// </summary>
        /// <param name="logItem"></param>
        public static void WriteToAccess(LogItem logItem)
        {
            try
            {
                string insertSql = "insert into _Log(LogTime,LogTimeText, LogType, LogLevel, Message, ThreadID, MethodName) " +
                    "values(@LogTime, @LogType,@LogTimeText, @LogLevel, @Message, @ThreadID, @MethodName)";
                var parameters = new OleDbParameter[]
                {
                    new OleDbParameter("@LogTime", OleDbType.Date){ Value=DateTime.Now},
                    new OleDbParameter("@LogTimeText", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff")),
                    new OleDbParameter("@LogType", logItem.Type.ToString()),
                    new OleDbParameter("@LogLevel", logItem.Level.ToString()),
                    new OleDbParameter("@Message", logItem.Message),
                    new OleDbParameter("@ThreadID", System.Threading.Thread.CurrentThread.ManagedThreadId.ToString()),
                    new OleDbParameter("@MethodName", new System.Diagnostics.StackFrame(2).GetMethod().Name)
                };
                OleDb.ExecuteNonQuery(insertSql, parameters);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"写入Access日志失败：{ex.Message}");
            }
        }

    }
}
