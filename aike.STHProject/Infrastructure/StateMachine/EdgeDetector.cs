using aike.STHProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using aike.STHProject.Core.Enums;
using aike.STHProject.Infrastructure.ObjectTree;
using System.Collections.Concurrent;

namespace aike.STHProject.Infrastructure.StateMachine
{
    /// <summary>
    /// 位边沿检测器
    /// </summary>
    public static class EdgeDetector
    {
        private static ConcurrentDictionary<string, bool> LastState { get; set; } =
            new ConcurrentDictionary<string, bool>(StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// 上升沿检测
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns></returns>
        public static bool RisingEdge(string key, bool current)
        {
            bool last = LastState.GetOrAdd(key, false);
            LastState[key] = current;
            return !last && current;//false->true
        }

        /// <summary>
        /// 下降沿检测
        /// </summary>
        /// <param name="tagName"></param>
        /// <returns></returns>
        public static bool FallingEdge(string key, bool current)
        {
            bool last = LastState.GetOrAdd(key, false);
            LastState[key] = current;
            return last && !current;//true->false
        }

        public static bool AnyEdge(string key, bool current)
            => RisingEdge(key, current) || FallingEdge(key, current);

        public static (bool rise, bool fall) Scan(string key, bool current)
        {
            bool last = LastState.GetOrAdd(key, false);
            LastState[key] = current;
            return (!last && current, last && !current);
        }

        /// <summary>
        /// 温度变化检测
        /// </summary>
        /// <param name="temperature"></param>
        /// <param name="thConfig"></param>
        /// <param name="lastZone"></param>
        /// <returns></returns>
        public static (TemperatureZone zone, bool changed) TemperatureChanged(double temperature, THConfig thConfig, TemperatureZone lastZone)
        {
            var zone = temperature >= thConfig.TemperatureAlarm
                ? TemperatureZone.Alarm
                : temperature >= thConfig.TemperatureSet + thConfig.TemperatureHys
                ? TemperatureZone.High
                : temperature <= thConfig.TemperatureSet - thConfig.TemperatureHys
                ? TemperatureZone.Low
                : TemperatureZone.Normal;
            return (zone, zone != lastZone);
        }
        /// <summary>
        /// 湿度变化检测
        /// </summary>
        /// <param name="humidity"></param>
        /// <param name="thConfig"></param>
        /// <param name="lastZone"></param>
        /// <returns></returns>
        public static (HumidityZone zone, bool changed) HumidityChanged(double humidity, THConfig thConfig, HumidityZone lastZone)
        {
            var zone = humidity >= thConfig.HumidityAlarm ? HumidityZone.Alarm :
                humidity >= thConfig.HumiditySet + thConfig.HumidityHys ? HumidityZone.High :
                humidity <= thConfig.HumiditySet - thConfig.HumidityHys ? HumidityZone.Low :
                HumidityZone.Normal;
            return (zone, zone != lastZone);
        }

    }
}
