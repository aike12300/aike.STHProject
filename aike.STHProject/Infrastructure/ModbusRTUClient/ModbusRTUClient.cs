using aike.STHProject.Core.Models;
using DataConverter;
using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Threading;
using System.Threading.Tasks;
using aike.STHProject.Application.Services;
using aike.STHProject.Core.Interface;
using System.Linq;
using aike.STHProject.Shared;

namespace aike.STHProject.Infrastructure.Modbus
{
    /// <summary>
    /// Modbus RTU 客户端（从站）实现类
    /// </summary>
    public sealed class ModbusRTUClient : IModbusClient, IDisposable
    {
        /// <summary>
        /// 初始化 Modbus RTU 客户端实例
        /// </summary>
        public ModbusRTUClient()
        {
            SerialPort = new SerialPort();
        }


        /// <summary>
        /// 串口对象
        /// </summary>
        private SerialPort SerialPort { get; set; } = null;// = new SerialPort();

        /// <summary>
        /// 异步锁
        /// </summary>
        private AsyncLock Lock { get; set; } = new AsyncLock();

        private SerialPortConfig SerialPortConfig => ConfigService.RootConfig.SerialPortConfig;
        /// <summary>
        /// 串口连接状态
        /// </summary>
        public bool IsConnected => SerialPort?.IsOpen ?? false;

        public event Action<ModbusAdu> FrameReceived;



        /// <summary>
        /// 连接串口设备
        /// </summary>
        /// <param name="serialPortConfig">串口配置</param>
        public void Connect()
        {
            if (SerialPort.IsOpen) SerialPort.Close();


            SerialPort.PortName = SerialPortConfig.PurePortName;
            SerialPort.BaudRate = SerialPortConfig.BaudRate;
            SerialPort.Parity = SerialPortConfig.Parity;
            SerialPort.DataBits = SerialPortConfig.DataBits;
            SerialPort.StopBits = SerialPortConfig.StopBits;
            SerialPort.ReadTimeout = SerialPortConfig.ReadTimeout;
            SerialPort.WriteTimeout = SerialPortConfig.WriteTimeout;
            SerialPort.Open();

            // RTU 常用：禁用握手
            SerialPort.Handshake = Handshake.None;
            SerialPort.RtsEnable = false;
            SerialPort.DtrEnable = false;
        }

        /// <summary>
        /// 断开连接串口设备
        /// </summary>
        public void Disconnect()
        {
            using (Lock.Lock())//临界区：关-Dispose-new
            {
                if (SerialPort.IsOpen)
                {
                    SerialPort.Close();// 释放串口句柄
                    SerialPort.Dispose();// 释放托管/非托管资源
                }
                // 重新 new 一个 SerialPort，供下次连接使用
                // 这样 Connect 里永远拿到的是“新实例”，不会访问已 Dispose 的对象
                SerialPort = new SerialPort();
            }
        }
        /// <summary>
        /// 释放对象资源
        /// </summary>
        public void Dispose()
        {
            if (SerialPort.IsOpen) //不抢锁，只做“尽最大努力”清理
                SerialPort.Close();// Close 内部已保护，不会抛
            
            SerialPort?.Dispose();// ?. 避免重复 Dispose 抛异常
            Lock?.Dispose();// AsyncLock 内部也有状态保护
        }

        /// <summary>
        /// 异步读取从站线圈（功能码0x01）的原始位数据
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始寄存器地址（0 基址）。</param>
        /// <param name="quantity">连续寄存器数量（1–125）。</param>
        /// <returns>按字节打包的位数据：每个 bit 代表一个线圈状态（1=On，0=Off）。</returns>
        /// <remarks>内部通过 <see cref="ReadBitsAsync"/> 完成实际通信，调用线程不会阻塞。</remarks>
        public async Task<bool[]> ReadCoilsAsync(byte slaveAddress, ushort startAdress, ushort quantity)
            => BinaryConvert.ReadBooleanArray(await ReadBitsAsync(slaveAddress, 0x01, startAdress, quantity).ConfigureAwait(false));

        /// <summary>
        /// 异步读取从站离散量输入（功能码 0x02）的原始位数据。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始离散量地址（0 基址）。</param>
        /// <param name="quantity">连续离散量数量（1–2000）。</param>
        /// <returns>位数据字节数组：每个 bit 对应一个离散量状态（1=On，0=Off）。<</returns>
        /// <remarks>内部通过 <see cref="ReadBitsAsync"/> 完成实际通信，调用线程不会阻塞。</remarks>
        public async Task<bool[]> ReadInputsAsync(byte slaveAddress, ushort startAdress, ushort quantity)
            => BinaryConvert.ReadBooleanArray(await ReadBitsAsync(slaveAddress, 0x02, startAdress, quantity));

