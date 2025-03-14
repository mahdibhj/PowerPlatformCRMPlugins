
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Rule.CallReport
{
    public interface IRuleTriggerAggregatorCallReport<T> where T : Entity
    {
        ContextValidationPlugin ValidatePluginExecutionContextCallReport(IContext<T> context);
    }
}
