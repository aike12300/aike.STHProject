using aike.STHProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aike.STHProject.Core.Interface;
using aike.STHProject.Shared;

namespace aike.STHProject.Application.Services
{
    /// <summary>
    /// 配置文件服务
    /// </summary>
    public static class ConfigService
    {
        public static IConfigService ConfigInstance { get; set; }

        /// <summary>
        /// 配置文件服务实例
        /// </summary>
        //private static IConfigService Service => new JsonConfigProvider();

        //private static IConfigService Service => new IniConfig();

        //private static IConfigService Service => new XmlConfig();

        /// <summary>
        /// 根配置文件
        /// </summary>
        private static Lazy<RootConfig> Config { get; set; } = new Lazy<RootConfig>(() => ConfigInstance.LoadOrCreateDefaultConfig().Data);
        /// <summary>
        /// 根配置文件实例
        /// </summary>
        public static RootConfig RootConfig => Config.Value;



        /// <summary>
        /// 重新加载配置文件
        /// </summary>
        private static void Reload()
        {
            Config = new Lazy<RootConfig>(() => ConfigInstance.LoadOrCreateDefaultConfig().Data);
        }
        /// <summary>
        /// 保存配置文件
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public static ResultHelper<bool> SaveConfig(RootConfig config)
        {
            var result = ConfigInstance.SaveConfig(config);


            if (result.IsSuccess)
            {
                Reload();

                return ResultHelper<bool>.OK(true, result.Message);

            }
            else
            {

                return ResultHelper<bool>.Fail("配置保存失败！" + result.Message);
            }
        }
    }
}
