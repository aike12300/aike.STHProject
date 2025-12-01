using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Enums
{
    /// <summary>
    /// 设备事件
    /// </summary>
    public enum DeviceEvent
    {
        StartPressed,
        StopPressed,
        ResetPressed,
        LevelLow,
        LevelHigh,
        PressureOk,
        PressureHigh,
        PressureLow,
        Emergency,
        FeedbackOk,

        SensorValve1Left,
        SensorValve1Right,
        SensorValve2Left,
        SensorValve2Right,
        
        
        
        DelayElapsed,
        Timeout,
        AutoStart,
        
        ExtendCylinder1,
        RetractCylinder1,
        ExtendCylinder2,
        RetractCylinder2,
        StepTimeout,


        TemperatureLow,
        TemperatureHigh,
        TemperatureAlarm,
        HumidityLow,
        HumidityHigh,
        HumidityAlarm,
        ResetTemperatureAlarm,
        ResetHumidityAlarm,
        ManualTemperatureON,
        ManualTemperatureOFF,
        ManualHumidityON,
        ManualHumidityOFF,
    }

    
}
