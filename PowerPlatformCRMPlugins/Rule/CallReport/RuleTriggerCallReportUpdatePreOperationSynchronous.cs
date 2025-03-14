using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Rule.CallReport
{
    public class RuleTriggerCallReportUpdatePreOperationSynchronous : IRuleTriggerAggregatorCallReport<ISi_CallReport>
    {
        public ContextValidationPlugin ValidatePluginExecutionContextCallReport(IContext<ISi_CallReport> context)
        {
            if (context == null) return null;

            var contextValidationPlugin = new ContextValidationPlugin();

            if (context.LocalPluginContext.PluginExecutionContext.MessageName == MessageName.Update && context.LocalPluginContext.PluginExecutionContext.Stage == PipelineStage.PreOperation
                        && context.LocalPluginContext.PluginExecutionContext.Mode == 0)
            {
                contextValidationPlugin.MessageName = MessageName.Update;
                contextValidationPlugin.PipelineStage = PipelineStage.PreOperation;
                contextValidationPlugin.Synchronous = context.LocalPluginContext.PluginExecutionContext.Mode == 0;
                contextValidationPlugin.NamespaceClass = nameof(RuleTriggerCallReportUpdatePreOperationSynchronous);
                contextValidationPlugin.ClassMethod = MethodBase.GetCurrentMethod().Name;
                contextValidationPlugin.FoundContextPlugin = true;
                contextValidationPlugin.NamespaceClassEnum = EnumPluginContext.NamespaceClass.RuleTriggerCallReportUpdatePreOperationSynchronous;

                return contextValidationPlugin;
            }
            return contextValidationPlugin;
        }
    }
}
