using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Mappers;
using aike.STHProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.HistoryArchive
{
    /// <summary>
    /// SQLite、Access和CSV多类型实现
    /// </summary>
    public class RegisterMapMultiProvider : IRegisterMapProvider
    {
        private IRegisterMapProvider Sqlite { get; }
        //private IRegisterMapProvider Access { get; }
        private IRegisterMapProvider CSV { get; }

        /// <summary>
        /// 初始化多类型实现
        /// </summary>
        /// <param name="sqlite"></param>
        /// <param name="csv"></param>
        public RegisterMapMultiProvider(IRegisterMapProvider sqlite, IRegisterMapProvider csv)
        {
            Sqlite = sqlite;
            //Access = access;
            CSV = csv;
        }

        /// <summary>
        /// 插入一批RegisterMap数据
        /// </summary>
        /// <param name="batch"></param>
        public void InsertBatch(List<RegisterMap> batch)
        {
            Sqlite.InsertBatch(batch);
            //Access.InsertBatch(batch);
            CSV.InsertBatch(batch);
        }

        /// <summary>
        /// 读取分页RegisterMap数据，支持跨天查询
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="tagPattern"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<RegisterMap> QueryPage(DateTime start, DateTime end, string tagPattern, int page, int pageSize)
        {
            return Sqlite.QueryPage(start, end, tagPattern, page, pageSize);
        }
    }
}
