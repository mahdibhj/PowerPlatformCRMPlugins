//using DataverseModel;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using PowerPlatform.Plugins.Infrastructure;
//using PowerPlatform.Plugins.Repository;

//namespace PowerPlatform.Plugins
//{
//    public static class Util
//    {
//        public static IHostBuilder CreateHostBuilderAccountPlan(string[] strings, IContext<ISi_AccountPlan> contextDataverse)
//        {
//            return Host.CreateDefaultBuilder()
//                .ConfigureServices((_, services) =>
//                {                                        
//                    services.AddSingleton<DataverseRepository<ISi_AccountPlan>>(new AccountPlanRepository(contextDataverse));
//                    //etc.

//                });
//        }

//        public static IHostBuilder CreateHostBuilderCallReport(string[] strings, IContext<ISi_CallReport> contextDataverse)
//        {
//            return Host.CreateDefaultBuilder()
//                .ConfigureServices((_, services) =>
//                {
//                    services.AddSingleton<DataverseRepository<ISi_CallReport>>(new CallReportRepository(contextDataverse));
//                    //etc.

//                });
//        }

//    }
//}

using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Repository;

namespace PowerPlatform.Plugins
{
    internal static class Util
    {
        internal static AccountPlanRepository CreateAccountPlanRepository(
            IContext<ISi_AccountPlan> ctx) =>
            new AccountPlanRepository(ctx);

        internal static CallReportRepository CreateCallReportRepository(
            IContext<ISi_CallReport> ctx) =>
            new CallReportRepository(ctx);
    }
}
