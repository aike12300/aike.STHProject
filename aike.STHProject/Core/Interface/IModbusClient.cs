using aike.STHProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    public interface IModbusClient
    {
        bool IsConnected { get; }
        void Connect();
        void Disconnect();

        Task<bool[]> ReadCoilsAsync(byte slaveAddress, ushort startAdress, ushort quantity);

        Task<bool[]> ReadInputsAsync(byte slaveAddress, ushort startAdress, ushort quantity);

        Task<byte[]> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAdress, ushort quantity);

        Task<byte[]> ReadInputRegistersAsync(byte slaveAddress, ushort startAdress, ushort quantity);

        Task<bool> WriteSingleCoilAsync(byte slaveAddress, ushort startAdress, bool value);

        Task<bool> WriteSingleRegisterAsync(byte slaveAddress, ushort startAdress, ushort value);

        Task<bool> WriteMultipleCoilsAsync(byte slaveAddress, ushort startAdress, bool[] values);

        Task<bool> WriteMultipleRegistersAsync(byte slaveAddress, ushort startAdress, ushort[] values);

        event Action<ModbusAdu> FrameReceived;

    }
}
