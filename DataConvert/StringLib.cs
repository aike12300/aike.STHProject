using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataConverter
{
    public class StringLib
    {
        /// <summary>
        /// 布尔数组转换为字符，指定字符和分隔符
        /// </summary>
        /// <param name="values"></param>
        /// <param name="trueText"></param>
        /// <param name="falseText"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(bool[] values, string trueText = "1", string falseText = "0", string separator = ",")
        {
            if (values == null) return string.Empty;
            return string.Join(separator, values.Select(b => b ? trueText : falseText));
        }

        /// <summary>
        /// 字节数组转换为字符，指定是否十六进制和分隔符
        /// </summary>
        /// <param name="values"></param>
        /// <param name="hex"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(byte[] values, bool hex = false, string separator = ",")
        {
            if (values == null) return string.Empty;
            return string.Join(separator, values.Select(v => hex ? v.ToString("X2") : v.ToString()));
        }
        /// <summary>
        /// 无符号16位整数数组转换为字符，指定是否十六进制和分隔符
        /// </summary>
        /// <param name="values"></param>
        /// <param name="hex"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(ushort[] values, bool hex = false, string separator = ",")
        {
            if (values == null) return string.Empty;
            return string.Join(separator, values.Select(v => hex ? v.ToString("X4") : v.ToString()));
        }
        /// <summary>
        /// 有符号16位整数数组转换为字符，指定是否十六进制和分隔符
        /// </summary>
        /// <param name="values"></param>
        /// <param name="hex"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(short[] values, bool hex = false, string separator = ",")
        {
            if (values == null) return string.Empty;
            return string.Join(separator, values.Select(v => hex ? v.ToString("X4") : v.ToString()));
        }
        /// <summary>
        /// 无符号32位整数数组转换为字符，指定是否十六进制和分隔符
        /// </summary>
        /// <param name="values"></param>
        /// <param name="hex"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(uint[] values, bool hex = false, string separator = ",")
        {
            if (values == null) return string.Empty;
            return string.Join(separator, values.Select(v => hex ? v.ToString("X8") : v.ToString()));
        }
        /// <summary>
        /// 有符号32位整数数组转换为字符，指定是否十六进制和分隔符
        /// </summary>
        /// <param name="values"></param>
        /// <param name="hex"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(int[] values, bool hex = false, string separator = ",")
        {
            if (values == null) return string.Empty;
            return string.Join(separator, values.Select(v => hex ? v.ToString("X8") : v.ToString()));
        }
        /// <summary>
        /// 32位浮点数数组转换为字符，指定是否十六进制和分隔符
        /// </summary>
        /// <param name="values"></param>
        /// <param name="hex"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(float[] values, bool hex = false, string separator = ",")
        {
            if (values == null) return string.Empty;
            return string.Join(separator, values.Select(v => hex
            ? BitConverter.ToString(BitConverter.GetBytes(v)).Replace("-", "")
            : v.ToString()));
        }
        /// <summary>
        /// 64位浮点数数组转换为字符，指定是否十六进制和分隔符
        /// </summary>
        /// <param name="values"></param>
        /// <param name="hex"></param>
        /// <param name="separator"></param>
        /// <returns></returns>
        public static string ToString(double[] values, bool hex = false, string separator = ",")
        {
            if (values == null) return string.Empty;
            return string.Join(separator, values.Select(v => hex ?
            BitConverter.ToString(BitConverter.GetBytes(v)).Replace("-", "")
            : v.ToString()));
        }


        /* ---------- 1. Lambda 简洁版 ---------- */
        private string ToStringLambda(ushort[] values, bool hex = true, string separator = ",")
        {
            if (values == null) return string.Empty;

            return string.Join(separator, values.Select(v => hex ? v.ToString("X4") : v.ToString()));
        }

        /* ---------- 2. 循环基础版 ---------- */
        private string ToStringLoop(ushort[] values, bool hex = true, string separator = ",")
        {
            if (values == null) return string.Empty;

            var sb = new StringBuilder();
            for (int i = 0; i < values.Length; i++)
            {
                if (i > 0) sb.Append(separator);
                sb.Append(hex ? values[i].ToString("X4")
                              : values[i].ToString());
            }
            return sb.ToString();
        }
    }
}
