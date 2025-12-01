using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    /// <summary>
    /// 日志记录接口
    /// </summary>
    public interface ILogger
    {
        /// <summary>
        /// 记录日志
        /// </summary>
        /// <param name="logItem"></param>
        void Log(LogItem logItem);

        event Action<LogItem> OnLogged;
    }

    /// <summary>
    /// 日志记录扩展方法
    /// </summary>
    public static class ILoggerExtensions
    {
        /// <summary>
        /// 调试类型日志记录
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="type"></param>
        /// <param name="message"></param>
        public static void Debug(this ILogger logger, LogType type, string message)
            => logger.Log(new LogItem() { Type = type, Level = LogLevel.Debug, Message = message });
        /// <summary>
        /// 通知类型日志记录
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="type"></param>
        /// <param name="message"></param>
        public static void Info(this ILogger logger, LogType type, string message)
            => logger.Log(new LogItem() { Type = type, Level = LogLevel.Info, Message = message });
        /// <summary>
        /// 警告类型日志记录
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="type"></param>
        /// <param name="message"></param>
        public static void Warning(this ILogger logger, LogType type, string message)
        => logger.Log(new LogItem { Type = type, Level = LogLevel.Warning, Message = message });
        /// <summary>
        /// 错误类型日志记录
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="type"></param>
        /// <param name="message"></param>
        public static void Error(this ILogger logger, LogType type, string message)
            => logger.Log(new LogItem { Type = type, Level = LogLevel.Error, Message = message });
        /// <summary>
        /// 致命类型日志记录
        /// </summary>
        /// <param name="logger"></param>
        /// <param name="type"></param>
        /// <param name="message"></param>
        public static void Fatal(this ILogger logger, LogType type, string message)
            => logger.Log(new LogItem { Type = type, Level = LogLevel.Fatal, Message = message });

    }
}
