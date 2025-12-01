using aike.STHProject.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Core.Interface
{
    public interface IStateMachinePoller
    {
        void Start();
        void Stop();
        bool IsRunning { get; }
        DeviceState CurrentState { get; }

        void ManualTemperatureON();
        void ManualTemperatureOFF();
        void ManualHumidityON();
        void ManualHumidityOFF();
        void ResetTemperatureAlarm();
        void ResetHumidityAlarm();
    }
}
