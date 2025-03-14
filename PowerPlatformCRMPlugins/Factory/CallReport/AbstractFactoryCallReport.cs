using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using System;

namespace PowerPlatform.Plugins.Factory.CallReport
{
    public class AbstractFactoryCallReport : IAbstractFactoryCallReport
    {
        public virtual void ProcessPluginCallReport(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_CallReport> dataverseContext)
        {
            throw new NotImplementedException();
        }
    }
}
