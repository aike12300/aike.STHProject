using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.ModbusADU
{
    /// <summary>
    /// MoudbusADU存档 多类型存档实现
    /// </summary>
    public class ModbusAduMultiProvider : IModbusAduProvider
    {
        /// <summary>
        /// 初始化ModbusADU存档类型
        /// </summary>
        /// <param name="csvProvider"></param>
        /// <param name="sqliteProvider"></param>
        public ModbusAduMultiProvider(IModbusAduProvider csvProvider,IModbusAduProvider sqliteProvider)
        {
            CsvProvider = csvProvider;
            SqliteProvider = sqliteProvider;
        }

        /// <summary>
        /// CSV类型
        /// </summary>
        public IModbusAduProvider CsvProvider { get; set; }
        /// <summary>
        /// Sqlite类型
        /// </summary>
        public IModbusAduProvider SqliteProvider {  get; set; }

        /// <summary>
        /// 批量插入ModbusADU数据
        /// </summary>
        /// <param name="modbusAdus"></param>
        public void InsertBatch(List<ModbusAdu> modbusAdus)
        {
            CsvProvider.InsertBatch(modbusAdus);
            SqliteProvider.InsertBatch(modbusAdus);
        }
    }
}
