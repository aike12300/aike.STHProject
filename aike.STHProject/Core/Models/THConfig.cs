using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Models
{
    /// <summary>
    /// 温湿度参数配置
    /// </summary>
    [Serializable]
    public class THConfig
    {
        /// <summary>
        /// 温度设定值
        /// </summary>
        public float TemperatureSet { get; set; }
        /// <summary>
        /// 温度回差
        /// </summary>
        public float TemperatureHys { get; set; }
        /// <summary>
        /// 温度报警值
        /// </summary>
        public float TemperatureAlarm { get; set; }
        /// <summary>
        /// 湿度设定值
        /// </summary>
        public float HumiditySet { get; set; }
        /// <summary>
        /// 湿度回差
        /// </summary>
        public float HumidityHys { get; set; }
        /// <summary>
        /// 湿度报警值
        /// </summary>
        public float HumidityAlarm { get; set; }
        /// <summary>
        /// 加载默认配置
        /// </summary>
        /// <returns></returns>
        public static THConfig LoadDefault() => new THConfig()
        {
            TemperatureSet = 30,
            TemperatureHys = 1,
            TemperatureAlarm = 35,

            HumiditySet = 70,
            HumidityHys = 2,
            HumidityAlarm = 80,
        };



    }
}
