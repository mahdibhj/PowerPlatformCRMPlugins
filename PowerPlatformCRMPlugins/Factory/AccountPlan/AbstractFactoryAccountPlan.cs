using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;
using System;

namespace PowerPlatform.Plugins.Factory.AccountPlan
{
    public class AbstractFactoryAccountPlan : IAbstractFactoryAccountPlan
    {
        public virtual void ProcessPluginAccountPlan(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_AccountPlan> dataverseContext)
        {
            throw new NotImplementedException();
        }
    }
}
