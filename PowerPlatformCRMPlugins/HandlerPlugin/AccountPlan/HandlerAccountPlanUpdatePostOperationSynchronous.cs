using DataverseModel;
using PowerPlatform.Plugins.Factory.AccountPlan;
using PowerPlatform.Plugins.Infrastructure;
using System;

namespace PowerPlatform.Plugins.HandlerPlugin.AccountPlan
{
    /// <summary>
    /// Entry point for custom business logic execution
    /// </summary>
    public class HandlerAccountPlanUpdatePostOperationSynchronous : IAbstractFactoryAccountPlan
    {
        /// <summary>
        /// RuleTriggerAccountPlanUpdatePostOperationSynchronous Class is TRUE.
        /// HandlerAccountPlanUpdatePostOperationSynchronous Class used to add business logic.
        /// </summary>
        /// <param name="contextValidationPlugin"></param>
        /// <param name="dataverseContext"></param>
        /// <exception cref="NotImplementedException"></exception>
        public void ProcessPluginAccountPlan(ref ContextValidationPlugin contextValidationPlugin, IContext<ISi_AccountPlan> dataverseContext)
        {
            throw new NotImplementedException(); //TODO pour la copie du Account Plan 
        }
    }
}
