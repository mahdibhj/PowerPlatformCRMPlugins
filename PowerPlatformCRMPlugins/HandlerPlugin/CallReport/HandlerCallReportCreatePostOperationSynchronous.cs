using DataverseModel;
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.BusinessRules.CallReport;
using PowerPlatform.Plugins.Factory.CallReport;
using PowerPlatform.Plugins.Infrastructure;
using System;

namespace PowerPlatform.Plugins.HandlerPlugin.CallReport
{
    /// <summary>
    /// Entry point for custom business logic execution
    /// </summary>
    public class HandlerCallReportCreatePostOperationSynchronous : IAbstractFactoryCallReport
    {
        /// <summary>
        /// RuleTriggerCallReportCreatePostOperationSynchronous Class is TRUE.
        /// HandlerCallReportCreatePostOperationSynchronous Class used to add business logic.
        /// </summary>
        /// <param name="contextValidationPlugin"></param>
        /// <param name="dataverseContext"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void ProcessPluginCallReport(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_CallReport> dataverseContext)
        {
            var businessCallReport = new BusinessRuleCallReport();
            businessCallReport.ApplyBusinessRuleCreatePostOperation(dataverseContext);
        }
    }
}