        /// <summary>
        /// 异步读取从站保持寄存器（功能码 0x03）的原始字节数据。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始寄存器地址（0 基址）。</param>
        /// <param name="quantity">连续寄存器数量（1–125）。</param>
        /// <returns>包含寄存器原始数据的字节数组，每 2 字节对应 1 个寄存器（大端序）。</returns>
        /// <remarks>内部通过 <see cref="ReadWordsAsync"/> 完成实际通信，调用线程不会阻塞。</remarks>
        public Task<byte[]> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAdress, ushort quantity)
            => ReadWordsAsync(slaveAddress, 0x03, startAdress, quantity);

        /// <summary>
        /// 异步读取从站输入寄存器（功能码 0x04）的原始字节数据
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始寄存器地址（0 基址）。</param>
        /// <param name="quantity">连续寄存器数量（1–125）。</param>
        /// <returns>包含输入寄存器原始数据的字节数组，每 2 字节对应 1 个寄存器（大端序）。</returns>
        /// <remarks>内部通过 <see cref="ReadWordsAsync"/> 完成实际通信，调用线程不会阻塞。</remarks>
        public Task<byte[]> ReadInputRegistersAsync(byte slaveAddress, ushort startAdress, ushort quantity)
            => ReadWordsAsync(slaveAddress, 0x04, startAdress, quantity);

        /// <summary>
        /// 异步写入单个线圈（功能码 0x05）。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始寄存器地址（0 基址）。</param>
        /// <param name="value">目标状态：<c>true</c> 置 ON，<c>false</c> 置 OFF。</param>
        /// <returns>写入成功返回 <c>true</c>；若从站返回异常或 CRC 校验失败则返回 <c>false</c>。</returns>
        /// <remarks>内部通过 <see cref="TransactAsync"/> 完成异步通信，调用线程不会阻塞。</remarks>
        public async Task<bool> WriteSingleCoilAsync(byte slaveAddress, ushort startAdress, bool value)
        {
            byte[] pdu = new byte[5];// PDU= 功能码(1) + 起始地址(2) + 值(2)
            pdu[0] = 0x05;
            int index = BinaryConvert.WriteByteArray(pdu, 1, startAdress);
            BinaryConvert.WriteByteArray(pdu, index, value ? (ushort)0xFF00 : (ushort)0x0000);
            return await WriteSingleAsync(slaveAddress, pdu);
        }

        /// <summary>
        /// 异步写入单个保持寄存器（功能码 0x06）。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">保持寄存器地址（0 基址）。</param>
        /// <param name="value">要写入的 16 位无符号数据（大端序）。</param>
        /// <returns>写入成功返回 <c>true</c>；若从站返回异常或 CRC 校验失败则返回 <c>false</c>。</returns>
        /// <remarks>内部通过 <see cref="WriteSingleAsync"/> 完成异步通信，调用线程不会阻塞。</remarks>
        public async Task<bool> WriteSingleRegisterAsync(byte slaveAddress, ushort startAdress, ushort value)
        {
            byte[] pdu = new byte[5];// PDU= 功能码(1) + 起始地址(2) + 值(2)
            pdu[0] = 0x06;
            int index = BinaryConvert.WriteByteArray(pdu, 1, startAdress);
            BinaryConvert.WriteByteArray(pdu, index, value);
            return await WriteSingleAsync(slaveAddress, pdu);
        }

