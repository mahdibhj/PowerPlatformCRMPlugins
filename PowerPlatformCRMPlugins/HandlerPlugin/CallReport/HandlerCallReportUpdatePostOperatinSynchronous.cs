using System;
using DataverseModel;
using PowerPlatform.Plugins.BusinessRules.CallReport;
using PowerPlatform.Plugins.Factory.CallReport;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.HandlerPlugin.CallReport
{
    public class HandlerCallReportUpdatePostOperatinSynchronous : IAbstractFactoryCallReport
    {
        public void ProcessPluginCallReport(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_CallReport> dataverseContext)
        {
            var businessCallReport = new BusinessRuleCallReport();
            // call methods in here
        }
    }
}
