using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Mappers
{
    /// <summary>
    /// 寄存器地址映射
    /// </summary>
    public sealed class AddressMap
    {
        /// <summary>
        /// 输出线圈起始地址
        /// </summary>
        public ushort CoilStart { get; set; }
        /// <summary>
        /// 输出线圈地址索引器 0基址
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ushort Coil(int index) => (ushort)(CoilStart + index);

        /// <summary>
        /// 加热线圈地址
        /// </summary>
        public ushort CoilHeating => CoilStart;
        /// <summary>
        /// 通风线圈地址
        /// </summary>
        public ushort CoilVentilating => (ushort)(CoilStart + 1);
        /// <summary>
        /// 温度报警线圈地址
        /// </summary>
        public ushort CoilTemperatureAlarm => (ushort)(CoilStart + 2);
        /// <summary>
        /// 湿度报警线圈地址
        /// </summary>
        public ushort CoilHumidityAlarm => (ushort)(CoilStart + 3);



        /// <summary>
        /// 输入线圈起始地址
        /// </summary>
        public ushort InputStart { get; set; }
        /// <summary>
        /// 输入线圈地址索引器
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ushort Input(int index) => (ushort)(InputStart + index);
        /// <summary>
        /// 启动按钮地址
        /// </summary>
        public ushort BtnStart => InputStart;
        /// <summary>
        /// 停止按钮地址
        /// </summary>
        public ushort BtnStop => (ushort)(InputStart + 1);
        /// <summary>
        /// 复位按钮地址
        /// </summary>
        public ushort BtnReset => (ushort)(InputStart + 2);
        /// <summary>
        /// 急停按钮地址
        /// </summary>
        public ushort Emergency => (ushort)(InputStart + 3);


        /// <summary>
        /// 保存寄存器起始地址
        /// </summary>
        public ushort HoldingRegisterStart { get; set; }
        /// <summary>
        /// 保存寄存器地址索引器
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ushort HoldingRegister(int index) => (ushort)(HoldingRegisterStart + index);

        /// <summary>
        /// 输入寄存器起始地址
        /// </summary>
        public ushort InputRegisterStart { get; set; }
        /// <summary>
        /// 输入寄存器地址索引器
        /// </summary>
        /// <param name="index"></param>
        /// <returns></returns>
        public ushort InputRegister(int index) => (ushort)(InputRegisterStart + index);

        /// <summary>
        /// 初始化设备寄存器地址映射
        /// </summary>
        public AddressMap(ushort coilStart, ushort inputStart, ushort holdingRegisterStart, ushort inputRegisterStart)
        {
            CoilStart = coilStart;
            InputStart = inputStart;
            HoldingRegisterStart = holdingRegisterStart;
            InputRegisterStart = inputRegisterStart;
        }

    }
}
