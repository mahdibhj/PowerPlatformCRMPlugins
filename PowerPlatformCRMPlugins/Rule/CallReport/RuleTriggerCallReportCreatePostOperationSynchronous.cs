using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using System.Reflection;

namespace PowerPlatform.Plugins.Rule.CallReport
{
    public class RuleTriggerCallReportCreatePostOperationSynchronous : IRuleTriggerAggregatorCallReport<ISi_CallReport>
    {
        public ContextValidationPlugin ValidatePluginExecutionContextCallReport(IContext<ISi_CallReport> context)
        {
            if (context == null) return null;

            var contextValidationPlugin = new ContextValidationPlugin();

            if (context.LocalPluginContext.PluginExecutionContext.MessageName == MessageName.Creation && context.LocalPluginContext.PluginExecutionContext.Stage == PipelineStage.PostOperation
                        && context.LocalPluginContext.PluginExecutionContext.Mode == 0)
            {
                contextValidationPlugin.MessageName = MessageName.Creation;
                contextValidationPlugin.PipelineStage = PipelineStage.PostOperation;
                contextValidationPlugin.Synchronous = context.LocalPluginContext.PluginExecutionContext.Mode == 0;
                contextValidationPlugin.NamespaceClass = nameof(RuleTriggerCallReportCreatePostOperationSynchronous);
                contextValidationPlugin.ClassMethod = MethodBase.GetCurrentMethod().Name;
                contextValidationPlugin.FoundContextPlugin = true;
                contextValidationPlugin.NamespaceClassEnum = EnumPluginContext.NamespaceClass.RuleTriggerCallReportCreatePostOperationSynchronous;

                return contextValidationPlugin;
            }
            return contextValidationPlugin;
        }
    }
}
