using aike.STHProject.Models;
using Microsoft.Data.Sqlite;
using SQLitePCL;
using System;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Mappers;
using aike.STHProject.Shared;

namespace aike.STHProject.Application.Services
{
    /// <summary>
    /// RegisterMap数据存档
    /// </summary>
    public class RegisterMapArchive : IRegisterMapArchive, IDisposable
    {
        /// <summary>
        /// RegisterMap数据存档初始化
        /// </summary>
        /// <param name="provider"></param>
        /// <param name="registerMap"></param>
        public RegisterMapArchive(IRegisterMapProvider provider, IRegisterMap registerMap)
        {

            Provider = provider;
            RegisterMap = registerMap;

            RegisterMap.RegisterMapChanged += RegisterMap_RegisterMapChanged;
        }

        /// <summary>
        /// RegisterMap实例
        /// </summary>
        private IRegisterMap RegisterMap { get; }


        /// <summary>
        /// RegisterMap数据存档实例
        /// </summary>
        public IRegisterMapProvider Provider { get; }
        /// <summary>
        /// 数据队列
        /// </summary>
        private Queue<RegisterMap> Queue { get; } = new Queue<RegisterMap>();

        /// <summary>
        /// 存档定时器
        /// </summary>
        private Timer Timer { get; set; }

        /// <summary>
        /// 同步锁
        /// </summary>
        private object Lock { get; } = new object();

        /// <summary>
        /// 启动定时存档（程序启动时调用一次）
        /// </summary>
        public void Start()
        {
            Timer = new Timer(
                callback: SaveToDisk,//时间到了要调用的方法
                state: null,//传给回调的自定义对象（这里不用）
                dueTime: 0,//首次触发延迟：0表示“立即”
                period: 10000);//之后每10s触发一次


        }
        /// <summary>
        /// 数据入队 事件响应方法
        /// </summary>
        /// <param name="map"></param>
        private void RegisterMap_RegisterMapChanged(RegisterMap map)
        {

            if (map == null || map.Unit == "占位") return;

            lock (Lock) Queue.Enqueue(map);

        }



        /// <summary>
        /// 停止定时存档（程序退出时调用一次）
        /// </summary>
        public void Stop()
        {
            Timer?.Dispose();

            RegisterMap.RegisterMapChanged -= RegisterMap_RegisterMapChanged;

            SaveToDisk(null);
        }


        /// <summary>
        /// 保存到RegisterMap数据库文件
        /// </summary>
        /// <param name="state"></param>
        private void SaveToDisk(object state)
        {
            List<RegisterMap> batch;
            lock (Lock)
            {
                batch = Queue.ToList();
                Queue.Clear();
            }
            if (batch.Count == 0) return;

            Provider.InsertBatch(batch);

        }


        /// <summary>
        /// 按页查询RegisterMap数据
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="tagPatten"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public ResultHelper<List<RegisterMap>> QueryPage(DateTime start, DateTime end, string tagPattern = null, int pageIndex = 1, int pageSize = 100)
        {
            try
            {
                var list = Provider.QueryPage(start, end, tagPattern, pageIndex, pageSize);
                return list != null
                    ? ResultHelper<List<RegisterMap>>.OK(list)
                    : ResultHelper<List<RegisterMap>>.Fail("查询RegisterMap数据失败！");
            }
            catch (Exception ex)
            {

                return ResultHelper<List<RegisterMap>>.Exception(ex);
            }

        }

        public void Dispose()
        {
            Timer?.Dispose();

            RegisterMap.RegisterMapChanged -= RegisterMap_RegisterMapChanged;
        }


    }
}
