using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Enums
{
    /// <summary>
    /// 日志级别枚举，用于区分不同的日志严重性。
    /// </summary>
    public enum LogLevel
    {
        Debug,//最吵：什么都记录
        Info,
        Warning,
        Error,
        Fatal,//最静：只有严重错误才记录
    }
}
