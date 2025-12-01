using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Mappers;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Models;
using aike.STHProject.Shared;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.HistoryArchive
{
    /// <summary>
    /// RegisterMap数据存档 CSV类型实现
    /// </summary>
    internal class RegisterMapCsvProvider : IRegisterMapProvider
    {
        /// <summary>
        /// 文件名
        /// </summary>
        private string FileName { get; } = $"RegisterMap_{DateTime.Now:yyyy-MM-dd}.csv";

        /// <summary>
        /// 文件路径
        /// </summary>
        private string FilePath { get; }

        /// <summary>
        /// 初始化CSV类型
        /// </summary>
        public RegisterMapCsvProvider()
        {

            FilePath = BuildFilePath();
        }

        /// <summary>
        /// 创建数据库文件路径
        /// </summary>
        /// <returns></returns>
        public string BuildFilePath()
        {
            Directory.CreateDirectory(ConfigFilePath.DBFolder);
            return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, ConfigFilePath.DBFolder, FileName);
        }

        /// <summary>
        /// 批量插入RegisterMap数据
        /// </summary>
        /// <param name="batch"></param>
        public void InsertBatch(List<RegisterMap> batch)
        {
            const int MAX_RETRY = 3;
            const int RETRY_DELAY_MS = 150;
            for (int i = 0; i < MAX_RETRY; i++)
            {
                try
                {
                    bool writeHeader = !File.Exists(FilePath) || new FileInfo(FilePath).Length == 0;

                    // 独占写（FileShare.Read 允许别的进程读，但不让写）
                    using (var fs = new FileStream(FilePath, FileMode.Append, FileAccess.Write, FileShare.Read))
                    using (var sw = new StreamWriter(fs, encoding: Encoding.UTF8))
                    {
                        if (writeHeader)
                        {
                            sw.WriteLine("RecordTime,NodePath,TagName,RegisterAddress,DataType,RawValue,EngineeringValue,Unit,Coefficient");
                        }
                        foreach (var row in batch)
                        {
                            sw.WriteLine($"{row.RecordTime:yyyy-MM-dd HH:mm:ss.fff},{row.NodePath},{row.TagName},{row.RegisterAddress}," +
                                $"{row.DataType},{row.RawValue},{row.EngineeringValue},{row.Unit},{row.Coefficient}");
                        }
                        sw.Flush();
                        return;
                    }
                }
                catch (IOException) when (i < MAX_RETRY - 1)
                {

                    Thread.Sleep(RETRY_DELAY_MS);
                }
            }

        }

        /// <summary>
        /// 按页查询RegisterMap数据
        /// </summary>
        /// <param name="start"></param>
        /// <param name="end"></param>
        /// <param name="tagPattern"></param>
        /// <param name="page"></param>
        /// <param name="pageSize"></param>
        /// <returns></returns>
        public List<RegisterMap> QueryPage(DateTime start, DateTime end, string tagPattern, int page, int pageSize)
        {
            var result = new List<RegisterMap>();
            var files = Directory.GetFiles(ConfigFilePath.DBFolder, "RegisterMap_*.csv")
            .Where(f =>
            {
                var fileName = Path.GetFileNameWithoutExtension(f);

                if (!DateTime.TryParseExact(fileName.Substring("RegisterMap_".Length),
                    "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime fileDate))
                    return false;
                return fileDate >= start.Date && fileDate <= end.Date;
            })
            .ToList();
            foreach (var file in files)
            {
                using (var reader = new StreamReader(file, encoding: Encoding.UTF8))
                {
                    string line = null;
                    int index = 1;
                    while ((line = reader.ReadLine()) != null)
                    {
                        if (line.StartsWith("RecordTime")) continue; // skip header

                        var parts = line.Split(',');
                        if (parts.Length != 9) continue;

                        var tag = parts[2];
                        if (!string.IsNullOrEmpty(tagPattern) && !tag.Contains(tagPattern)) continue;

                        result.Add(new RegisterMap
                        {
                            SerialNumber = index++,
                            RecordTime = DateTime.Parse(parts[0]),
                            NodePath = parts[1],
                            TagName = parts[2],
                            RegisterAddress = (ushort)int.Parse(parts[3]),
                            DataType = parts[4],
                            RawValue = parts[5],
                            EngineeringValue = parts[6],
                            Unit = parts[7],
                            Coefficient = double.Parse(parts[8])
                        });
                    }
                }

            }
            return result.Skip((page - 1) * pageSize).Take(pageSize).ToList();
        }
    }
}
