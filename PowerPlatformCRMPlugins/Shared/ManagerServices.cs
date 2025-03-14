//using DataverseModel;
//using Microsoft.Extensions.DependencyInjection;
//using Microsoft.Extensions.Hosting;
//using PowerPlatform.Plugins.Infrastructure;
//using System;

//namespace PowerPlatform.Plugins.Manager
//{
//    public static class ManagerServices
//    {
//        public static IServiceProvider GenerateServiceProviderAccountPlan(string[] args, IContext<ISi_AccountPlan> context)
//        {
//            IHost host = Util.CreateHostBuilderAccountPlan(args, context).Build();
//            var scope = host.Services.CreateScope();
//            return scope.ServiceProvider;
//        }

//        public static IServiceProvider GenerateServiceProviderCallReport(string[] args, IContext<ISi_CallReport> context)
//        {
//            IHost host = Util.CreateHostBuilderCallReport(args, context).Build();
//            var scope = host.Services.CreateScope();
//            return scope.ServiceProvider;
//        }

//    }
//}

using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Manager.AccountPlan;
using PowerPlatform.Plugins.Manager.CallReport;
using PowerPlatform.Plugins.Repository;

namespace PowerPlatform.Plugins.Manager
{
    public static class ManagerServices
    {
        public static ManagerAccountPlanAggregator BuildAccountPlanManager(
            IContext<ISi_AccountPlan> ctx)
        {
            // instanciation manuelle des dépendances
            AccountPlanRepository repo = Util.CreateAccountPlanRepository(ctx);
            // …ajoutez ici d’autres dépendances si besoin
            return new ManagerAccountPlanAggregator();
        }

        public static ManagerCallReportAggregator BuildCallReportManager(
            IContext<ISi_CallReport> ctx)
        {
            CallReportRepository repo = Util.CreateCallReportRepository(ctx);
            return new ManagerCallReportAggregator();
        }
    }
}
