using Microsoft.Extensions.DependencyInjection;
using OfficeOpenXml.FormulaParsing.Excel.Functions.RefAndLookup;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Application = System.Windows.Forms.Application;
using aike.STHProject.Application;
using aike.STHProject.Presentation;
using aike.STHProject.Infrastructure;

namespace aike.STHProject
{
    internal static class Program
    {


        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            //初始化 SQLite 驱动（Access / SQLite 日志需要）
            SQLitePCL.Batteries_V2.Init();
            

            //创建 DI 容器（空盒子）
            var services = new ServiceCollection();
           


            services.AddInfrastructure();

            services.AddApplication();


            services.AddPresentation();


            System.Windows.Forms.Application.EnableVisualStyles();
            System.Windows.Forms.Application.SetCompatibleTextRenderingDefault(false);
            //System.Windows.Forms.Application.Run(new FrmMain());
            System.Windows.Forms.Application.Run(services.BuildServiceProvider().GetRequiredService<FrmMain>());
        }
    }
}
