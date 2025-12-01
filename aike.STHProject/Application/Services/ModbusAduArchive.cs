using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Application.Services
{
    /// <summary>
    /// ModbusADU(报文）数据存档
    /// </summary>
    public class ModbusAduArchive:IModbusAduArchive
    {
        /// <summary>
        /// ModbusADU数据存档初始化
        /// </summary>
        /// <param name="modbusClient"></param>
        /// <param name="provider"></param>
        public ModbusAduArchive(IModbusClient modbusClient, IModbusAduProvider provider)
        {
            ModbusClient = modbusClient;
            Provider = provider;
            ModbusClient.FrameReceived += ModbusClient_FrameReceived;
        }

        /// <summary>
        /// Modbus客户端
        /// </summary>
        private IModbusClient ModbusClient { get; }
        /// <summary>
        /// 存档类型
        /// </summary>
        private IModbusAduProvider Provider { get; }
        /// <summary>
        /// 定时器
        /// </summary>
        private System.Threading.Timer Timer { get; set; }

        /// <summary>
        /// 队列
        /// </summary>
        private Queue<ModbusAdu> Queue { get; } = new Queue<ModbusAdu>();

        /// <summary>
        /// 线程锁
        /// </summary>
        private object Lock { get; } = new object();

        /// <summary>
        /// 数据入队 事件响应方法
        /// </summary>
        /// <param name="modbusADU"></param>
        private void ModbusClient_FrameReceived(ModbusAdu modbusADU)
        {
            lock (Lock)
            {
                Queue.Enqueue(modbusADU);
            }
        }

        /// <summary>
        /// 启动
        /// </summary>
        public void Start()
        {
            Timer = new System.Threading.Timer(SaveToDisk, null, 0, 10000);
        }
        /// <summary>
        /// 保存数据-定时回调
        /// </summary>
        /// <param name="state"></param>
        private void SaveToDisk(object state)
        {
            List<ModbusAdu> batch;
            lock (Lock)
            {
                batch = Queue.ToList();
                Queue.Clear();
            }
            if (batch.Count == 0) return;
            Provider.InsertBatch(batch);

        }

        
        /// <summary>
        /// 停止
        /// </summary>
        public void Stop()
        {
            Timer?.Dispose();
            ModbusClient.FrameReceived -= ModbusClient_FrameReceived;
            SaveToDisk(null);
        }

        
    }
}
