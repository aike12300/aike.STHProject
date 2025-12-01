using aike.STHProject.Core.Mappers;
using aike.STHProject.Application.Services;
using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure.StateMachine
{
    /// <summary>
    /// 规则工厂：只负责“状态→事件→条件→动作→下一状态”表，无状态、无硬件
    /// </summary>
    public class StateMachineRules
    {
        public StateMachineRules(ILogger logger, IDeviceService deviceService)
        {
            Logger = logger;
            DeviceService = deviceService;
            AddressMap = new AddressMap(0, 0, 0, 0);
            SlaveAddress = ConfigService.RootConfig.SerialPortConfig.SlaveAddress;
        }

        /// <summary>
        /// 设备通讯、数据服务
        /// </summary>
        private IDeviceService DeviceService { get; }

        /// <summary>
        /// 从站地址
        /// </summary>
        public byte SlaveAddress { get; }

        /// <summary>
        /// 地址映射
        /// </summary>
        private AddressMap AddressMap { get; }

        /// <summary>
        /// 日志
        /// </summary>
        private ILogger Logger { get; }


        /// <summary>
        /// 添加状态规则
        /// </summary>
        /// <param name="currentState"></param>
        /// <param name="deviceEvent"></param>
        /// <param name="condition"></param>
        /// <param name="action"></param>
        /// <param name="nextState"></param>
        /// <param name="description"></param>
        private void Add(
            Dictionary<DeviceState, List<DeviceRules>> rules,
            string description,
            DeviceState currentState,
            DeviceEvent deviceEvent,
            Func<bool> condition,
            Func<Task<bool>> action,
            DeviceState nextState
            )
        {
            if (!rules.ContainsKey(currentState))
                rules[currentState] = new List<DeviceRules>();

            rules[currentState].Add(new DeviceRules(description, deviceEvent, condition, action, nextState));
        }

        /// <summary>
        /// 创建状态机规则表
        /// </summary>
        /// <param name="service"></param>
        /// <param name="AddessMap"></param>
        /// <returns></returns>
        public Dictionary<DeviceState, List<DeviceRules>> BuildRules()
        {
            var rules = new Dictionary<DeviceState, List<DeviceRules>>();

            #region 手动操作

            Add(rules, "手动启动加热！",
                DeviceState.Idle,
                DeviceEvent.ManualTemperatureON,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilHeating, true);
                },
                DeviceState.Idle);
            Add(rules, "手动关闭加热！",
                DeviceState.Idle,
                DeviceEvent.ManualTemperatureOFF,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilHeating, false);
                },
                DeviceState.Idle);
            Add(rules, "手动启动通风！",
                DeviceState.Idle,
                DeviceEvent.ManualHumidityON,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilVentilating, true);
                },
                DeviceState.Idle);
            Add(rules, "手动关闭通风！",
                DeviceState.Idle,
                DeviceEvent.ManualHumidityOFF,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilVentilating, false);
                },
                DeviceState.Idle);
            #endregion

            #region 手动复位
            Add(rules, "手动复位加热警报！",
                DeviceState.Idle,
                DeviceEvent.ResetTemperatureAlarm,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilTemperatureAlarm, false);
                },
                DeviceState.Idle);
            Add(rules, "手动复位加热警报！",
                DeviceState.Idle,
                DeviceEvent.ResetHumidityAlarm,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilHumidityAlarm, false);
                },
                DeviceState.Idle);
            #endregion

            #region 自动运行
            Add(rules, "心跳已启动，已准备就绪！",
                DeviceState.Idle,
                DeviceEvent.AutoStart,
                () => true,
                async () =>
                {
                    await Task.Yield();
                    return true;
                },
                DeviceState.Running);
            Add(rules, "温度过低，开始加热！",
                DeviceState.Running,
                DeviceEvent.TemperatureLow,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilHeating, true);

                },
                DeviceState.Running);

            Add(rules, "温度过高，停止加热！",
                DeviceState.Running,
                DeviceEvent.TemperatureHigh,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilHeating, false);

                },
                DeviceState.Running);
            Add(rules, "温度过高预警！",
                DeviceState.Running,
                DeviceEvent.TemperatureAlarm,
                () => true,
                async () =>
                {
                    //报警处理
                    Logger.Warning(LogType.Control, $"温度过高预警：℃");//{_temperature}
                    return await SetCoil(AddressMap.CoilTemperatureAlarm, true);

                },
                DeviceState.Fault);
            Add(rules, "复位按钮已按下，停止预警！",
                DeviceState.Fault,
                DeviceEvent.ResetTemperatureAlarm,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilTemperatureAlarm, false);

                },
                DeviceState.Idle);

            Add(rules, "湿度过低，停止通风！",
                DeviceState.Running,
                DeviceEvent.HumidityLow,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilVentilating, false);

                },
                DeviceState.Running);
            Add(rules, "湿度过高，开始通风！",
                DeviceState.Running,
                DeviceEvent.HumidityHigh,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilVentilating, true);

                },
                DeviceState.Running);
            Add(rules, "湿度过高预警！",
                DeviceState.Running,
                DeviceEvent.HumidityAlarm,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilHumidityAlarm, true);
                },
                DeviceState.Running);
            Add(rules, "湿度适中停止预警！",
                DeviceState.Running,
                DeviceEvent.ResetHumidityAlarm,
                () => true,
                async () =>
                {
                    return await SetCoil(AddressMap.CoilHumidityAlarm, false);
                },
                DeviceState.Running);
            #endregion

            return rules;
        }

        /// <summary>
        /// 置位或复位线圈
        /// </summary>
        /// <param name="address"></param>
        /// <param name="value"></param>
        /// <returns></returns>
        private async Task<bool> SetCoil(ushort address, bool value)
        {
            return (await DeviceService.WriteSingleCoilAsync(SlaveAddress, address, value)).IsSuccess;

        }

    }
}
