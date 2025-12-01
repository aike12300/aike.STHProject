using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Models
{
    /// <summary>
    /// 轮询器参数配置
    /// </summary>
    public class PollerHostConfig
    {
        /// <summary>
        /// 输出线圈参数
        /// </summary>
        public Coil Coil { get; set; }
        /// <summary>
        /// 输入线圈参数
        /// </summary>
        public Input Input { get; set; }
        /// <summary>
        /// 输出寄存器参数
        /// </summary>
        public HoldingRegister HoldingRegister { get; set; }
        /// <summary>
        /// 输出寄存器参数
        /// </summary>
        public InputRegister InputRegister { get; set; }
    }
    /// <summary>
    /// 输出线圈参数
    /// </summary>
    public class Coil
    {
        /// <summary>
        /// 起始地址
        /// </summary>
        public ushort StartAddress { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public ushort Length { get; set; }
        /// <summary>
        /// 扫描间隔（毫秒）
        /// </summary>
        public int Interval { get; set; }

        /// <summary>
        /// 加载默认配置
        /// </summary>
        /// <returns></returns>
        public static Coil LoadDefault() => new Coil()
        {
            StartAddress = 0,
            Length = 8,
            Interval = 100,
        };
    }
    /// <summary>
    /// 输入线圈参数
    /// </summary>
    public class Input
    {
        /// <summary>
        /// 起始地址
        /// </summary>
        public ushort StartAddress { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public ushort Length { get; set; }
        /// <summary>
        /// 扫描间隔（毫秒）
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 加载默认配置
        /// </summary>
        /// <returns></returns>
        public static Input LoadDefault() => new Input()
        {
            StartAddress = 0,
            Length = 8,
            Interval = 50,

        };
    }
    /// <summary>
    /// 输入寄存器参数
    /// </summary>
    public class InputRegister
    {
        /// <summary>
        /// 起始地址
        /// </summary>
        public ushort StartAddress { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public ushort Length { get; set; }
        /// <summary>
        /// 扫描间隔（毫秒）
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 加载默认配置
        /// </summary>
        /// <returns></returns>
        public static InputRegister LoadDefault() => new InputRegister()
        {
            StartAddress = 0,
            Length = 8,
            Interval = 500,
        };
    }
    /// <summary>
    /// 输出寄存器参数
    /// </summary>
    public class HoldingRegister
    {
        /// <summary>
        /// 起始地址
        /// </summary>
        public ushort StartAddress { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public ushort Length { get; set; }
        /// <summary>
        /// 扫描间隔（毫秒）
        /// </summary>
        public int Interval { get; set; }
        /// <summary>
        /// 加载默认配置
        /// </summary>
        /// <returns></returns>
        public static HoldingRegister LoadDefault() => new HoldingRegister()
        {
            StartAddress = 0,
            Length = 20,
            Interval = 1000,

        };
    }
}
