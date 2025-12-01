using aike.STHProject.Core.Mappers;
using aike.STHProject.Core.Models;
using aike.STHProject.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    /// <summary>
    /// 寄存器映射数据及对象
    /// </summary>
    public interface IRegisterMap
    {
        /// <summary>
        /// 根据标签名获取寄存器映射行；找不到返回 null。
        /// 线程安全：由实现方保证。
        /// </summary>
        RegisterMap TryGetMap(string tagName);

        /// <summary>
        /// 标签地址块（区域）
        /// </summary>
        IReadOnlyList<RegisterMapBlock> Blocks { get; }

        /// <summary>
        /// 标签映射集合
        /// </summary>
        IReadOnlyList<RegisterMap> Maps { get; }

        /// <summary>
        /// 寄存器标签值更新事件（用于历史数据存档）
        /// </summary>
        event Action<RegisterMap> RegisterMapChanged;


    }
}
