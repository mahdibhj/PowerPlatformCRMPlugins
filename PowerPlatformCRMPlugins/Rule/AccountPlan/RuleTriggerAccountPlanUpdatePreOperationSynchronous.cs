using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Rule.AccountPlan
{
    internal class RuleTriggerAccountPlanUpdatePreOperationSynchronous : IRuleTriggerAggregatorAccountPlan<ISi_AccountPlan>
    {
        public ContextValidationPlugin ValidatePluginExecutionContextAccountPlan(IContext<ISi_AccountPlan> context)
        {
            if (context == null) return null;

            var contextValidationPlugin = new ContextValidationPlugin();

            if (context.LocalPluginContext.PluginExecutionContext.MessageName == MessageName.Update && context.LocalPluginContext.PluginExecutionContext.Stage == PipelineStage.PreOperation
                        && context.LocalPluginContext.PluginExecutionContext.Mode == 0)
            {
                contextValidationPlugin.MessageName = MessageName.Update;
                contextValidationPlugin.PipelineStage = PipelineStage.PreOperation;
                contextValidationPlugin.Synchronous = context.LocalPluginContext.PluginExecutionContext.Mode == 0;
                contextValidationPlugin.NamespaceClass = nameof(RuleTriggerAccountPlanUpdatePreOperationSynchronous);
                contextValidationPlugin.ClassMethod = MethodBase.GetCurrentMethod().Name;
                contextValidationPlugin.FoundContextPlugin = true;
                contextValidationPlugin.NamespaceClassEnum = EnumPluginContext.NamespaceClass.RuleTriggerAccountPlanUpdatePreOperationSynchronous;

                return contextValidationPlugin;
            }
            return contextValidationPlugin;
        }
    }
}
