using DataConverter;
using Modbus.Device;
using Modbus.Message;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO.Ports;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media.Animation;

namespace aike.STHProject.Infrastructure.Modbus
{
    /// <summary>
    /// ModbusRTU通信类
    /// </summary>
    public class ModbusRTUN4:IDisposable
    {
        #region 字段&构造
        private SerialPort _serialPort;

        private ModbusSerialMaster _master;

        #endregion

        #region 属性
        public bool IsConnected => _serialPort?.IsOpen ?? false;

        /// <summary>
        /// 超时读取
        /// </summary>
        public int ReadTimeout { get; set; } = 150;

        /// <summary>
        /// 超时写入
        /// </summary>
        public int WriteTimeout { get; set; } = 150;
        #endregion

        #region 连接&断开

        /// <summary>
        /// 连接串口
        /// </summary>
        /// <param name="portName">串口号</param>
        /// <param name="baudRate">波特率</param>
        /// <param name="parity">校验位</param>
        /// <param name="dataBits">数据位</param>
        /// <param name="stopBits">停止位</param>
        /// <returns></returns>
        public void Connect(string portName, int baudRate = 9600, Parity parity = Parity.None, int dataBits = 8, StopBits stopBits = StopBits.One)
        {
            Disconnect();

            //给串口赋值
            _serialPort = new SerialPort(portName, baudRate, parity, dataBits, stopBits);

            _serialPort.ReadTimeout = ReadTimeout;
            _serialPort.WriteTimeout = WriteTimeout;

            _serialPort.Open();

            //创建ModbusRTU通信
            _master = ModbusSerialMaster.CreateRtu(_serialPort);

        }

        /// <summary>
        /// 关闭串口
        /// </summary>
        public void Disconnect()
        {
            //判断串口是否打开
            if (_serialPort != null && _serialPort.IsOpen)
            {
                _serialPort.Close();
            }
        }

        #endregion

        /// <summary>
        /// 01H功能码：读取输出线圈
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">线圈数量</param>
        /// <returns>布尔bool[]数组</returns>
        /// <exception cref="Exception"></exception>
        public bool[] ReadCoils(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return _master.ReadCoils(slaveAddress, startAddress, numberOfPoints);

        }

        /// <summary>
        /// 01H功能码：异步读取输出线圈
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="numberOfPoints"></param>
        /// <returns></returns>
        public async Task<bool[]> ReadCoilsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            // ConfigureAwait(false) 让后续代码回到线程池，而不是 UI 线程
            return await _master.ReadCoilsAsync(slaveAddress, startAddress, numberOfPoints).ConfigureAwait(false);

        }


        /// <summary>
        /// 02H功能码：读取输入线圈
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始线圈地址</param>
        /// <param name="numberOfPoints">线圈数量</param>
        /// <returns>布尔bool[]数组</returns>
        /// <exception cref="Exception"></exception>
        public bool[] ReadIutPuts(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {

            return _master.ReadInputs(slaveAddress, startAddress, numberOfPoints);

        }

        /// <summary>
        /// 02H功能码：异步读取输入线圈
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="numberOfPoints"></param>
        /// <returns></returns>
        public async Task<bool[]> ReadInputsAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            return await _master.ReadInputsAsync(slaveAddress, startAddress, numberOfPoints).ConfigureAwait(false);

        }


        /// <summary>
        /// 03H功能码：读取保持寄存器
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">起始寄存器地址</param>
        /// <param name="numberOfPoints">寄存器数量</param>
        /// <returns>字节byte[]数组</returns>
        public byte[] ReadHoldingRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {

            ushort[] data = _master.ReadHoldingRegisters(slaveAddress, startAddress, numberOfPoints);

            return BinaryConvert.GetBytes(data);

        }

        /// <summary>
        /// 03H功能码：异步读取保持寄存器
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="numberOfPoints"></param>
        /// <returns></returns>
        public async Task<byte[]> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            ushort[] data = await _master.ReadHoldingRegistersAsync(slaveAddress, startAddress, numberOfPoints).ConfigureAwait(false);

