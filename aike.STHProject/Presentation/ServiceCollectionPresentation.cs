using aike.STHProject.Core.Mappers;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace aike.STHProject.Presentation
{
    
    public static class ServiceCollectionPresentation
    {
        
        public static IServiceCollection AddPresentation(this IServiceCollection services)
        {
            services.AddSingleton<FrmMain>();
            services.AddSingleton<FrmRegisterMap>();
            services.AddSingleton<FrmRegisterMap>();
            services.AddSingleton<FrmTHDataChart>();

            return services;


        }


    }


    


}
