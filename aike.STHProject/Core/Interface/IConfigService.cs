using aike.STHProject.Core.Models;
using aike.STHProject.Models;
using aike.STHProject.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    /// <summary>
    /// 配置文件服务接口
    /// </summary>
    public interface IConfigService
    {
        
        /// <summary>
        /// 保存配置文件
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        ResultHelper<bool> SaveConfig(RootConfig config);
        /// <summary>
        /// 加载配置文件，若失败则创建默认配置并保存
        /// </summary>
        /// <returns></returns>
        ResultHelper<RootConfig> LoadOrCreateDefaultConfig();
    }
}
