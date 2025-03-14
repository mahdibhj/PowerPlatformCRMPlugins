using System.Reflection;
using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Rule.CallReport
{
    internal class RuleTriggerCallReportCreatePreValidationSynchronous : IRuleTriggerAggregatorCallReport<ISi_CallReport>
    {
        public ContextValidationPlugin ValidatePluginExecutionContextCallReport(IContext<ISi_CallReport> context)
        {
            if (context == null) return null;

            var contextValidationPlugin = new ContextValidationPlugin();

            if (context.LocalPluginContext.PluginExecutionContext.MessageName == MessageName.Creation && context.LocalPluginContext.PluginExecutionContext.Stage == PipelineStage.PreValidation
                        && context.LocalPluginContext.PluginExecutionContext.Mode == 0)
            {
                contextValidationPlugin.MessageName = MessageName.Creation;
                contextValidationPlugin.PipelineStage = PipelineStage.PreValidation;
                contextValidationPlugin.Synchronous = context.LocalPluginContext.PluginExecutionContext.Mode == 0;
                contextValidationPlugin.NamespaceClass = nameof(RuleTriggerCallReportCreatePreValidationSynchronous);
                contextValidationPlugin.ClassMethod = MethodBase.GetCurrentMethod().Name;
                contextValidationPlugin.FoundContextPlugin = true;
                contextValidationPlugin.NamespaceClassEnum = EnumPluginContext.NamespaceClass.RuleTriggerCallReportCreatePreValidationSynchronous;

                return contextValidationPlugin;
            }
            return contextValidationPlugin;
        }
    }
}
