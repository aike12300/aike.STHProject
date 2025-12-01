using aike.STHProject.Infrastructure.FileSystem;
using aike.STHProject.Core.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aike.STHProject.Core.Interface;
using aike.STHProject.Application.Services;
using aike.STHProject.Core.Enums;
using aike.STHProject.Infrastructure.Logging;
using aike.STHProject.Shared;

namespace aike.STHProject.Infrastructure.FilePath
{
    /// <summary>
    /// 配置文件管理，读取和写入配置文件并封装返回结果
    /// </summary>
    public class JsonConfigProvider : IConfigService
    {

        private string JsonConfigPath => ConfigFilePath.JsonConfigPath;
        private ILogger Logger { get; set; }
        public JsonConfigProvider(ILogger logger) { Logger = logger; }

        /// <summary>
        /// 读取配置文件，并封装结果
        /// </summary>
        /// <returns></returns>
        private ResultHelper<RootConfig> LoadConfig()
        {
            try
            {
                var config = JsonHelper.Load<RootConfig>(JsonConfigPath);
                Logger.Info(LogType.Control, $"RootConfig配置加载成功！文件路径:[{JsonConfigPath}]");
                return ResultHelper<RootConfig>.OK(config);

            }
            catch (Exception ex)
            {

                return ResultHelper<RootConfig>.Exception(ex);
            }


        }
        /// <summary>
        /// 读取配置文件，若失败则加载默认配置并保存
        /// </summary>
        /// <returns></returns>
        public ResultHelper<RootConfig> LoadOrCreateDefaultConfig()
        {
            bool exists = File.Exists(ConfigFilePath.JsonConfigPath);
            if (!exists)
            {
                Logger.Info(LogType.Control, $"配置文件不存在，准备加载默认配置并保存！文件路径:[{JsonConfigPath}]");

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
        /// 保存配置文件
        /// </summary>
        /// <param name="rootConfig"></param>
        /// <returns></returns>
        public ResultHelper<bool> SaveConfig(RootConfig rootConfig)
        {
            try
            {
                JsonHelper.Save<RootConfig>(JsonConfigPath, rootConfig);
                Logger.Info(LogType.Control, $"RootConfig配置保存成功！文件路径:[{JsonConfigPath}]");
                return ResultHelper<bool>.OK(true);

            }
            catch (Exception ex)
            {
                Logger.Error(LogType.Control, $"RootConfig配置保存失败！文件路径:[{JsonConfigPath}]，异常信息：{ex.Message}");
                return ResultHelper<bool>.Exception(ex);
            }

        }


    }
}
