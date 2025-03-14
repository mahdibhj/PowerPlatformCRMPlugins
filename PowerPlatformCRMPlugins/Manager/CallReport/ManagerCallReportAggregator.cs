using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Rule.CallReport;
using System.Collections.Generic;

namespace PowerPlatform.Plugins.Manager.CallReport
{
    public class ManagerCallReportAggregator
    {
        List<IRuleTriggerAggregatorCallReport<ISi_CallReport>> _executionContextCallReport = new List<IRuleTriggerAggregatorCallReport<ISi_CallReport>>();

        public ManagerCallReportAggregator() 
        {
            _executionContextCallReport.Add(new RuleTriggerCallReportCreatePostOperationSynchronous());
            _executionContextCallReport.Add(new RuleTriggerCallReportCreatePreValidationSynchronous());
            _executionContextCallReport.Add(new RuleTriggerCallReportUpdatePreOperationSynchronous());
            _executionContextCallReport.Add(new RuleTriggerCallReportUpdatePostOperationSynchronous());
            _executionContextCallReport.Add(new RuleTriggerCallReportAssignPreValidationSynchronous());
            _executionContextCallReport.Add(new RuleTriggerCallReportAssociatePreValidationSynchronous());
            //etc.
        }

        public ContextValidationPlugin ProcessCallReportRuleTrigger(IContext<ISi_CallReport> context)
        {
            var contextValidationPlugin = new ContextValidationPlugin();
            if (_executionContextCallReport != null && _executionContextCallReport.Count > 0) 
            {
                for(var i = 0; i <= _executionContextCallReport.Count - 1; i++)
                {
                    contextValidationPlugin = _executionContextCallReport[i].ValidatePluginExecutionContextCallReport(context);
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
