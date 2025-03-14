using DataverseModel;
using PowerPlatform.Plugins.Factory.CallReport;
using PowerPlatform.Plugins.BusinessRules.CallReport;
using PowerPlatform.Plugins.Infrastructure;
using System;


namespace PowerPlatform.Plugins.HandlerPlugin.CallReport
{
    public class HandlerCallReportCreatePreValidationSynchronous : IAbstractFactoryCallReport
    {
        public void ProcessPluginCallReport(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_CallReport> dataverseContext)
        {
            var businessCallReport = new BusinessRuleCallReport();
            businessCallReport.ApplyBusinessRuleCreatePreValidation(dataverseContext);
        }
    }

}

