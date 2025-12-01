using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Shared;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.Logging
{
    /// <summary>
    /// 文本文件日志
    /// </summary>
    public class LoggerTxtProvider 
    {
        /// <summary>
        /// 文件路径
        /// </summary>
        private static string FilePath { get; set; } = LogFilePath.TxtLogFilePath;
        /// <summary>
        /// 队列
        /// </summary>
        private static BlockingCollection<string> TexProduce { get; set; } = new BlockingCollection<string>();

        private readonly Task _txtConsumer = Task.Run(ConsumeLogText);



        /// <summary>
        /// 生产者-写到文本文件队列
        /// </summary>
        /// <param name="logItem"></param>
        public void Log(LogItem logItem)
        {
            TexProduce.Add(logItem.ToLineTab());
        }
        /// <summary>
        /// 消费者-写所有日志到磁盘
        /// </summary>
        private static void ConsumeLogText()
        {

            string csvHeader = "Time\tType\tLevel\tMessage";
            // 文件不存在或长度为 0 才写表头
            if (!File.Exists(FilePath) || new FileInfo(FilePath).Length == 0)
                File.AppendAllText(FilePath, csvHeader + Environment.NewLine, Encoding.UTF8);

            foreach (var line in TexProduce.GetConsumingEnumerable())
            {
                try
                {
                    FileSizeCheck();

                    File.AppendAllText(FilePath, line + Environment.NewLine);

                }
                catch
                {
                    // 写失败就吞掉，防止程序崩
                }
            }
        }

        /// <summary>
        /// 文件大小检查
        /// </summary>
        private static void FileSizeCheck()
        {
            int fileNumber = 1;
            while (File.Exists(FilePath) && new FileInfo(FilePath).Length > LogFilePath.TxtLogFileSize * 1024 * 1024)
            {
                FilePath = Path.Combine(LogFilePath.LogFileDirectory, $"AppLog_{DateTime.Now:yyyyMMdd}_{fileNumber:000}.log");
                fileNumber++;
            }

        }






    }
}
