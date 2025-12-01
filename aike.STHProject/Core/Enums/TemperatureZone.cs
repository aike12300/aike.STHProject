using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Enums
{
    /// <summary>
    /// 温度区间
    /// </summary>
    public enum TemperatureZone
    {
        /// <summary>
        /// 低温度区间
        /// </summary>
        Low,
        /// <summary>
        /// 正常温度区间
        /// </summary>
        Normal,
        /// <summary>
        /// 高温度区间
        /// </summary>
        High,
        /// <summary>
        /// 报警温度区间
        /// </summary>
        Alarm,
        /// <summary>
        /// 无温度区间
        /// </summary>
        None,
    }
}
