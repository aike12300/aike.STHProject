using aike.STHProject.Core.Enums;
using System;

namespace aike.STHProject.Core.Models
{
    /// <summary>
    /// 日志记录项
    /// </summary>
    public class LogItem
    {
        public LogType Type { get; set; }
        public LogLevel Level { get; set; }
        public string Message { get; set; }

        public string ToLineTab()
        {
            return $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff}]\t[{Type}]\t[{Level}]\t{Message}";
        }

        public string ToLineComma()
        {
            return $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff},{Type},{Level},{Message}";
        }
    }
}