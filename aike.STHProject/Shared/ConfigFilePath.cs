using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Shared
{
    /// <summary>
    /// 配置文件路径管理
    /// </summary>
    public static class ConfigFilePath
    {
        private const string EmbeddedTemplate = "Aike.STHProject.Config.RootConfig.json";


        /// <summary>
        /// 配置文件目录
        /// </summary>
        public static string RootConfigFolder
            //=> Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Config");
            => System.Configuration.ConfigurationManager.AppSettings[ConfigKeys.RootConfigFolder];

        /// <summary>
        /// 配置文件路径
        /// </summary>
        public static string JsonConfigPath
            //=> Path.Combine(RootConfigFolder, "RootConfig.json");
            => BuildJsonConfigFilePath();

        /// <summary>
        /// 读取App.Config配置文件并返回配置文件路径
        /// </summary>
        /// <returns></returns>
        public static string BuildJsonConfigFilePath()
        {
            string jsonConfigFileName = System.Configuration.ConfigurationManager.AppSettings[ConfigKeys.JsonConfigFileName];

            string rootConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RootConfigFolder, jsonConfigFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(rootConfigPath));

            return rootConfigPath;
        }
        public static string IniConfigPath
            //=> Path.Combine(RootConfigFolder, "RootConfig.ini");
            => BuildIniConfigFilePath();

        private static string BuildIniConfigFilePath()
        {
            string iniConfigFileName = System.Configuration.ConfigurationManager.AppSettings[ConfigKeys.IniConfigFileName];
            string iniConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RootConfigFolder, iniConfigFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(iniConfigPath));
            return iniConfigPath;
        }

        public static string XmlConfigPath
            //=> Path.Combine(RootConfigFolder, "RootConfig.xml");
            => BuildXmlConfigFilePath();

        private static string BuildXmlConfigFilePath()
        {
            string xmlConfigFileName = System.Configuration.ConfigurationManager.AppSettings[ConfigKeys.XmlConfigFileName];
            string xmlConfigPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RootConfigFolder, xmlConfigFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(xmlConfigPath));
            return xmlConfigPath;
        }

        /// <summary>
        /// 寄存器映射文件路径
        /// </summary>
        public static string RegisterMapPath
            //=> Path.Combine(RootConfigFolder, "RegisterMap.xlsx");
            => BuildRegisterMapFilePath();

        /// <summary>
        /// 数据库文件目录
        /// </summary>
        public static string DBFolder
            //=> Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "HistoryData");
            => System.Configuration.ConfigurationManager.AppSettings[ConfigKeys.HistoryDataFolder];

        /// <summary>
        /// 确保用户目录和文件存在，没有就复制嵌入模板
        /// </summary>
        public static void EnsureUserConfig()
        {
            if (!Directory.Exists(RootConfigFolder))
                Directory.CreateDirectory(RootConfigFolder);

            if (!File.Exists(JsonConfigPath))
            {
                using (var stream = Assembly.GetExecutingAssembly()
                                           .GetManifestResourceStream(EmbeddedTemplate))
                using (var fs = File.Create(JsonConfigPath))
                    stream.CopyTo(fs);
            }
        }

        

        /// <summary>
        /// 读取App.Config配置文件返回寄存器映射路径
        /// </summary>
        /// <returns></returns>
        public static string BuildRegisterMapFilePath()
        {
            string registerMapFileName = System.Configuration.ConfigurationManager.AppSettings[ConfigKeys.RegisterMapFileName];

            string registerMapPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RootConfigFolder, registerMapFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(registerMapPath));

            return registerMapPath;
        }
    }

}