        /// <summary>
        /// 异步批量写入线圈状态（功能码 0x0F）。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始线圈地址（0 基址）。</param>
        /// <param name="values">线圈状态数组，长度 1–1968。</param>
        /// <returns>写入成功返回 <c>true</c>；若从站返回异常或 CRC 校验失败则返回 <c>false</c>。</returns>
        /// <remarks>
        /// 内部将 <paramref name="values"/> 按位打包为大端字节序，通过 <see cref="TransactAsync"/> 完成异步通信，线程安全。
        /// </remarks>
        public async Task<bool> WriteMultipleCoilsAsync(byte slaveAddress, ushort startAdress, bool[] values)
        {
            if (values == null || values.Length == 0)
                throw new ArgumentException(nameof(values));

            byte[] data = BinaryConvert.GetBytes(values, BitOrder.MsbFirst, Endian16.BigEndian);
            byte[] pdu = new byte[6 + data.Length];// PDU= 功能码(1) + 起始地址(2) + 数量(2) + 字节计数(1) + 位数据域(n)
            int index = 1;
            pdu[0] = 0x0F;// 功能码
            index = BinaryConvert.WriteByteArray(pdu, index, startAdress);// 起始地址12
            index = BinaryConvert.WriteByteArray(pdu, index, (ushort)values.Length);// 线圈数量34
            pdu[index++] = (byte)data.Length;// 字节计数5
            index = BinaryConvert.WriteByteArray(pdu, index, values);// 位数据域6

            return await WriteMultiAsync(slaveAddress, pdu);
        }

        /// <summary>
        /// 异步批量写入保持寄存器（功能码 0x10）。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始寄存器地址（0 基址）。</param>
        /// <param name="values">
        /// 原始数据字节数组；每 2 字节表示 1 个寄存器，必须为大端序（高字节在前）。<br/>
        /// 长度必须为偶数且 ≤ 246 字节（对应 123 个寄存器）。
        /// </param>
        /// <returns>
        /// <c>true</c> 表示从站正确应答，写入成功；<br/>
        /// <c>false</c> 表示收到异常响应、CRC 校验失败或参数错误。
        /// </returns>
        /// <exception cref="ArgumentException"></exception>
        /// <remarks>内部通过 <see cref="WriteMultiAsync"/> 完成异步通信，线程安全。</remarks>
        public async Task<bool> WriteMultipleRegistersAsync(byte slaveAddress, ushort startAdress, ushort[] values)
        {
            if (values == null || values.Length == 0)
                throw new ArgumentException(nameof(values));

            byte[] pdu = new byte[6 + values.Length * 2];// PDU= 功能码(1) + 起始地址(2) + 数量(2) + 字节计数(1) + 数据域(n)
            int index = 1;
            pdu[0] = 0x10;// 功能码
            index = BinaryConvert.WriteByteArray(pdu, index, startAdress);// 起始地址12
            index = BinaryConvert.WriteByteArray(pdu, index, (ushort)values.Length);// 寄存器数量34
            pdu[index++] = (byte)(values.Length * 2);// 字节计数5
            BinaryConvert.WriteByteArray(pdu, index, values);// 数据域6

            return await WriteMultiAsync(slaveAddress, pdu);
        }

        public bool[] ReadCoils(byte slaveAddress, ushort startAdress, ushort qty)
            => ReadCoilsAsync(slaveAddress, startAdress, qty).GetAwaiter().GetResult();
        public bool[] ReadInputs(byte slaveAddress, ushort startAdress, ushort qty)
            => ReadInputsAsync(slaveAddress, startAdress, qty).GetAwaiter().GetResult();
        public byte[] ReadHoldingRegisters(byte slaveAddress, ushort startAdress, ushort qty)
            => ReadHoldingRegistersAsync(slaveAddress, startAdress, qty).GetAwaiter().GetResult();
        public byte[] ReadInputRegisters(byte slaveAddress, ushort startAdress, ushort qty)
            => ReadInputRegistersAsync(slaveAddress, startAdress, qty).GetAwaiter().GetResult();
        public bool WriteSingleCoil(byte slaveAddress, ushort startAdress, bool value)
            => WriteSingleCoilAsync(slaveAddress, startAdress, value).GetAwaiter().GetResult();
        public bool WriteSingleRegister(byte slaveAddress, ushort startAdress, ushort value)
            => WriteSingleRegisterAsync(slaveAddress, startAdress, value).GetAwaiter().GetResult();
        public bool WriteMultipleCoils(byte slaveAddress, ushort startAdress, bool[] values)
            => WriteMultipleCoilsAsync(slaveAddress, startAdress, values).GetAwaiter().GetResult();
        public bool WriteMultipleRegisters(byte slaveAddress, ushort startAdress, ushort[] values)
            => WriteMultipleRegistersAsync(slaveAddress, startAdress, values).GetAwaiter().GetResult();


