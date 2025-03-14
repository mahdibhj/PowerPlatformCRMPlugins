using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using PowerPlatform.Plugins.BusinessRules.AccountPlan;
using PowerPlatform.Plugins.Factory.AccountPlan;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.HandlerPlugin.AccountPlan
{
    public class HandlerAccountPlanCreatePreValidationSynchronous : IAbstractFactoryAccountPlan
    {
        public void ProcessPluginAccountPlan(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_AccountPlan> dataverseContext)
        {
            var businessAccountPlan = new BusinessRuleAccountPlan();
            businessAccountPlan.ApplyBusinessRulePreventDuplicateOnCreate(dataverseContext);
        }
    }
}
