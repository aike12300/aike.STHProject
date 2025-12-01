using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Enums
{
    /// <summary>
    /// 设备状态
    /// </summary>
    public enum DeviceState
    {
        /// <summary>
        /// 空闲状态
        /// </summary>
        Idle,
        /// <summary>
        /// 启动状态
        /// </summary>
        Starting,
        /// <summary>
        /// 运行状态
        /// </summary>
        Running,
        /// <summary>
        /// 故障状态
        /// </summary>
        Fault,
        /// <summary>
        /// 停止状态
        /// </summary>
        Stopped,
    }
}
