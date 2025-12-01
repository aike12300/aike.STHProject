using DataConverter;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Ports;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using aike.STHProject.Core.Interface;
using aike.STHProject.Shared;

namespace aike.STHProject.Application.Services
{
    /// <summary>
    /// 设备通信、数据服务
    /// </summary>
    public class DeviceService : IDeviceService
    {
        /// <summary>
        /// 设备服务
        /// </summary>
        /// <param name="rootConfig"></param>
        public DeviceService(IModbusClient modbus)
        {
            Modbus = modbus;
        }
        /// <summary>
        /// 通信对象
        /// </summary>
        private IModbusClient Modbus { get; }

        /// <summary>
        /// 串口连接状态
        /// </summary>
        public bool IsConnected => Modbus.IsConnected;

        /// <summary>
        /// 打开串口
        /// </summary>
        /// <returns></returns>
        public ResultHelper<bool> Connect()
        {
            try
            {
                Modbus.Connect();//连接串口
                return Modbus.IsConnected
                    ? ResultHelper<bool>.OK(true, "打开串口成功！")
                    : ResultHelper<bool>.Fail("打开串口失败！");
            }
            catch (Exception ex)
            {

                return ResultHelper<bool>.Exception(ex);
            }

        }

        /// <summary>
        /// 关闭串口
        /// </summary>
        public ResultHelper<bool> Disconnect()
        {
            //断开串口
            Modbus?.Disconnect();
            return ResultHelper<bool>.OK(true, "关闭串口成功！");
        }



        /// <summary>
        /// 启动或停止设备（写单线圈）
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="value"></param>
        /// <param name="retry"></param>
        /// <returns></returns>
        public async Task<ResultHelper<bool>> WriteSingleCoilAsync(byte slaveAddress, ushort startAddress, bool value)
        {
            if (Modbus == null || !Modbus.IsConnected)
                return ResultHelper<bool>.Fail("串口未连接，请先连接串口！");
            int retry = 2;
            for (int i = 0; i <= retry; i++)
            {
                try
                {
                    await Modbus.WriteSingleCoilAsync(slaveAddress, startAddress, value);//写
                    //bool[] coils = await Modbus.ReadCoilsAsync(slaveAddress, startAddress, 8);//读

                    //if (coils[0] == value)//根据不同设备 Coils[0] 或 Coil[startAddress]
                    return ResultHelper<bool>.OK(true, $"地址为[{startAddress}]线圈控制成功！");


                }
                catch (Exception ex)
                {
                    if (i == retry)
                        return ResultHelper<bool>.Exception(ex);
                }

                await Task.Delay(100);//异步等待
            }
            return ResultHelper<bool>.Fail($"地址为[{startAddress}]线圈控制失败！重试次数已达[{retry}]次！");


        }

        /// <summary>
        /// 读取输出线圈状态
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="numberOfPoints"></param>
        /// <returns></returns>
        public async Task<ResultHelper<bool[]>> ReadCoilsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            try
            {
                bool[] lastCoils = await Modbus.ReadCoilsAsync(slaveAddress, startAddress, numberOfPoints);


                return ResultHelper<bool[]>.OK(lastCoils, "读取输出线圈状态成功！");
            }
            catch (Exception ex)
            {
                return ResultHelper<bool[]>.Exception(ex);
            }
        }

        /// <summary>
        /// 读取输入线圈状态
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="numberOfPoins"></param>
        /// <returns></returns>
        public async Task<ResultHelper<bool[]>> ReadInputsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoins)
        {
            try
            {
                bool[] lastInputs = await Modbus.ReadInputsAsync(slaveAddress, startAddress, numberOfPoins);


                return ResultHelper<bool[]>.OK(lastInputs, "读取输入线圈状态成功！");
            }
            catch (Exception ex)
            {

                return ResultHelper<bool[]>.Exception(ex);
            }
        }

        /// <summary>
        /// 读取保持寄存器数据
        /// </summary>
        /// <param name="startAddress"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public async Task<ResultHelper<byte[]>> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            try
            {
                byte[] lastHoldingRegisters = await Modbus?.ReadHoldingRegistersAsync(slaveAddress, startAddress, numberOfPoints);

                return ResultHelper<byte[]>.OK(lastHoldingRegisters, "读取保持寄存器数据成功！");
            }

            catch (Exception ex)
            {

                return ResultHelper<byte[]>.Exception(ex);
            }

        }
        /// <summary>
        /// 读取输入寄存器数据
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="numberOfPoints"></param>
        /// <returns></returns>
        public async Task<ResultHelper<byte[]>> ReadInputRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            try
            {
                byte[] lastInputRegisters = await Modbus.ReadInputRegistersAsync(slaveAddress, startAddress, numberOfPoints);

                return ResultHelper<byte[]>.OK(lastInputRegisters, "读取输入寄存器数据成功！");
            }
            catch (OperationCanceledException)
            {
                return ResultHelper<byte[]>.Exception(new OperationCanceledException());
            }
            catch (Exception ex)
            {

                return ResultHelper<byte[]>.Exception(ex);
            }

        }

        /// <summary>
        /// 批量写线圈
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        public async Task<ResultHelper<bool>> WriteMultipleCoilsAsync(byte slaveAddress, ushort startAddress, bool[] values)
        {
            try
            {
                await Modbus.WriteMultipleCoilsAsync(slaveAddress, startAddress, values);
                return ResultHelper<bool>.OK(true, "批量写线圈成功！");
            }
            catch (Exception ex)
            {

                return ResultHelper<bool>.Exception(ex);
            }
        }

        /// <summary>
        /// 写单寄存器
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public async Task<ResultHelper<bool>> WriteSingleRegisterAsync(byte slaveAddress, ushort startAddress, ushort value)
        {
            try
            {
                await Modbus.WriteSingleRegisterAsync(slaveAddress, startAddress, value);
                byte[] data = await Modbus.ReadHoldingRegistersAsync(slaveAddress, startAddress, 1);
                return BinaryConvert.ReadUInt16(data) == value
                    ? ResultHelper<bool>.OK(true, "写单寄存器成功！")
                    : ResultHelper<bool>.Fail("写单寄存器失败！");
            }
            catch (Exception ex)
            {

                return ResultHelper<bool>.Exception(ex);
            }
        }

        /// <summary>
        /// 批量写寄存器
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        public async Task<ResultHelper<bool>> WriteMultipleRegistersAsync(byte slaveAddress, ushort startAddress, ushort[] values)
        {
            try
            {
                await Modbus.WriteMultipleRegistersAsync(slaveAddress, startAddress, values);
                return ResultHelper<bool>.OK(true, "写多寄存器成功！");
            }
            catch (Exception ex)
            {

                return ResultHelper<bool>.Exception(ex);
            }
        }




    }
}
