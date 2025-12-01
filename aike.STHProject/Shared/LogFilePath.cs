using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Shared
{
    public static class LogFilePath
    {
        public static string Level { get; set; } = "Info";
        public static string LogFileDirectory { get; set; } = "Logs";

        public static int TxtLogFileSize { get; set; } = 5;
        public static string TxtLogFilePath => BuildTxtLogFilePath();

        private static string BuildTxtLogFilePath()
        {
            string txtLogFileName = $"AppLog_{DateTime.Now:yyyyMMdd}.log";
            string txtLogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogFileDirectory, txtLogFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(txtLogFilePath));
            return txtLogFilePath;
        }

        public static string AccessLogFilePath => BuildAccessLogFilePath();

        private static string BuildAccessLogFilePath()
        {
            string accessLogFileName = $"AppLog_{DateTime.Now:yyyyMMdd}.accdb";
            string accessLogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogFileDirectory, accessLogFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(accessLogFilePath));
            return accessLogFilePath;
        }

        public static string CsvLogFilePath => BuildCsvLogFilePath();

        private static string BuildCsvLogFilePath()
        {
            string accessLogFileName = $"AppLog_{DateTime.Now:yyyyMMdd}.csv";
            string accessLogFilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, LogFileDirectory, accessLogFileName);
            Directory.CreateDirectory(Path.GetDirectoryName(accessLogFilePath));
            return accessLogFilePath;
        }
    }
}
