using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;


namespace aike.STHProject.Infrastructure.FileSystem
{
    /// <summary>
    /// 轻量级 INI 文件读写器，仅依赖 Win32 API，零第三方库。
    /// 1、读/写单个键值  
    /// 2、枚举所有节名、键名  
    /// 3、自动创建目录
    /// </summary>
    public class IniHelper
    {
        #region API函数声明
        [DllImport("kernel32.dll", CharSet = CharSet.Auto)]
        private static extern long WritePrivateProfileString(string section, string key, string value, string filePath);

        [DllImport("kernel32", CharSet = CharSet.Auto)]
        private static extern long GetPrivateProfileString(string section, string key, string defaultValue, StringBuilder retVal, int size, string filePath);

        [DllImport("kernel32", CharSet = CharSet.Ansi)]
        private static extern uint GetPrivateProfileStringA(string section, string key, string defaultValue, byte[] retVal, int size, string filePath);

        #endregion


        static List<string> _sections = new List<string>();//节名或键名
        static byte[] _buffer = new byte[65536];//原始数据

        private const int BUFFER_SIZE = 1024;

        /// <summary>
        /// 获取所有节名Section
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static List<string> GetSections(string filePath)
        {

            _sections.Clear();
            uint length = GetPrivateProfileStringA(null, null, null, _buffer, _buffer.Length, filePath);

            //int j = 0;
            //for (int i = 0; i < length; i++)
            //{
            //    if (_buffer[i] == 0)
            //    {
            //        _sections.Add(Encoding.Default.GetString(_buffer, j, i - j));
            //        j = i + 1;
            //    }
            //}

            //// 添加最后一个节名（如果存在）
            //if (j < length)
            //{
            //    _sections.Add(Encoding.Default.GetString(_buffer, j, (int)(length - j)));
            //}

            return ParseNullTerminated(_buffer, length);
        }

        /// <summary>
        /// 获取所有键名Key
        /// </summary>
        /// <param name="SectionName"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static List<string> GetKeys(string filePath, string SectionName)
        {

            _sections.Clear();
            uint length = GetPrivateProfileStringA(SectionName, null, null, _buffer, _buffer.Length, filePath);

            return ParseNullTerminated(_buffer, length);
        }

        /// <summary>
        /// 把 0 分隔的 byte 数组拆成 List<string>
        /// </summary>
        private static List<string> ParseNullTerminated(byte[] buf, uint len)
        {
            var list = new List<string>();
            int start = 0;
            for (int i = 0; i < len; i++)
            {
                if (buf[i] == 0)
                {
                    if (i > start)
                        list.Add(Encoding.Default.GetString(buf, start, i - start));
                    start = i + 1;
                }
            }
            return list;
        }



        /// <summary>
        /// 读取字符串（带默认值）
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="defaultValue"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static string GetValue(string filePath, string section, string key, string defaultValue)
        {
            StringBuilder sb = new StringBuilder(BUFFER_SIZE);
            GetPrivateProfileString(section, key, defaultValue, sb, sb.Capacity, filePath);
            return sb.ToString().Trim();

        }
        /// <summary>
        /// 泛型读取：支持 byte/int/bool/enum 等
        /// </summary>
        public static T GetValue<T>(string filePath, string section, string key, T defaultValue)
        {
            string str = GetValue(filePath, section, key, defaultValue?.ToString());
            return (T)Convert.ChangeType(str, typeof(T));

        }

        /// <summary>
        /// 写入字符串；文件目录不存在则自动创建
        /// </summary>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public static bool SetValue(string filePath, string section, string key, string value)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(filePath));
            return WritePrivateProfileString(section, key, value, filePath) != 0;

        }
        /// <summary>
        /// 写入字符串
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="section"></param>
        /// <param name="key"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        public static bool SetValue<T>(string filePath, string section, string key, T value)
        {

            return SetValue(filePath, section, key, value?.ToString());

        }
        /// <summary>
        /// 保存对象到指定节，属性名作为键名，属性值作为键值，
        /// 反射实现，支持基本类型和字符串，泛型版
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="section"></param>
        /// <param name="obj"></param>
        public static void Save<T>(string filePath, string section, T obj)
        {
            //反射拿到 T 的所有公共属性
            foreach (var p in typeof(T).GetProperties())
            {
                SetValue(filePath, section, p.Name, p.GetValue(obj)?.ToString());
            }
        }
        /// <summary>
        /// 读取指定节到对象，属性名作为键名，属性值作为键值，过滤只读属性，
        /// 反射实现，支持基本类型和字符串，泛型版
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="filePath"></param>
        /// <param name="section"></param>
        /// <returns></returns>
        public static T Read<T>(string filePath, string section) where T : new()
        {
            var obj = new T();//先 new 出来，再往里填值
            foreach (var p in typeof(T).GetProperties(BindingFlags.Public | BindingFlags.Instance).Where(p => p.CanWrite)) //只写可写属性，跳过只读
            {
                //读字符串
                var strVal = GetValue(filePath, section, p.Name, p.GetValue(obj)?.ToString());
                //目标类型
                Type targetType = p.PropertyType;
                //可空类型要解开
                Type underlyingType = Nullable.GetUnderlyingType(targetType) ?? targetType;
                //枚举要特殊处理
                if (underlyingType.IsEnum)
                {
                    p.SetValue(obj, Enum.Parse(underlyingType, strVal));
                    continue;
                }
                //普通类型
                p.SetValue(obj, Convert.ChangeType(strVal, underlyingType));
            }
            return obj;
        }
    }
}
