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
    public class RuleTriggerAccountPlanCreatePreValidationSynchronous : IRuleTriggerAggregatorAccountPlan<ISi_AccountPlan>
    {
        public ContextValidationPlugin ValidatePluginExecutionContextAccountPlan(IContext<ISi_AccountPlan> context)
        {
            if (context == null) return null;

            var contextValidationPlugin = new ContextValidationPlugin();

            if (context.LocalPluginContext.PluginExecutionContext.MessageName == MessageName.Creation && context.LocalPluginContext.PluginExecutionContext.Stage == PipelineStage.PreValidation
                        && context.LocalPluginContext.PluginExecutionContext.Mode == 0)
            {
                contextValidationPlugin.MessageName = MessageName.Creation;
                contextValidationPlugin.PipelineStage = PipelineStage.PreValidation;
                contextValidationPlugin.Synchronous = context.LocalPluginContext.PluginExecutionContext.Mode == 0;
                contextValidationPlugin.NamespaceClass = nameof(RuleTriggerAccountPlanCreatePreValidationSynchronous);
                contextValidationPlugin.ClassMethod = MethodBase.GetCurrentMethod().Name;
                contextValidationPlugin.FoundContextPlugin = true;
                contextValidationPlugin.NamespaceClassEnum = EnumPluginContext.NamespaceClass.RuleTriggerAccountPlanCreatePreValidationSynchronous;

                return contextValidationPlugin;
            }
            return contextValidationPlugin;
        }
    }
}
