using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Shared
{
    /// <summary>
    /// AppSettings 配置键常量
    /// </summary>
    public static class ConfigKeys
    {
        /// <summary>
        /// 根配置文件夹
        /// </summary>
        public static string RootConfigFolder => "RootConfigFolder";
        /// <summary>
        /// Json配置文件名
        /// </summary>
        public static string JsonConfigFileName => "JsonConfigFileName";
        /// <summary>
        /// XML配置文件名
        /// </summary>
        public static string XmlConfigFileName => "XmlConfigFileName";
        /// <summary>
        /// INI配置文件名
        /// </summary>
        public static string IniConfigFileName => "IniConfigFileName";
        /// <summary>
        /// 寄存器映射文件名
        /// </summary>
        public static string RegisterMapFileName => "RegisterMapFileName";
        /// <summary>
        /// 历史数据文件夹
        /// </summary>
        public static string HistoryDataFolder => "HistoryDataFolder";
    }
}
