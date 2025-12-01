using aike.STHProject.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Models
{
    /// <summary>
    /// 设备规则
    /// </summary>
    public sealed class DeviceRules
    {
        /// <summary>
        /// 事件
        /// </summary>
        public DeviceEvent Event { get; set; }
        /// <summary>
        /// 条件
        /// </summary>
        public Func<bool> Condition { get; set; }
        /// <summary>
        /// 动作（异步），带返回值
        /// </summary>
        public Func<Task<bool>> ActionAsync { get; set; }//异步动作// 关键：带返回值
        /// <summary>
        /// 下一个状态
        /// </summary>
        public DeviceState NextState { get; set; }
        /// <summary>
        /// 事件描述
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// 初始化规则
        /// </summary>
        /// <param name="event"></param>
        /// <param name="condition"></param>
        /// <param name="action"></param>
        /// <param name="nextState"></param>
        /// <param name="description"></param>
        public DeviceRules(string description,DeviceEvent @event, Func<bool> condition, Func<Task<bool>> action, DeviceState nextState)
        {
            Description = description;
            Event = @event;
            Condition = condition;
            ActionAsync = action;
            NextState = nextState;
            
        }
    }
}
