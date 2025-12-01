using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace DataConverter
{
    /// <summary>
    /// 位转换
    /// </summary>
    public sealed class BinaryConvert
    {
        #region 解构整数

        /// <summary>
        /// 解析无符号16位整数为高低字节
        /// </summary>
        /// <param name="value"></param>
        /// <param name="highByte"></param>
        /// <param name="lowByte"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ToBytes(ushort value, out byte highByte, out byte lowByte)
        {
            highByte = (byte)(value >> 8);//高字节
            lowByte = (byte)(value & 0xFF);//低字节
        }

        /// <summary>
        /// 解析有符号16位整数为高低字节
        /// </summary>
        /// <param name="value"></param>
        /// <param name="highByte"></param>
        /// <param name="lowByte"></param>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ToBytes(short value, out byte highByte, out byte lowByte)
        {
            highByte = (byte)(value >> 8);//高字节
            lowByte = (byte)(value & 0xFF);//低字节
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ToBytes(int value, out byte a, out byte b, out byte c, out byte d)
        {
            d = (byte)value;
            c = (byte)(value >> 8);
            b = (byte)(value >> 16);
            a = (byte)(value >> 24);
        }
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static void ToBytes(uint value, out byte a, out byte b, out byte c, out byte d)
        {
            d = (byte)value;
            c = (byte)(value >> 8);
            b = (byte)(value >> 16);
            a = (byte)(value >> 24);
        }
        #endregion

        #region BooleanArray

        /// <summary>
        /// 字节转换为布尔数组，默认 Bit0→result[0] … Bit7→result[7]。
        /// 若 highBitFirst=true，则 Bit7→result[0] … Bit0→result[7]。
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool[] ReadBoolArray(byte value, BitOrder order = BitOrder.LsbFirst)
        {
            bool[] result = new bool[8];

            for (int i = 0; i < 8; i++)
            {
                int bitIndex = order == BitOrder.LsbFirst ? i : (7 - i);// 要取的位号
                result[i] = ((value >> bitIndex) & 1) != 0;// 1=true, 0=false
            }

            return result;
        }

        /// <summary>
        /// 字节数组转换成 bool 数组，每个字节展开成 8 个位（默认低位在前）。
        /// Bit0 是字节的最低位，对应地址00，Bit7 是字节的最高位，对应地址07。
        /// </summary>
        public static bool[] ReadBoolArray(byte[] values, BitOrder order = BitOrder.LsbFirst)
        {
            if (values == null || values.Length == 0) return Array.Empty<bool>();

            bool[] result = new bool[values.Length * 8];

            for (int i = 0; i < values.Length; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    int bitIndex = order == BitOrder.LsbFirst ? j : (7 - j);   // 高位在前还是低位在前
                    result[i * 8 + j] = ((values[i] >> bitIndex) & 1) != 0;
                }
            }
            return result;
        }

        /// <summary>
        /// 无符号16位整数转换为布尔数组，默认低位在前
        /// </summary>
        /// <param name="value"></param>
        /// <param name="highBitFirst"></param>
        /// <returns></returns>
        public static bool[] ReadBoolArray(ushort value, BitOrder order = BitOrder.LsbFirst)
        {
            bool[] result = new bool[16];
            for (int i = 0; i < 16; i++)
            {
                int bitIndex = order == BitOrder.LsbFirst ? i : (15 - i);// 要取的位号
                result[i] = ((value >> bitIndex) & 1) != 0;// 1=true, 0=false
            }
            return result;
        }

        /// <summary>
        /// 单字节转 bool[8]，可指定位序。
        /// </summary>
        public static bool[] ReadBooleanArray(byte value, BitOrder order = BitOrder.LsbFirst)
        {
            bool[] result = new bool[8];
            byte mask = order == BitOrder.LsbFirst
                ? (byte)0b0000_0001// 从最低位开始
                : (byte)0b1000_0000;// 从最高位开始

            for (int i = 0; i < 8; i++)
            {
                result[i] = (value & mask) != 0;
                mask = order == BitOrder.LsbFirst
                    ? (byte)(mask << 1) // 低→高，灯往左走
                    : (byte)(mask >> 1);// 高→低，灯往右走
            }
            return result;
        }

        /// <summary>
        /// 字节数组转 bool[]，长度自动扩 8 倍。
        /// </summary>
        public static bool[] ReadBooleanArray(byte[] values, BitOrder order = BitOrder.LsbFirst)
        {
            if (values == null || values.Length == 0) return Array.Empty<bool>();

            bool[] bits = new bool[values.Length * 8];
            byte maskBase = order == BitOrder.LsbFirst
                ? (byte)0b0000_0001
                : (byte)0b1000_0000;

            for (int i = 0; i < values.Length; i++)
            {
                byte mask = maskBase;
                int baseIdx = i * 8;

                for (int j = 0; j < 8; j++)
                {
                    bits[baseIdx + j] = (values[i] & mask) != 0;
                    mask = order == BitOrder.LsbFirst
                        ? (byte)(mask << 1)
                        : (byte)(mask >> 1);
                }
            }
            return bits;
        }

        /// <summary>
        /// ushort 转 bool[16]，零分配。
        /// </summary>
        public static bool[] ReadBooleanArray(ushort value, BitOrder order = BitOrder.LsbFirst)
        {
            bool[] result = new bool[16];
            ushort mask = order == BitOrder.LsbFirst
                ? (ushort)0b0000_0000_0000_0001
                : (ushort)0b1000_0000_0000_0000;

            for (int i = 0; i < 16; i++)
            {
                result[i] = (value & mask) != 0;
                mask = order == BitOrder.LsbFirst
                    ? (ushort)(mask << 1)
                    : (ushort)(mask >> 1);
            }
            return result;
        }
        #endregion

        #region ByteArray
        /// <summary>
        /// 将布尔数组按位打包为大端字节序的比特字节数组（线圈/离散量 Modbus 格式）。
        /// </summary>
        /// <param name="bits">待打包的布尔数组，<c>true</c> 表示置位，<c>false</c> 表示清零。</param>
        /// <returns>打包后的字节数组；每个字节 8 位，低位在前，高位在后，长度 = ceil(bits.Length / 8)。</returns>
        /// <exception cref="ArgumentNullException"><paramref name="bits"/> 为 <see langword="null"/>。</exception>
        /// <exception cref="ArgumentOutOfRangeException">
        /// <paramref name="bits"/> 长度为 0 或超过 1968（Modbus 协议限制）。
        /// </exception>
        /// <example>
        /// <code>
        /// bool[] coils = { true, false, true, true };
        /// byte[] data = PackBits(coils); // 结果: { 0x0D } (二进制 0000 1101)
        /// </code>
        /// </example>
        public static byte[] GetBytes(bool[] Values, BitOrder order = BitOrder.MsbFirst, Endian16 endian = Endian16.BigEndian)
        {
            /*
            int byteLen = (Values.Length + 7) / 8;
            byte[] bytes = new byte[byteLen];
            for (int i = 0; i < Values.Length; i++)
                if (Values[i]) bytes[i / 8] |= (byte)(1 << (i % 8));
            return bytes;
            */

            if (Values == null) throw new ArgumentNullException(nameof(Values));
            if (Values.Length == 0 || Values.Length > 1968)
                throw new ArgumentOutOfRangeException(nameof(Values), "线圈数量必须在 1–1968 之间");

            int count = (Values.Length + 7) >> 3;//计算字节数，等价 /8 向上取整
            byte[] buffer = new byte[count];

            for (int i = 0; i < Values.Length; i++)
            {
                int bitIndex = order == BitOrder.MsbFirst
                    ? 7 - (i & 7)//Values[0] → byte[0] bit7 bit6 ... bit0
                    : (i & 7);//Values[0] → byte[0] bit0 bit1 ... bit7
                if (Values[i])
                    buffer[i >> 3] |= (byte)(1 << bitIndex);
            }
            if (endian == Endian16.BigEndian) Array.Reverse(buffer);
            return buffer;
        }

        /// <summary>
        /// 无符号16位整数转换为字节数组，指定大小端，默认大端
        /// </summary>
        /// <param name="value"></param>
        /// <param name="endian"></param>
        /// <returns></returns>
        public static byte[] GetBytes(ushort value, Endian16 endian = Endian16.BigEndian)
        {
            /*
            byte[] result = new byte[2];
            ToBytes(value, out byte highByte, out byte lowByte);
            if (endian == Endian16.LittleEndian)
            {

                result[0] = lowByte;
                result[1] = highByte;
            }
            else
            {
                result[0] = highByte;
                result[1] = lowByte;
            }
            return result;
            */
            var result = BitConverter.GetBytes(value);
            if (endian == Endian16.BigEndian) Array.Reverse(result);
            return result;
        }

        /// <summary>
        /// 无符号16位数组转换为字节数组，指定大小端
        /// </summary>
        /// <param name="values"></param>
        /// <param name="endian"></param>
        /// <returns></returns>
        public static byte[] GetBytes(ushort[] values, Endian16 endian = Endian16.BigEndian)
        {
            /*
            if (values == null || values.Length == 0)
            {
                return Array.Empty<byte>();
            }
            byte[] result = new byte[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                ToBytes(values[i], out byte highByte, out byte lowByte);
                if (endian == Endian16.LittleEndian)
                {

                    result[i * 2] = lowByte;
                    result[i * 2 + 1] = highByte;
                }
                else
                {
                    result[i * 2] = highByte;
                    result[i * 2 + 1] = lowByte;
                }
            }
            return result;
            */

            if (values == null || values.Length == 0)
            {
                return Array.Empty<byte>();
            }
            byte[] result = new byte[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                byte[] data = BitConverter.GetBytes(values[i]);//本机序：小端
                if (endian == Endian16.BigEndian) Array.Reverse(data);
                result[2 * i] = data[0];
                result[2 * i + 1] = data[1];
            }
            return result;
        }

        /// <summary>
        /// 有符号16位整数转换为字节数组，并指定大小短，默认大端
        /// </summary>
        /// <param name="value"></param>
        /// <param name="endian"></param>
        /// <returns></returns>
        public static byte[] GetBytes(short value, Endian16 endian = Endian16.BigEndian)
        {
            var result = BitConverter.GetBytes(value);
            if (endian == Endian16.BigEndian) Array.Reverse(result);
            return result;
        }

        /// <summary>
        /// 有符号16位数组转换为字节数组，指定大小端
        /// </summary>
        /// <param name="values"></param>
        /// <param name="endian"></param>
        /// <returns></returns>
        public static byte[] GetBytes(short[] values, Endian16 endian = Endian16.BigEndian)
        {
            if (values == null || values.Length == 0)
            {
                return Array.Empty<byte>();
            }
            byte[] result = new byte[values.Length * 2];
            for (int i = 0; i < values.Length; i++)
            {
                byte[] data = BitConverter.GetBytes(values[i]);//本机序：小端
                if (endian == Endian16.BigEndian) Array.Reverse(data);
                result[2 * i] = data[0];
                result[2 * i + 1] = data[1];
            }
            return result;
        }

        public static byte[] GetBytes(int value, Endian32 endian = Endian32.ABCD)
        {

            IntUint32Union data = default;
            data.Int = value;
            return GetBytes(data.UInt, endian);
        }
        public static byte[] GetBytes(uint value, Endian32 endian = Endian32.ABCD)
        {

            byte[] dcba = BitConverter.GetBytes(value);//本机序：小端
            switch (endian)
            {
                case Endian32.ABCD://大端
                    return new byte[] { dcba[3], dcba[2], dcba[1], dcba[0] };
                case Endian32.CDAB:
                    return new byte[] { dcba[1], dcba[0], dcba[3], dcba[2] };
                case Endian32.BADC:
                    return new byte[] { dcba[2], dcba[3], dcba[0], dcba[1] };
                case Endian32.DCBA:
                    return dcba;
                default:
                    return dcba;
            }
        }
        public static byte[] GetBytes(float value, Endian32 endian = Endian32.ABCD)
        {
            FloatUIntUnion data = default;
            data.Float = value;
            return GetBytes(data.UInt, endian);

        }

        /// <summary>
        /// 安全截取字节数组子段。
        /// </summary>
        /// <param name="source">原数组。</param>
        /// <param name="offset">起始下标。</param>
        /// <param name="count">要复制的长度。</param>
        /// <returns>新的子数组。</returns>
        public static byte[] GetBytes(byte[] source, int offset, int count)
        {
            if (source == null) throw new ArgumentNullException(nameof(source));
            if (offset < 0 || count < 0 || offset + count > source.Length)
                throw new ArgumentOutOfRangeException();

            byte[] destination = new byte[count];
            //Array.Copy(src, offset, dst, 0, count);
            Buffer.BlockCopy(source, offset, destination, 0, count);
            return destination;
        }

        public static int WriteByteArray(byte[] buffer, int offset, byte[] values)
        {
            if (values == null) throw new ArgumentNullException(nameof(values));
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));
            if (offset < 0 || offset > buffer.Length - values.Length)
                throw new ArgumentOutOfRangeException(nameof(offset), $"至少需要{values.Length}字节空间");

            //Array.Copy(values, 0, buffer, offset, values.Length);
            Buffer.BlockCopy(values, 0, buffer, offset, values.Length);
            return offset + values.Length;
        }
        public static int WriteByteArray(byte[] buffer, int offset, bool[] values, BitOrder order = BitOrder.MsbFirst)
            => WriteByteArray(buffer, offset, GetBytes(values, order));
        /// <summary>
        /// 把无符号16位整数以指定字节序写入到字节数组的指定位置
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="offset"></param>
        /// <param name="value"></param>
        /// <param name="endian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static int WriteByteArray(byte[] buffer, int offset, ushort value, Endian16 endian = Endian16.BigEndian)
            => WriteByteArray(buffer, offset, GetBytes(value, endian));

        public static int WriteByteArray(byte[] buffer, int offset, ushort[] values, Endian16 endian = Endian16.BigEndian)
            => WriteByteArray(buffer, offset, GetBytes(values, endian));

        public static int WriteByteArray(byte[] buffer, int offset, short value, Endian16 endian = Endian16.BigEndian)
            => WriteByteArray(buffer, offset, GetBytes(value, endian));

        public static int WriteByteArray(byte[] buffer, int offset, short[] values, Endian16 endian = Endian16.BigEndian)
            => WriteByteArray(buffer, offset, GetBytes(values, endian));
        public static int WriteByteArray(byte[] buffer, int offset, int value, Endian32 endian = Endian32.ABCD)
            => WriteByteArray(buffer, offset, GetBytes(value, endian));

        public static int WriteByteArray(byte[] buffer, int offset, uint value, Endian32 endian = Endian32.ABCD)
            => WriteByteArray(buffer, offset, GetBytes(value, endian));

        public static int WriteByteArray(byte[] buffeer, int offset, float value, Endian32 endian = Endian32.ABCD)
            => WriteByteArray(buffeer, offset, GetBytes(value, endian));

        /// <summary>
        /// 判断两个字节数组是否逐字节相等。
        /// </summary>
        /// <param name="a">第一个数组。</param>
        /// <param name="b">第二个数组。</param>
        /// <returns>
        /// <c>true</c>  - 两个数组均为 <see langword="null"/> 或长度相同且内容完全一致；<br/>
        /// <c>false</c> - 任一数组为 <see langword="null"/> 而另一不是，或长度不同，或存在任一位置值不同。
        /// </returns>
        /// <remarks>
        /// 采用逐字节比较，不做任何分配；适用于协议校验、CRC 验证等高频场景。
        /// </remarks>
        /// <example>
        /// <code>
        /// bool ok = BytesEqual(crcCalc, crcRecv);
        /// </code>
        /// </example>
        public static bool BytesEqual(byte[] a, byte[] b)
        {
            if (a == null || b == null || a.Length != b.Length) return false;
            for (int i = 0; i < a.Length; i++)
                if (a[i] != b[i]) return false;
            return true;
        }

        #endregion

        #region Int16/Int16Array

        #endregion

        #region UInt16/UInt16Array

        /// <summary>
        /// 将字节数组转换为无符号16位整数，指定起始位置和大小端，默认大端
        /// </summary>
        /// <param name="values"></param>
        /// <param name="offset"></param>
        /// <param name="endian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static ushort ReadUInt16(byte[] values, int offset = 0, Endian16 endian = Endian16.BigEndian)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));

            if (offset < 0 || values.Length - offset < 2)
                throw new ArgumentOutOfRangeException(nameof(values), "至少需要 2 字节空间");
            unchecked
            {
                return endian == Endian16.BigEndian
                     ? (ushort)((values[offset] << 8) | values[offset + 1])
                     : (ushort)(values[offset] | (values[offset + 1] << 8));
            }
        }

        /// <summary>
        /// 字节数组转换为无符号16位整数数组
        /// </summary>
        /// <param name="values"></param>
        /// <returns></returns>
        public static ushort[] ReadUInt16Array(byte[] values, int offset = 0, Endian16 endian = Endian16.BigEndian)
        {
            if (values == null)
                throw new ArgumentNullException(nameof(values));
            if (offset < 0 || values.Length - offset < 2 || (values.Length - offset) % 2 != 0)
                return Array.Empty<ushort>();// 剩余不足一个 ushort，直接返回空数组

            int count = (values.Length - offset) >> 1;// 等价 /2
            ushort[] result = new ushort[count];
            for (int i = 0; i < result.Length; i++)
            {
                int idx = offset + (i << 1);// 当前双字节起点
                int hi = values[idx];//高字节
                int lo = values[idx + 1];//低字节

                result[i] = endian == Endian16.BigEndian
                    ? (ushort)(hi << 8 | lo)
                    : (ushort)(lo << 8 | hi);

            }
            return result;
        }

        /// <summary>
        /// 读取字节数组指定位置的无符号16位整数，指定大小端，返回新的偏移位置
        /// </summary>
        /// <param name="buffer"></param>
        /// <param name="offset"></param>
        /// <param name="value"></param>
        /// <param name="endian"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        /// <exception cref="ArgumentOutOfRangeException"></exception>
        public static int ReadUInt16(byte[] buffer, int offset, out ushort value, Endian16 endian = Endian16.BigEndian)
        {
            if (buffer == null) throw new ArgumentNullException(nameof(buffer));
            if (offset < 0 || buffer.Length - offset < 2)
                throw new ArgumentOutOfRangeException(nameof(offset), "至少需要 2 字节空间");
            unchecked
            {
                value = endian == Endian16.LittleEndian
                    ? (ushort)(buffer[offset] | (buffer[offset + 1] << 8))
                    : (ushort)((buffer[offset] << 8) | buffer[offset + 1]);
            }
            return offset + 2;
        }
        #endregion







    }
}