        /// <summary>
        /// 异步读取线圈的或离散量的通用底层实现（功能码 0x01/0x02)
        /// </summary>
        /// <param name="functionCode">Modbus 功能码：0x01 读线圈，0x02 读离散量。</param>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始寄存器地址（0 基址）。</param>
        /// <param name="quantity">连续位数（1–2000）。</param>
        /// <returns>位数据字节数组：每个 bit 对应一个位状态，低位在前、高位在后。</returns>
        /// <remarks>内部通过 <see cref="TransactAsync"/> 完成异步串口/TCP 收发，线程安全。</remarks>
        private async Task<byte[]> ReadBitsAsync(byte slaveAddress, byte functionCode, ushort startAdress, ushort quantity)
        {
            byte[] pdu = new byte[5];// PDU= 功能码(1) + 起始地址(2) + 数量(2)
            int index = 1;
            pdu[0] = functionCode;
            index = BinaryConvert.WriteByteArray(pdu, index, startAdress);
            BinaryConvert.WriteByteArray(pdu, index, quantity);
            return await TransactAsync(slaveAddress, pdu);
        }

        /// <summary>
        /// 异步读取寄存器（保持/输入/线圈/离散量）的通用底层实现。
        /// </summary>
        /// <param name="functionCode">Modbus 功能码，如 0x03 表示读保持寄存器。</param>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="startAdress">起始地址（0 基址）。</param>
        /// <param name="quantity">连续寄存器/线圈数量。</param>
        /// <returns>原始响应 PDU 中的数据域字节数组。</returns>
        private async Task<byte[]> ReadWordsAsync(byte slaveAddress, byte functionCode, ushort startAdress, ushort quantity)
        {

            byte[] pdu = new byte[5];// PDU= 功能码(1) + 起始地址(2) + 数量(2)
            int index = 1;
            pdu[0] = functionCode;
            index = BinaryConvert.WriteByteArray(pdu, index, startAdress);
            BinaryConvert.WriteByteArray(pdu, index, quantity);
            return await TransactAsync(slaveAddress, pdu);
        }

        /// <summary>
        /// 异步“写单个”寄存器/线圈的通用实现，支持功能码 0x05（写单线圈）和 0x06（写单保持寄存器）。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="pdu">4 字节 PDU（地址 2 + 值 2），已按大端序填充。</param>
        /// <returns>
        /// <c>true</c> 表示从站正确应答，写入成功；<br/>
        /// <c>false</c> 表示收到异常响应或 CRC 校验失败。
        /// </returns>
        /// <remarks>内部调用 <see cref="TransactAsync"/> 完成异步串口/TCP 收发，线程安全。</remarks>
        private async Task<bool> WriteSingleAsync(byte slaveAddress, byte[] pdu)
        {
            byte[] resp = await TransactAsync(slaveAddress, pdu);
            return resp.Length == 5 && BinaryConvert.BytesEqual(pdu, resp);
        }

        /// <summary>
        /// 异步“写多个”寄存器/线圈的通用实现，支持功能码 0x10（写多保持寄存器）和 0x0F（写多线圈）。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="pdu">已按协议格式准备好的 PDU：<br/>
        /// • 0x10：地址(2) + 数量(2) + 字节计数(1) + 数据域(n)。<br/>
        /// • 0x0F：地址(2) + 数量(2) + 字节计数(1) + 位数据域(n)。
        /// </param>
        /// <returns>
        /// <c>true</c> 表示从站正确应答，写入成功；<br/>
        /// <c>false</c> 表示收到异常响应、CRC 校验失败或参数错误。
        /// </returns>
        /// /// <remarks>
        /// 内部通过 <see cref="TransactAsync"/> 完成异步 RTU/TCP 收发，线程安全。
        /// </remarks>
        private async Task<bool> WriteMultiAsync(byte slaveAddress, byte[] pdu)
        {
            byte[] resp = await TransactAsync(slaveAddress, pdu);//返回 功能码1+寄存器地址2+数量2
            return resp.Length == 5 &&
                   BinaryConvert.BytesEqual(BinaryConvert.GetBytes(pdu, 0, 5), resp);
        }

