using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Interface;
using aike.STHProject.Infrastructure.ObjectTree;
using aike.STHProject.Infrastructure.StateMachine;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Timers;


namespace aike.STHProject.Application.Services
{
    /// <summary>
    /// 状态机轮询器
    /// </summary>
    public class StateMachinePoller : IDisposable,IStateMachinePoller
    {

        /// <summary>
        /// 初始化状态机扫描器
        /// </summary>
        /// <param name="manager"></param>
        /// <param name="addess"></param>
        /// <param name="stateMachine"></param>
        public StateMachinePoller(StateMachine stateMachine, ILogger logger, TagManager tagManager)
        {
            StateMachine = stateMachine;
            Logger = logger;
            TagManager = tagManager;

            Timer = new System.Timers.Timer(100);
            Timer.Elapsed += OnTimerTick;
            Timer.AutoReset = true;


        }



        private TagManager TagManager { get; }
        /// <summary>
        /// 定时器
        /// </summary>
        private System.Timers.Timer Timer { get; }
        /// <summary>
        /// 温度值
        /// </summary>
        private double Temperature { get; set; }
        /// <summary>
        /// 湿度值
        /// </summary>
        private double Humidity { get; set; }
        /// <summary>
        /// 上次温度区间
        /// </summary>
        private TemperatureZone LastTemperatureZone { get; set; } = TemperatureZone.Normal;
        /// <summary>
        /// 上次湿度区间
        /// </summary>
        private HumidityZone LastHumidityZone { get; set; } = HumidityZone.Normal;

        /// <summary>
        /// 状态机扫描器是否正在运行
        /// </summary>
        public bool IsRunning => Timer.Enabled;

        private object Lock { get; } = new object();

        private StateMachine StateMachine { get; }

        private ILogger Logger { get; }

        /// <summary>
        /// 当前状态
        /// </summary>
        public DeviceState CurrentState => StateMachine.CurrentState;


        /// <summary>
        /// 启动状态机轮询（外部调用）
        /// </summary>
        public void Start()
        {
            Timer.Start();
            Logger.Debug(LogType.Control, $"状态机轮询已启动！");
        }

        /// <summary>
        /// 停止状态机轮询（外部调用）
        /// </summary>
        public void Stop()
        {
            Timer.Stop();
            StateMachine.CurrentState = DeviceState.Idle;
            Logger.Debug(LogType.Control, $"状态机轮询已停止！");
        }

        public void Dispose()
        {
            Timer.Stop();
            Timer?.Dispose();
        }

        public void ManualTemperatureON() => StateMachine.Fire(DeviceEvent.ManualTemperatureON);
        public void ManualTemperatureOFF() => StateMachine.Fire(DeviceEvent.ManualTemperatureOFF);
        public void ManualHumidityON() => StateMachine.Fire(DeviceEvent.ManualHumidityON);
        public void ManualHumidityOFF() => StateMachine.Fire(DeviceEvent.ManualHumidityOFF);
        public void ResetTemperatureAlarm() => StateMachine.Fire(DeviceEvent.ResetTemperatureAlarm);
        public void ResetHumidityAlarm() => StateMachine.Fire(DeviceEvent.ResetHumidityAlarm);

        /// <summary>
        /// 定时器回调
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void OnTimerTick(object sender, ElapsedEventArgs e)
        {
            if (Monitor.TryEnter(Lock))
            {
                try { OnPoller(); }
                finally { Monitor.Exit(Lock); }
            }
        }

        /// <summary>
        /// 轮询处理
        /// </summary>
        private void OnPoller()
        {
            bool DI1状态 = TagManager.GetTagValue<bool>("DI1状态");

            Temperature = TagManager.GetTagValue<double>("1号温度");

            Humidity = TagManager.GetTagValue<double>("1号湿度");

            var (rise, fall) = EdgeDetector.Scan("DI1状态", DI1状态);
            //if (rise) StateMachine.Fire(DeviceEvent.TemperatureAlarm);
            //if (fall) StateMachine.Fire(DeviceEvent.ResetTemperatureAlarm);

            if (StateMachine.CurrentState == DeviceState.Idle)
                StateMachine.Fire(DeviceEvent.AutoStart);

            THStateMachine();

        }



        /// <summary>
        /// 温湿度状态机
        /// </summary>
        private void THStateMachine()
        {
            var cfg = ConfigService.RootConfig.THConfig;

            var temperatureAlarmZone = Temperature >= cfg.TemperatureAlarm
                ? TemperatureZone.Alarm
                : EdgeDetector.TemperatureChanged(Temperature, cfg, LastTemperatureZone).zone;

            var humidityAlarmZone = Humidity >= cfg.HumidityAlarm
                ? HumidityZone.Alarm
                : EdgeDetector.HumidityChanged(Humidity, cfg, LastHumidityZone).zone;

            //报警区间（最高优先级）
            if (temperatureAlarmZone != LastTemperatureZone)
            {
                if (temperatureAlarmZone == TemperatureZone.Alarm)
                    StateMachine.Fire(DeviceEvent.TemperatureAlarm);
                else
                    StateMachine.Fire(DeviceEvent.ResetTemperatureAlarm);
                LastTemperatureZone = TemperatureZone.Alarm;

            }

            if (humidityAlarmZone != LastHumidityZone)
            {
                if (humidityAlarmZone == HumidityZone.Alarm)
                    StateMachine.Fire(DeviceEvent.HumidityAlarm);
                else
                    StateMachine.Fire(DeviceEvent.ResetHumidityAlarm);
                LastHumidityZone = HumidityZone.Alarm;
            }





            var (currentTemperatureZone, temperatureChanged) = EdgeDetector.TemperatureChanged(Temperature, cfg, LastTemperatureZone);

            if (temperatureChanged)
            {

                switch (currentTemperatureZone)
                {
                    case TemperatureZone.Low:
                        StateMachine.Fire(DeviceEvent.TemperatureLow);
                        break;
                    case TemperatureZone.Normal:
                        break;
                    case TemperatureZone.High:
                        StateMachine.Fire(DeviceEvent.TemperatureHigh);
                        break;
                    case TemperatureZone.Alarm:
                        StateMachine.Fire(DeviceEvent.TemperatureAlarm);
                        break;
                    default:
                        break;
                }
                LastTemperatureZone = currentTemperatureZone;
            }


            var (currentHumidityZone, humidityChanged) = EdgeDetector.HumidityChanged(Humidity, cfg, LastHumidityZone);

            if (humidityChanged)
            {
                switch (currentHumidityZone)
                {
                    case HumidityZone.Low:
                        StateMachine.Fire(DeviceEvent.HumidityLow);
                        break;
                    case HumidityZone.Normal:
                        break;
                    case HumidityZone.High:
                        StateMachine.Fire(DeviceEvent.HumidityHigh);
                        break;
                    case HumidityZone.Alarm:
                        StateMachine.Fire(DeviceEvent.HumidityAlarm);
                        break;
                    default:
                        break;
                }
                LastHumidityZone = currentHumidityZone;
            }
        }




    }
}
