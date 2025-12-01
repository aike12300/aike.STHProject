using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.Logging
{
    /// <summary>
    /// 多格式日志记录
    /// </summary>
    public class Logger : ILogger
    {
        private LoggerTxtProvider TxtLogger { get; set; }
        private LoggerCsvProvider CsvLogger { get; set; }
        private LoggerAccessProvider AccessLogger { get; set; }

        /// <summary>
        /// 初始化
        /// </summary>
        public Logger(LoggerTxtProvider txtLogger, LoggerCsvProvider csvLogger, LoggerAccessProvider accessLogger)
        {
            TxtLogger = txtLogger;
            CsvLogger = csvLogger;
            AccessLogger = accessLogger;
        }

        /// <summary>
        /// 记录日志事件
        /// </summary>
        public event Action<LogItem> OnLogged;

        /// <summary>
        /// 记录日志
        /// </summary>
        /// <param name="logItem"></param>
        public void Log(LogItem logItem)
        {
            
            Console.WriteLine(logItem.ToLineTab());

            if (!ShouldLog(LogFilePath.Level, logItem.Level)) return;

            TxtLogger.Log(logItem);
            CsvLogger.Log(logItem);
            AccessLogger.Log(logItem);

            OnLogged?.Invoke(logItem);
        }

        /// <summary>
        /// 允许记录日志，设置最低配置级别，当前日志级别大于配置级别才记录日志，即返回TRUE
        /// </summary>
        /// <param name="configuredLevel"></param>
        /// <param name="targetLevel"></param>
        /// <returns></returns>
        private bool ShouldLog(string configuredLevel, LogLevel targetLevel)
        {
            Enum.TryParse(configuredLevel, true, out LogLevel minLevel);
            return targetLevel >= minLevel;
        }
    }
}
