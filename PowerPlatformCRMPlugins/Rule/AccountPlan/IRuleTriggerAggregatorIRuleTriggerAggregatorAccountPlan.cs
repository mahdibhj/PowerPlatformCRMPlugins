
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Rule.AccountPlan
{
    public interface IRuleTriggerAggregatorAccountPlan<T> where T : Entity
    {
        ContextValidationPlugin ValidatePluginExecutionContextAccountPlan(IContext<T> context);
    }
}