        /// <summary>
        /// 异步执行一次完整的 Modbus 事务（主站请求 → 从站响应 → CRC 校验）。
        /// 支持串口/RTU 模式；功能码、数据域由调用方指定。
        /// </summary>
        /// <param name="slaveAddress">从站地址（1–247）。</param>
        /// <param name="pdu">协议数据单元（不含地址/CRC）。</param>
        /// <returns>完整的响应帧（地址 + 功能码 + 数据域 + CRC）。</returns>
        /// <exception cref="InvalidDataException">CRC 校验失败。</exception>
        /// <exception cref="InvalidOperationException">收到 Modbus 异常响应帧。</exception>
        /// <item>帧格式：地址(1) + PDU(n) + CRC(2)，高字节在前。</item>
        private async Task<byte[]> TransactAsync(byte slaveAddress, byte[] pdu)
        {

            /* 1. 计算整帧长度 = 地址(1) + PDU(n) + CRC(2) */
            int requestLength = 1 + pdu.Length + 2;
            byte[] request = new byte[requestLength];
            request[0] = slaveAddress;// 地址
            Buffer.BlockCopy(pdu, 0, request, 1, pdu.Length);// 把 PDU 复制到帧内
                                                             //Array.Copy(pdu, 0, frame, 1, pdu.Length);

            /* 3. 计算 CRC（低字节在前）并追加到帧尾 */
            byte[] crcLH = CRC16Helper.CRC16LH(request, requestLength - 2);
            BinaryConvert.WriteByteArray(request, requestLength - 2, crcLH);

            /* 4. 日志：方便抓包调试 */
            //Logger.Info(LogType.Frame, $"TX:{BitConverter.ToString(frame)}");

            /* 7. 串口锁：保证并发安全，一次只能一个事务 */
            using (await Lock.LockAsync())// 不传 token = 永不取消
            {
                /* 8. 清空接收缓冲，避免旧数据干扰 */
                SerialPort.DiscardInBuffer();
                /* 9. 真正发送帧 */
                await SerialPort.BaseStream.WriteAsync(request, 0, requestLength);

                /* 12. 准备接收缓冲区 */
                byte[] buffer = new byte[256];
                /* 13. 用 MemoryStream 拼接所有收到的字节 */
                using (var ms = new System.IO.MemoryStream())
                {

                    while (true)
                    {
                        /* 16. 有数据才读，避免空读阻塞 */
                        if (SerialPort.BytesToRead > 0)
                        {
                            int read = await SerialPort.BaseStream.ReadAsync(buffer, 0, buffer.Length);
                            await ms.WriteAsync(buffer, 0, read);
                        }
                        else
                        {

                            //最少要3个字节才能判断功能码和长度
                            if (ms.Length >= 3)
                            {
                                byte[] tem = ms.ToArray();
                                int count = tem[2];//字节数
                                int total = 3 + count + 2;//总字节数=地址1+功能码1+字节数1+数据count+CRC2
                                if (ms.Length >= total) break;
                            }



                        }
                    }
                    /* 20. 把整帧数据拿出来 */
                    byte[] response = ms.ToArray();
                    //Logger.Info(LogType.Frame, $"RX:{BitConverter.ToString(response)}");
                    FrameReceived?.Invoke(new ModbusAdu()
                    {
                        RecordTime=DateTime.Now,
                        Request = request.ToList(),
                        Response = response.ToList()
                    });
                    /* 20.5 防御：从站无响应 */
                    if (response.Length == 0)
                        throw new InvalidDataException("从站无响应 - 未收到任何字节");
                    if (response.Length < 3)          // 最短合法帧也要 3 字节（Addr+Func+CRC）
                        throw new InvalidDataException($"帧长度不足 3，实际：{response.Length}");
                    /* 21. CRC 校验 */
                    if (!CRC16Helper.ValidateCRC(response))
                        throw new InvalidDataException("CRC 校验失败");
                    /* 22. 检测异常响应帧（功能码最高位被置 1）*/
                    if ((response[1] & 0x80) != 0)
                        throw new InvalidOperationException($"Modbus 异常码: 0x{response[2]:X2}");
                    /* 23. 一切正常，返回完整响应 */
                    //return response;

                    //根据功能码返回不同的数据
                    switch (pdu[0])
                    {
                        case 0x01:
                        case 0x02:
                        case 0x03:
                        case 0x04:
                            /*返回 字节数据*/
                            int dataLen = response[2];
                            byte[] data = new byte[dataLen];
                            Buffer.BlockCopy(response, 3, data, 0, dataLen);
                            return data;

                        case 0x05:
                        case 0x06:
                        case 0x0F:
                        case 0x10:
                            /*返回 功能码1+地址2+数量/值2，共 5 字节*/
                            byte[] result = new byte[5];
                            Buffer.BlockCopy(response, 1, result, 0, 5);
                            return result;
                        default:
                            return response;
                    }

                }
            }

        }

        




    }
}
