using aike.STHProject.Core.Mappers;
using aike.STHProject.Infrastructure.ObjectTree;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    /// <summary>
    /// 对象数标签
    /// </summary>
    public interface ITagManager
    {
        /// <summary>
        /// 获取标签值
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="name"></param>
        /// <returns></returns>
        T GetTagValue<T>(string name);

        /// <summary>
        /// 设定标签值
        /// </summary>
        /// <param name="name"></param>
        /// <param name="value"></param>
        /// <param name="value2"></param>
        void SetTagValue(string name, object value,object value2);

        /// <summary>
        /// 获取节点
        /// </summary>
        /// <param name="name"></param>
        /// <returns></returns>
        TagNode GetTreeNode(string name);


        

        
    }
}
