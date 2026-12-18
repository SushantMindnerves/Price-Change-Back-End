using Hangfire;
using Microsoft.Owin;
using Owin;
using System;
using System.Configuration;

[assembly: OwinStartup(typeof(SEZWebAPI.Startup))]

namespace SEZWebAPI
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            // ✅ Read existing DB connection (existing application DB)
            var hangfireConnection =
                ConfigurationManager.ConnectionStrings["HangfireConnection"];

            if (hangfireConnection == null)
                throw new Exception("HangfireConnection is missing in Web.config");

            // ✅ Configure Hangfire storage
            GlobalConfiguration.Configuration
                .UseSqlServerStorage(hangfireConnection.ConnectionString);

            // ✅ Start Hangfire background server
            app.UseHangfireServer();

            // ✅ Optional: Enable Hangfire Dashboard
            app.UseHangfireDashboard();

            // ✅ Schedule your SAP API Background Job
            //RecurringJob.AddOrUpdate(
            //    "SAP-GetDetails-Job",
            //    () => new SEZWebAPI.Services
            //            .SAPDetailsBackgroundJob()
            //            .Execute(),
            //    Cron.Daily(18, 0) // Runs every day at 6:00 PM
            //);

            BackgroundJob.Enqueue(() =>
                new SEZWebAPI.Services.SAPDetailsBackgroundJob().Execute()
            );



        }
    }
}