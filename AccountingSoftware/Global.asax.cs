using FluentMigrator.Runner;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web;
using System.Web.Http;
using System.Web.Mvc;
using System.Web.Optimization;
using System.Web.Routing;

namespace AccountingSoftware
{
    public class WebApiApplication : System.Web.HttpApplication
    {
        protected void Application_Start()
        {
            AreaRegistration.RegisterAllAreas();
            GlobalConfiguration.Configure(WebApiConfig.Register);
            FilterConfig.RegisterGlobalFilters(GlobalFilters.Filters);
            RouteConfig.RegisterRoutes(RouteTable.Routes);
            BundleConfig.RegisterBundles(BundleTable.Bundles);

            Database.Configue(); // configured db when app strats running

            RunMigrations(); // runs all the migrations

            // Register Unity DI container
            UnityConfig.RegisterComponents();


        }

        private void RunMigrations()
        {
            var serviceProvider = new ServiceCollection()
                .AddFluentMigratorCore()
                .ConfigureRunner(rb => rb
                    .AddMySql5() // or AddMySql4 if using older MySQL 
                    .WithGlobalConnectionString("server=localhost;Database=testaccount;User Id =root; Password=root;")
                    .ScanIn(typeof(WebApiApplication).Assembly).For.Migrations()) // WebApiApplication is the class name of this file.
                .AddLogging(lb => lb.AddFluentMigratorConsole()) 
                .BuildServiceProvider(false);

            using (var scope = serviceProvider.CreateScope())
            {
                var runner = scope.ServiceProvider.GetRequiredService<IMigrationRunner>();
                runner.MigrateUp(); // Runs all migrations ( ups the Migration )
            }
        }

        protected void Application_BeginRequest() // when application starts opens a db session
        {
            Database.OpenSession();
        }


        protected void Application_EndRequest() // when application ends closes a db session
        {
            Database.CloseSession();
        }


    }
}
