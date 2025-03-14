using System;
using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Factory.AccountPlan
{
    public interface IAbstractFactoryAccountPlan
    {
        void ProcessPluginAccountPlan(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_AccountPlan> dataverseContext);
    }
}
