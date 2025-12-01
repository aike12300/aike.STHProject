using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Models;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;
using aike.STHProject.Core.Interface;

namespace aike.STHProject.Infrastructure.StateMachine
{
    /// <summary>
    /// 状态机
    /// </summary>
    public class StateMachine
    {

        /// <summary>
        /// 初始化状态机
        /// </summary>
        /// <param name="rules"></param>
        public StateMachine(ILogger logger, StateMachineRules stateMachineRules)
        {
            Rules = stateMachineRules.BuildRules();
            Logger = logger;
            
        }

        
        /// <summary>
        /// 状态机规则表
        /// </summary>
        private Dictionary<DeviceState, List<DeviceRules>> Rules { get; }// => StateMachineRules.BuildRules();

        /// <summary>
        /// 状态变更事件
        /// </summary>
        public event Action<DeviceState> OnStateChanged;

        private ILogger Logger { get; }

        /// <summary>
        /// 状态机当前状态
        /// </summary>
        public DeviceState CurrentState { get; set; } = DeviceState.Idle;

        /// <summary>
        /// 错误原因
        /// </summary>
        public string FaultReason { get; private set; } = string.Empty;



        /// <summary>
        /// 按事件启动设备
        /// </summary>
        /// <param name="deviceEvent"></param>
        public void Fire(DeviceEvent deviceEvent)
            => _ = FireAsync(deviceEvent);

        /// <summary>
        /// 按事件启动设备
        /// </summary>
        /// <param name="deviceEvent"></param>
        /// <returns></returns>
        private async Task FireAsync(DeviceEvent deviceEvent)
        {
            if (!Rules.TryGetValue(CurrentState, out var list)) return;

            foreach (var rule in list)
            {
                if (rule.Event != deviceEvent) continue;
                if (!rule.Condition()) continue;
                bool ok = false;
                try
                {
                    ok = await rule.ActionAsync();//等待动作完成
                }
                catch (Exception ex)
                {

                    Logger.Error(LogType.Control, $"状态机执行动作异常：{ex.Message}");
                }

                if (!ok) continue;// 动作失败，不转态

                var previous = CurrentState;
                CurrentState = rule.NextState;
                OnStateChanged?.Invoke(CurrentState);

                FaultReason = string.Empty;
                Logger.Info(LogType.Control, $"状态变更：[{previous}]-->[{CurrentState}] 因 [{deviceEvent}] ({rule.Description})");
                break;
            }
        }


    }


}

