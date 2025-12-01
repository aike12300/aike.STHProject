using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Models
{
    /// <summary>
    /// 串口参数配置
    /// </summary>
    public class SerialPortConfig
    {
        /// <summary>
        /// 从站地址
        /// </summary>
        public byte SlaveAddress { get; set; }

        /// <summary>
        /// 串口号带描述
        /// </summary>
        public string PortName { get; set; }

        /// <summary>
        /// 波特率
        /// </summary>
        public int BaudRate { get; set; }

        /// <summary>
        /// 奇偶校验位
        /// </summary>
        public Parity Parity { get; set; }

        /// <summary>
        /// 数据位
        /// </summary>
        public byte DataBits { get; set; }

        /// <summary>
        /// 停止位
        /// </summary>
        public StopBits StopBits { get; set; }

        /// <summary>
        /// 读取超时
        /// </summary>
        public int ReadTimeout { get; set; }

        /// <summary>
        /// 写超时
        /// </summary>
        public int WriteTimeout { get; set; }

        /// <summary>
        /// 从 发出请求 到 收到完整响应 的最大等待时间。推荐：500 ~ 2 000 ms
        /// </summary>
        //public int ReceiveTimeout { get; set; }

        /// <summary>
        /// 串口号
        /// </summary>
        public string PurePortName => PortName?.Split(' ').FirstOrDefault()?.Trim();

        /// <summary>
        /// 加载默认串口参数
        /// </summary>
        /// <returns></returns>
        public static SerialPortConfig LoadDefaults() => new SerialPortConfig()
        {
            SlaveAddress = 1,
            PortName = "COM1",//
            BaudRate = 9600,
            Parity = Parity.None,
            DataBits = 8,
            StopBits = StopBits.One,
            ReadTimeout = 2000,
            WriteTimeout = 2000,
            
        };
    }
}
