using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Models;
using aike.STHProject.Shared;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.ModbusADU
{
    /// <summary>
    /// ModbusADU CSV格式存档
    /// </summary>
    public class ModbusAduCsvProvider : IModbusAduProvider
    {
        /// <summary>
        /// 文件名
        /// </summary>
        private string FileName { get;  } = $"ModbusADU_{DateTime.Now:yyyy-MM-dd}.csv";

        /// <summary>
        /// 文件路径
        /// </summary>
        private string FilePath { get; }

        /// <summary>
        /// 初始化 CSV类型实例
        /// </summary>
        public ModbusAduCsvProvider()
        {

            FilePath = BuildFilePath();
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
        /// 批量插入数据
        /// </summary>
        /// <param name="batch"></param>
        public void InsertBatch(List<ModbusAdu> batch)
        {
            const int MAX_RETRY = 3;
            const int RETRY_DELAY_MS = 150;
            for (int i = 0; i < MAX_RETRY; i++)
            {
                try
                {
                    bool writeHeader = !File.Exists(FilePath) || new FileInfo(FilePath).Length == 0;

                    // 独占写（FileShare.Read 允许别的进程读，但不让写）
                    using (var fs = new FileStream(FilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
                    using (var sw = new StreamWriter(fs, encoding: Encoding.UTF8))
                    {
                        if (writeHeader)
                        {
                            sw.WriteLine("RecordTime,Frame");
                        }
                        foreach (var row in batch)
                        {
                            sw.WriteLine($"{row.RecordTime:yyyy-MM-dd HH:mm:ss.fff},TX:{BitConverter.ToString(row.Request.ToArray())}");
                            sw.WriteLine($"{row.RecordTime:yyyy-MM-dd HH:mm:ss.fff},RX:{BitConverter.ToString(row.Response.ToArray())}");
                        }
                        sw.Flush();
                        return;
                    }
                }
                catch (IOException) when (i < MAX_RETRY - 1)
                {

                    Thread.Sleep(RETRY_DELAY_MS);
                }
            }

        }

    }
}
