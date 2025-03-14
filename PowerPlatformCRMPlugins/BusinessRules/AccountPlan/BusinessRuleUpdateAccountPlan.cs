using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Utils.AccountPlanUtils;

namespace PowerPlatform.Plugins.BusinessRules.AccountPlan
{
    public class BusinessRuleUpdateAccountPlan
    {

        public void ApplyBusinessRuleUpdateRevisionCompletion(IContext<ISi_AccountPlan> context)
        {

            //Cas ou ça retourne EntityReference
            var target = context.LocalPluginContext.PluginExecutionContext.InputParameters["Target"] as Entity;
            if (target == null)
                throw new InvalidPluginExecutionException("The parameter 'Target' is not available as Entity.");

            // Conversion early-bound
            ISi_AccountPlan accountPlan = target.ToEntity<ISi_AccountPlan>();

            // Flux : Revision et Completion 
            if (context.DataverseContext.EntityCurrent.ISi_Revise.HasValue)
            {
                bool isRevise = accountPlan.ISi_Revise.Value;
                accountPlan.ISi_ReviseLe = isRevise
                    ? DateTime.UtcNow
                    : (DateTime?)null;
                accountPlan.ISi_RevisePar = isRevise
                    ? new EntityReference(
                        SystemUser.EntityLogicalName,
                        context.LocalPluginContext.PluginExecutionContext.InitiatingUserId
                      )
                    : null;
            }

            if (context.DataverseContext.EntityCurrent.ISi_Complete.HasValue)
            {
                bool isComplete = accountPlan.ISi_Complete.Value;
                accountPlan.ISi_CompleteLe = isComplete
                    ? DateTime.UtcNow
                    : (DateTime?)null;
                accountPlan.ISi_CompletePar = isComplete
                    ? new EntityReference(
                        SystemUser.EntityLogicalName,
                        context.LocalPluginContext.PluginExecutionContext.InitiatingUserId
                      )
                    : null;
            }
        }
    }
}
