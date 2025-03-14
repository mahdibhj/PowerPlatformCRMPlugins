using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using PowerPlatform.Plugins.BusinessRules.CallReport;
using PowerPlatform.Plugins.Factory.CallReport;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatformCRMPlugins.HandlerPlugin.CallReport
{
    public class HandlerCallReportAssociatePreValidationSynchronos : IAbstractFactoryCallReport
    {
        public void ProcessPluginCallReport(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_CallReport> dataverseContext)
        {
            var businessCallReport = new BusinessRuleCallReport();
            businessCallReport.ApplyBusinessRuleAssociatePreValidation(dataverseContext);
        }
    }
}
