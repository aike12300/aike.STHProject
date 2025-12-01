using aike.STHProject.Core.Mappers;
using aike.STHProject.Models;
using aike.STHProject.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    /// <summary>
    /// RegisterMap存档启动、停止及查询数据
    /// </summary>
    public interface IRegisterMapArchive
    {
        /// <summary>
        /// 启动RegisterMap数据存档
        /// </summary>
        void Start();

        /// <summary>
        /// 停止RegisterMap数据存档
        /// </summary>
        void Stop();

        /// <summary>
        /// 分页查询RegisterMap数据
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="tagPattern"></param>
        /// <param name="pageIndex"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        ResultHelper<List<RegisterMap>> QueryPage(DateTime start, DateTime end, string tagPattern, int pageIndex, int pageSize);
    }
}
