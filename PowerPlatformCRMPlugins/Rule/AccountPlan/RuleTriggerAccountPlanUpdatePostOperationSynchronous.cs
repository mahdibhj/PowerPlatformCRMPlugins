using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using System.Reflection;

namespace PowerPlatform.Plugins.Rule.AccountPlan
{
    public class RuleTriggerAccountPlanUpdatePostOperationSynchronous : IRuleTriggerAggregatorAccountPlan<ISi_AccountPlan>
    {
        public ContextValidationPlugin ValidatePluginExecutionContextAccountPlan(IContext<ISi_AccountPlan> context)
        {
            if (context == null) return null;

            var contextValidationPlugin = new ContextValidationPlugin();

            if (context.LocalPluginContext.PluginExecutionContext.MessageName == MessageName.Update && context.LocalPluginContext.PluginExecutionContext.Stage == PipelineStage.PostOperation
                        && context.LocalPluginContext.PluginExecutionContext.Mode == 0)
            {
                contextValidationPlugin.MessageName = MessageName.Update;
                contextValidationPlugin.PipelineStage = PipelineStage.PostOperation;
                contextValidationPlugin.Synchronous = context.LocalPluginContext.PluginExecutionContext.Mode == 0;
                contextValidationPlugin.NamespaceClass = nameof(RuleTriggerAccountPlanUpdatePostOperationSynchronous);
                contextValidationPlugin.ClassMethod = MethodBase.GetCurrentMethod().Name;
                contextValidationPlugin.FoundContextPlugin = true;
                contextValidationPlugin.NamespaceClassEnum = EnumPluginContext.NamespaceClass.RuleTriggerAccountPlanUpdatePostOperationSynchronous;

                return contextValidationPlugin;
            }
            return contextValidationPlugin;
        }
    }
}
