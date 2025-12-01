using aike.STHProject.Infrastructure.FileSystem;
using aike.STHProject.Core.Models;
using aike.STHProject.Infrastructure.Logging;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aike.STHProject.Core.Interface;
using aike.STHProject.Application.Services;
using aike.STHProject.Core.Enums;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Shared;

namespace aike.STHProject.Infrastructure.Config
{
    /// <summary>
    /// XML配置文件读写实现
    /// </summary>
    public class XmlConfigProvider : IConfigService
    {
        /// <summary>
        /// 配置文件路径
        /// </summary>
        private static string XmlConfigPath => ConfigFilePath.XmlConfigPath;
        private ILogger Logger { get; set; }
        public XmlConfigProvider(ILogger logger) { Logger = logger; }
        /// <summary>
        /// 读取配置文件，不存在时创建默认配置文件并保存
        /// </summary>
        /// <returns></returns>
        public ResultHelper<RootConfig> LoadOrCreateDefaultConfig()
        {
            if (!File.Exists(XmlConfigPath))
            {
                Logger.Info(LogType.Config, $"配置文件不存在，准备加载默认配置并保存！文件路径:[{XmlConfigPath}]");

                var defaultConfig = new RootConfig()
                {
                    SerialPortConfig = SerialPortConfig.LoadDefaults(),
                    THConfig = THConfig.LoadDefault(),
                    PollerHostConfig = new PollerHostConfig()
                    {
                        Coil = Coil.LoadDefault(),
                        Input = Input.LoadDefault(),
                        HoldingRegister = HoldingRegister.LoadDefault(),
                        InputRegister = InputRegister.LoadDefault()
                    }
                };

                var saveResult = SaveConfig(defaultConfig);
                return saveResult.IsSuccess
                    ? ResultHelper<RootConfig>.OK(defaultConfig)
                    : ResultHelper<RootConfig>.Fail(saveResult.Message);
            }

            return LoadConfig();

        }
        /// <summary>
        /// 读取配置文件
        /// </summary>
        /// <returns></returns>
        private ResultHelper<RootConfig> LoadConfig()
        {
            try
            {

                RootConfig rootConfig = XmlHelper.Load<RootConfig>(XmlConfigPath);

                Logger.Info(LogType.Control, $"RootConfig配置加载成功！文件路径:[{ConfigFilePath.XmlConfigPath}]");
                return ResultHelper<RootConfig>.OK(rootConfig);


            }
            catch (Exception ex)
            {

                return ResultHelper<RootConfig>.Exception(ex);
            }
        }

        /// <summary>
        /// 保存配置文件
        /// </summary>
        /// <param name="config"></param>
        /// <returns></returns>
        public ResultHelper<bool> SaveConfig(RootConfig config)
        {
            try
            {
                
                XmlHelper.Save<RootConfig>(XmlConfigPath, config);
                Logger.Info(LogType.Control, $"RootConfig配置保存成功！文件路径:[{ConfigFilePath.XmlConfigPath}]");
                return ResultHelper<bool>.OK(true);
                
            }
            catch (Exception ex)
            {

                Logger.Error(LogType.Control, $"RootConfig配置保存失败！文件路径:[{ConfigFilePath.XmlConfigPath}]，异常信息：{ex.Message}");
                return ResultHelper<bool>.Exception(ex);
            }

        }
    }
}
