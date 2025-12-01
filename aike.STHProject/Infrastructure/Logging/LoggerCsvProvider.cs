using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Shared;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.Logging
{
    /// <summary>
    /// CSV文件日志
    /// </summary>
    public class LoggerCsvProvider
    {

        private static int Capacity { get; } = 5000;
        private static BlockingCollection<string> CsvProduce { get; } = new BlockingCollection<string>(5000);

        private Task CsvConsumer { get; } = Task.Run(ConsumeCSV);

        /// <summary>
        /// 记录日志
        /// </summary>
        /// <param name="logItem"></param>
        public void Log(LogItem logItem)
        {
            CsvProduce.Add(logItem.ToLineComma());
        }

        /// <summary>
        /// 消费者-写文本文件到磁盘
        /// </summary>
        private static void ConsumeCSV()
        {
            string filePath = LogFilePath.CsvLogFilePath;

            string csvHeader = "Time,Type,Level,Message";
            // 文件不存在或长度为 0 才写表头
            if (!File.Exists(filePath) || new FileInfo(filePath).Length == 0)
                File.AppendAllText(filePath, csvHeader + Environment.NewLine, Encoding.UTF8);

            foreach (var line in CsvProduce.GetConsumingEnumerable())
            {

                try
                {
                    File.AppendAllText(filePath, line + Environment.NewLine, Encoding.UTF8);

                    //using (var fileStream = new FileStream(filePath, FileMode.Append, FileAccess.Write, FileShare.ReadWrite, bufferSize: 4096, useAsync: false))
                    //using (var streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
                    //    streamWriter.WriteLine(line);

                }
                catch (IOException)
                {


                }


            }
        }

    }
}