            return BinaryConvert.GetBytes(data);
        }


        /// <summary>
        /// 04H功能码：读取输入寄存器
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddrass">起始寄存器地址</param>
        /// <param name="numberOfPoint">寄存器数量</param>
        /// <returns>字节byet[]数组</returns>
        /// <exception cref="Exception"></exception>
        public byte[] ReadInputRegisters(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {

            ushort[] data = _master.ReadInputRegisters(slaveAddress, startAddress, numberOfPoints);

            return BinaryConvert.GetBytes(data);


        }

        /// <summary>
        /// 04H功能码：读取输入寄存器
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="numberOfPoints"></param>
        /// <returns></returns>
        public async Task<byte[]> ReadInputRegistersAsync(byte slaveAddress, ushort startAddress, ushort numberOfPoints)
        {
            ushort[] data = await _master.ReadInputRegistersAsync(slaveAddress, startAddress, numberOfPoints).ConfigureAwait(false);

            return BinaryConvert.GetBytes(data);
        }


        /// <summary>
        /// 05H功能码：预置单线圈
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="coilAddress">线圈地址</param>
        /// <param name="value">线圈值</param>
        /// <returns>布尔bool</returns>
        /// <exception cref="Exception"></exception>
        public void WriteSingleCoil(byte slaveAddress, ushort coilAddress, bool value)
        {
            _master.WriteSingleCoil(slaveAddress, coilAddress, value);

        }

        /// <summary>
        /// 05H功能码：异步预置单线圈
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="coilAddress"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public async Task WriteSingleCoilAsync(byte slaveAddress, ushort coilAddress, bool value)
        {
            await _master.WriteSingleCoilAsync(slaveAddress, coilAddress, value).ConfigureAwait(false);
        }

        /// <summary>
        /// 06H功能码：预置单寄存器
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="registerAddress">寄存器地址</param>
        /// <param name="values">字节数组</param>
        /// <returns>布尔bool</returns>
        /// <exception cref="Exception"></exception>
        public void WriteSingleRegister(byte slaveAddress, ushort registerAddress, ushort value)
        {
            _master.WriteSingleRegister(slaveAddress, registerAddress, value);
        }

        /// <summary>
        /// 06H功能码：异步预置单寄存器
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="registerAddress"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public async Task WriteSingleRegisterAsync(byte slaveAddress, ushort registerAddress, ushort value)
        {
            await _master.WriteSingleRegisterAsync(slaveAddress, registerAddress, value).ConfigureAwait(false);
        }
        

        /// <summary>
        /// 0FH功能码：预置多线圈
        /// </summary>
        /// <param name="slaveAddress">从站地址</param>
        /// <param name="startAddress">线圈地址</param>
        /// <param name="data">布尔数组</param>
        /// <returns>布尔bool</returns>
        /// <exception cref="Exception"></exception>
        public void WriteMultipleCoils(byte slaveAddress, ushort startAddress, bool[] data)
        {
            _master.WriteMultipleCoils(slaveAddress, startAddress, data);

        }

        /// <summary>
        /// 0FH功能码：异步预置多线圈
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="data"></param>
        /// <returns></returns>
        public async Task WriteMultipleCoilsAsync(byte slaveAddress, ushort startAddress, bool[] data)
        {
            await _master.WriteMultipleCoilsAsync(slaveAddress, startAddress, data).ConfigureAwait(false);
        }
        
        /// <summary>
        /// 10H功能码：预置多寄存器
        /// </summary>
        /// <param name="slaveAddress"></param>
        /// <param name="startAddress"></param>
        /// <param name="values"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public void WriteMultipleRegisters(byte slaveAddress, ushort startAddress, ushort[] values)
        {
            _master.WriteMultipleRegisters(slaveAddress, startAddress, values);
        }
        public async Task WriteMultipleRegistersAsync(byte slaveAddress, ushort startAddress, ushort[] values)
        {
            await _master.WriteMultipleRegistersAsync(slaveAddress, startAddress, values).ConfigureAwait(false);
        }

        public void Dispose()
        {
            if (_serialPort.IsOpen) _serialPort.Close();
            _serialPort.Dispose();
            //_lock.Dispose();
        }
    }
}
