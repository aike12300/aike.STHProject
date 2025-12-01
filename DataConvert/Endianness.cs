using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataConverter
{
    /// <summary>
    /// 16位数据大小端
    /// </summary>
    public enum Endian16
    {
        /// <summary>
        /// 小端
        /// </summary>
        LittleEndian,

        /// <summary>
        /// 大端
        /// </summary>
        BigEndian,
    }

    /// <summary>
    /// 32位数据大小端
    /// </summary>
    public enum Endian32
    { 
        ABCD,//Big-Endian
        CDAB,//Little-Endian
        BADC,//Big-Endian Word-Swapped
        DCBA,//Little-Endian Word-Swapped
    }

    public enum BitOrder
    {
        /// <summary>
        /// 低位在前（默认）Bit0 → 数组[0]
        /// </summary>
        LsbFirst,// 0 1 2 3 4 5 6 7
        /// <summary>
        /// 高位在前（反转）Bit7/15 → 数组[0]
        /// </summary>
        MsbFirst,// 7 6 5 4 3 2 1 0
    }
}
