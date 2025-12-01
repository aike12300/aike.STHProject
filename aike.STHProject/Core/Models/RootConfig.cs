using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Models
{
    /// <summary>
    /// 设备根配置文件
    /// </summary>
    public class RootConfig
    {
        /// <summary>
        /// 串口配置
        /// </summary>
        public SerialPortConfig SerialPortConfig { get; set; }// = SerialPortConfig.LoadDefaults();
        /// <summary>
        /// 温湿度配置
        /// </summary>
        public THConfig THConfig { get; set; }// = THConfig.LoadDefault();

        /// <summary>
        /// 轮询器配置
        /// </summary>
        public PollerHostConfig PollerHostConfig { get; set; }

    }


}
