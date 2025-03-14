using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using System;
using System.Reflection;

namespace PowerPlatform.Plugins.Rule.CallReport
{
    public class RuleTriggerCallReportAssignPreValidationSynchronous : IRuleTriggerAggregatorCallReport<ISi_CallReport>
    {
        public ContextValidationPlugin ValidatePluginExecutionContextCallReport(IContext<ISi_CallReport> context)
        {
            if (context == null) return null;

            var contextValidationPlugin = new ContextValidationPlugin();

            if (context.LocalPluginContext.PluginExecutionContext.MessageName == MessageName.Assign && context.LocalPluginContext.PluginExecutionContext.Stage == PipelineStage.PreValidation
                        && context.LocalPluginContext.PluginExecutionContext.Mode == 0)
            {

                contextValidationPlugin.MessageName = MessageName.Assign;
                contextValidationPlugin.PipelineStage = PipelineStage.PreValidation;
                contextValidationPlugin.Synchronous = context.LocalPluginContext.PluginExecutionContext.Mode == 0;
                contextValidationPlugin.NamespaceClass = nameof(RuleTriggerCallReportAssignPreValidationSynchronous);
                contextValidationPlugin.ClassMethod = MethodBase.GetCurrentMethod().Name;
                contextValidationPlugin.FoundContextPlugin = true;
                contextValidationPlugin.NamespaceClassEnum = EnumPluginContext.NamespaceClass.RuleTriggerCallReportAssignPreValidationSynchronous;

                return contextValidationPlugin;
            }
            return contextValidationPlugin;
        }
    }
}
