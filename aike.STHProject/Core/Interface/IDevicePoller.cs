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
    /// 轮询宿主服务接口
    /// </summary>
    public interface IDevicePoller
    {
        /// <summary>
        /// 启动轮询服务
        /// </summary>
        void StartAsync();

        /// <summary>
        /// 停止轮询服务
        /// </summary>
        /// <returns></returns>
        Task StopAsync();

        /// <summary>
        /// 轮询器运行状态
        /// </summary>
        bool IsPollering { get; }

        /// <summary>
        /// 生命周期
        /// </summary>
        PollerLifePhase LifePhase { get; }

        /// <summary>
        /// 统计信息事件
        /// </summary>
        event Action<PollerStatatics> PollerStataticsUpdated;

        /// <summary>
        /// 获取轮询统计信息
        /// </summary>
        /// <returns></returns>
        PollerStatatics GetStatatics();

        /// <summary>
        /// 重启轮询服务
        /// </summary>
        /// <returns></returns>
        Task RestartAsync();

        
    }
}
