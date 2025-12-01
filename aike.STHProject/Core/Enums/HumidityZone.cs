using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Enums
{
    /// <summary>
    /// 湿度区间
    /// </summary>
    public enum HumidityZone
    {
        /// <summary>
        /// 低湿度区间
        /// </summary>
        Low,
        /// <summary>
        /// 正常湿度区间
        /// </summary>
        Normal,
        /// <summary>
        /// 高湿度区间
        /// </summary>
        High,
        /// <summary>
        /// 报警湿度区间
        /// </summary>
        Alarm,
        /// <summary>
        /// 无湿度区间
        /// </summary>
        None,
    }
}
