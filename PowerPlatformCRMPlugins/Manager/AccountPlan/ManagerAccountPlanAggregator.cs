using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Rule.AccountPlan;
using System.Collections.Generic;

namespace PowerPlatform.Plugins.Manager.AccountPlan
{
    public class ManagerAccountPlanAggregator
    {
        List<IRuleTriggerAggregatorAccountPlan<ISi_AccountPlan>> _executionContextAccountPlan = new List<IRuleTriggerAggregatorAccountPlan<ISi_AccountPlan>>();

        public ManagerAccountPlanAggregator() 
        {
            _executionContextAccountPlan.Add(new RuleTriggerAccountPlanUpdatePostOperationSynchronous());
            _executionContextAccountPlan.Add(new RuleTriggerAccountPlanUpdatePreOperationSynchronous());
            _executionContextAccountPlan.Add(new RuleTriggerAccountPlanUpdatePreValidationSynchronous());
            _executionContextAccountPlan.Add(new RuleTriggerAccountPlanCreatePreValidationSynchronous());
            //etc.
        }

        public ContextValidationPlugin ProcessAccountPlanRuleTrigger(IContext<ISi_AccountPlan> context)
        {
            var contextValidationPlugin = new ContextValidationPlugin();
            if (_executionContextAccountPlan != null && _executionContextAccountPlan.Count > 0) 
            {
                for(var i = 0; i <= _executionContextAccountPlan.Count - 1; i++)
                {
                    contextValidationPlugin = _executionContextAccountPlan[i].ValidatePluginExecutionContextAccountPlan(context);
                    if (contextValidationPlugin != null && contextValidationPlugin.FoundContextPlugin == true) { break; }
                }
            }
            else{
                //Nothing to do.
            }
            return contextValidationPlugin;
        }
    }
}
