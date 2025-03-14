using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using PowerPlatform.Plugins.BusinessRules.AccountPlan;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.BusinessRules.AccountPlan
{
    public class BusinessRuleAccountPlan
    {
        private readonly BusinessRuleUpdateAccountPlan businessRuleUpdate;
        private readonly BusinessRuleCreateAccountPlan businessRuleCreate;
        public BusinessRuleAccountPlan()
        {
            businessRuleUpdate = new BusinessRuleUpdateAccountPlan();
            businessRuleCreate = new BusinessRuleCreateAccountPlan();
        }
        public void ApplyBusinessRuleUpdatePreOperation(IContext<ISi_AccountPlan> contextAccountPlan)
        {
            businessRuleUpdate.ApplyBusinessRuleUpdateRevisionCompletion(contextAccountPlan);
        }

        public void ApplyBusinessRulePreventDuplicateOnCreate(IContext<ISi_AccountPlan> contextAccountPlan)
        {
            businessRuleCreate.ApplyBusinessRulePreventDuplicateOnCreate(contextAccountPlan); 
        }
    }
}
