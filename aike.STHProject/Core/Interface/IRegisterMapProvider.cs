using aike.STHProject.Core.Mappers;
using aike.STHProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    /// <summary>
    /// RegisterMap数据存档的类型
    /// </summary>
    public interface IRegisterMapProvider
    {
        /// <summary>
        /// 插入一批RegisterMap数据
        /// </summary>
        /// <param name="batch"></param>
        void InsertBatch(List<RegisterMap> batch);

        /// <summary>
        /// 读取分页RegisterMap数据，支持跨天查询
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="tagPattern"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        List<RegisterMap> QueryPage(DateTime start, DateTime end, string tagPattern, int page, int pageSize);
    }
}
