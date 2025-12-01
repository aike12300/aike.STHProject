using aike.STHProject.Core.Mappers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Models
{
    /// <summary>
    /// 连续 Modbus 地址块（读取优化用）
    /// 本质：一段连续寄存器地址 + 包含的所有映射行。
    /// 生命周期：InitializeObjectTree() 一次性生成，后续只读。
    /// </summary>
    public class RegisterMapBlock
    {
        /// <summary>
        /// 块起始寄存器地址（闭区间）
        /// </summary>
        public ushort StartAddress { get; set; }
        /// <summary>
        /// 块长度（寄存器个数）
        /// </summary>
        public ushort Length { get; set; }
        /// <summary>
        /// 本块内所有映射行（顺序与 Excel 一致）
        /// </summary>
        public List<RegisterMap> Maps { get; set; }
    }
}
