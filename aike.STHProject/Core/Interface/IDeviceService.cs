using aike.STHProject.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    public interface IDeviceService
    {
        bool IsConnected { get; }
        ResultHelper<bool> Connect();
        ResultHelper<bool> Disconnect();

        Task<ResultHelper<bool[]>> ReadCoilsAsync(byte slaveAddress, ushort startAdress, ushort quantity);

        Task<ResultHelper<bool[]>> ReadInputsAsync(byte slaveAddress, ushort startAdress, ushort quantity);

        Task<ResultHelper<byte[]>> ReadHoldingRegistersAsync(byte slaveAddress, ushort startAdress, ushort quantity);

        Task<ResultHelper<byte[]>> ReadInputRegistersAsync(byte slaveAddress, ushort startAdress, ushort quantity);

        Task<ResultHelper<bool>> WriteSingleCoilAsync(byte slaveAddress, ushort startAdress, bool value);

        Task<ResultHelper<bool>> WriteSingleRegisterAsync(byte slaveAddress, ushort startAdress, ushort value);

        Task<ResultHelper<bool>> WriteMultipleCoilsAsync(byte slaveAddress, ushort startAdress, bool[] values);

        Task<ResultHelper<bool>> WriteMultipleRegistersAsync(byte slaveAddress, ushort startAdress, ushort[] values);

    }
}
