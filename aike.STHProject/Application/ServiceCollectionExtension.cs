using aike.STHProject.Core.Mappers;
using aike.STHProject.Application.Services;
using aike.STHProject.Infrastructure.StateMachine;
using aike.STHProject.Core.Enums;
using aike.STHProject.Core.Interface;
using aike.STHProject.Infrastructure.Excel;
using aike.STHProject.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Application
{

    public static class ServiceCollectionApplication
    {

        public static IServiceCollection AddApplication(this IServiceCollection services)
        {

            services.AddSingleton<IModbusAduArchive, ModbusAduArchive>();


            services.AddSingleton<IRegisterMapArchive, RegisterMapArchive>();

            services.AddSingleton<IDevicePoller, DevicePoller>();
            services.AddSingleton<IDeviceService, DeviceService>();

            services.AddSingleton<IStateMachinePoller, StateMachinePoller>();
            services.AddSingleton<StateMachine>();
            services.AddSingleton<StateMachineRules>();



            return services;


        }

    }

}
