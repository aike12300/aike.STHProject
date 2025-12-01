using System;
using System.Collections.Generic;
using System.IO.Ports;
using System.Linq;
using System.Management;
using System.Runtime.CompilerServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace aike.STHProject.Shared
{
    /// <summary>
    /// 串口参数工具类，用于获取串口基本参数及设备站地址
    /// </summary>
    public class SerialPortHelper
    {
        private static Lazy<IReadOnlyList<string>> PortNames { get; set; } =
            new Lazy<IReadOnlyList<string>>(GetPortNameCore, System.Threading.LazyThreadSafetyMode.ExecutionAndPublication);



        #region 对外只读属性
        /// <summary>
        /// 串口号，带描述信息
        /// </summary>
        public static IReadOnlyList<string> PortNamesWithDescription => PortNames.Value;
        /// <summary>
        /// 波特率
        /// </summary>
        public static IReadOnlyList<int> BaudRates { get; } =
            new int[] { 300, 600, 1200, 2400, 4800, 9600, 14400, 19200, 38400, 57600, 115200 };
        /// <summary>
        /// 数据位
        /// </summary>
        public static IReadOnlyList<byte> DataBits { get; } =
            new byte[] { 5, 6, 7, 8 };
        /// <summary>
        /// 校验位
        /// </summary>
        public static IReadOnlyList<Parity> Parities { get; } =
            (Parity[])Enum.GetValues(typeof(Parity)); //Enum.GetValues(typeof(Parity)).Cast<Parity>().ToList();
        /// <summary>
        /// 停止位
        /// </summary>
        public static IReadOnlyList<StopBits> StopBits { get; } =
           (StopBits[])Enum.GetValues(typeof(StopBits));
        /// <summary>
        /// 从站地址
        /// </summary>
        public static IReadOnlyList<byte> SlaveAddresses { get; } = CreateRange(1, 20);

        /// <summary>
        /// 生成指定范围的字节数组
        /// </summary>
        /// <param name="start"></param>
        /// <param name="count"></param>
        /// <returns></returns>
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static byte[] CreateRange(int start, int count)
        {
            var array = new byte[count];
            for (int i = 0; i < count; i++)
            {
                array[i] = (byte)(start + i);
            }
            return array;
        }


        #endregion

        #region 获取串口带描述

        /// <summary>
        /// 获取带描述的串口名称
        /// </summary>
        /// <returns></returns>
        private static IReadOnlyList<string> GetPortNameCore()
        {
            var rawPorts = SerialPort.GetPortNames();
            var friendlyDict = GetFriendlyNameMapping();

            var list = new List<string>(rawPorts.Length);
            foreach (var rawPort in rawPorts)
            {
                friendlyDict.TryGetValue(rawPort, out var description);
                list.Add($"{rawPort} ({description ?? "No Description"})");
            }
            return list.AsReadOnly();
        }
        /// <summary>
        /// 获取串口名和描述映射
        /// </summary>
        /// <returns></returns>
        private static Dictionary<string, string> GetFriendlyNameMapping()
        {
            try
            {
                using (var searcher = new ManagementObjectSearcher("SELECT Name FROM Win32_PnPEntity WHERE Name LIKE '%(COM%'"))
                {
                    var dict = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

                    foreach (ManagementBaseObject mo in searcher.Get())
                    {
                        var full = mo["Name"]?.ToString();
                        if (string.IsNullOrEmpty(full)) continue;

                        var match = Regex.Match(full, @"(COM\d+)");
                        if (!match.Success) continue;

                        dict[match.Groups[1].Value] = full;
                    }
                    return dict;
                }

            }
            catch (Exception)
            {

                return new Dictionary<string, string>();
            }
        }
        #endregion
    }
}
