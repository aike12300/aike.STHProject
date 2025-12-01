using aike.STHProject.Application.Services;
using aike.STHProject.Core.Interface;
using aike.STHProject.Core.Mappers;
using aike.STHProject.Infrastructure.Excel;
using aike.STHProject.Infrastructure.FilePath;
using aike.STHProject.Infrastructure.HistoryArchive;
using aike.STHProject.Infrastructure.Logging;
using aike.STHProject.Infrastructure.Modbus;
using aike.STHProject.Infrastructure.ModbusADU;
using aike.STHProject.Infrastructure.ObjectTree;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Infrastructure
{

    public static class ServiceCollectionInfrastructure
    {

        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            //[Logger]单实现模式
            //services.AddSingleton<ILogger, CsvLoggerProvider>();
            //services.AddSingleton<ILogger, TxtLoggerProvider>();
            //[Logger]多实现模式
            services.AddSingleton<LoggerCsvProvider>();
            services.AddSingleton<LoggerTxtProvider>();
            services.AddSingleton<LoggerAccessProvider>();
            services.AddSingleton<ILogger>(sp => new Logger(
                sp.GetRequiredService<LoggerTxtProvider>(),
                sp.GetRequiredService<LoggerCsvProvider>(),
                sp.GetRequiredService<LoggerAccessProvider>()));

            //[ConfigService]静态实例
            services.AddSingleton<IConfigService, JsonConfigProvider>();
            ConfigService.ConfigInstance = services.BuildServiceProvider().GetRequiredService<IConfigService>();

            //[ModbusADU]单实现模式
            //services.AddSingleton<IModbusAduProvider, ModbusAduSqliteProvider>();
            //[ModbusADU]多实现模式
            services.AddSingleton<ModbusAduCsvProvider>();
            services.AddSingleton<ModbusAduSqliteProvider>();
            services.AddSingleton<IModbusAduProvider>(sp => new ModbusAduMultiProvider(
                sp.GetRequiredService<ModbusAduCsvProvider>(),
                sp.GetRequiredService<ModbusAduSqliteProvider>()
                ));

            services.AddSingleton<IModbusClient, ModbusRTUClient>();

            //services.AddSingleton<IArchiveType, SqliteArchive>();

            
            services.AddSingleton<RegisterMapSqliteProvider>();
            services.AddSingleton<RegisterMapCsvProvider>();
            services.AddSingleton<IRegisterMapProvider>(sp => new RegisterMapMultiProvider(
                sp.GetRequiredService<RegisterMapSqliteProvider>(),
                sp.GetRequiredService<RegisterMapCsvProvider>()));

            

            //[TagManager]
            services.AddSingleton<TagManager>();
            services.AddSingleton<ITagManager>(sp => sp.GetRequiredService<TagManager>());
            services.AddSingleton<IRegisterMap>(sp => sp.GetRequiredService<TagManager>());
            //services.AddSingleton<ITagManager, TagManager>();
            //services.AddSingleton<IRegisterMap, TagManager>();


            return services;


        }

    }

}
