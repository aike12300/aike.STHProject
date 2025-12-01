using aike.STHProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    /// <summary>
    /// MoudbusADU格式存档
    /// </summary>
    public interface IModbusAduProvider
    {
        /// <summary>
        /// 批量写入数据库
        /// </summary>
        /// <param name="modbusAdus"></param>
        void InsertBatch(List<ModbusAdu> modbusAdus);
    }
}
