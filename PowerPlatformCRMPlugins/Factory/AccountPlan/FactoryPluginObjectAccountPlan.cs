using PowerPlatform.Plugins.HandlerPlugin.AccountPlan;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Factory.AccountPlan
{
    public class FactoryPluginObjectAccountPlan
    {
        public IAbstractFactoryAccountPlan InstanciatePlugin(ContextValidationPlugin contextValidationPlugin)
        {
            IAbstractFactoryAccountPlan abstractFactoryAccountPlan = null;

            switch(contextValidationPlugin.NamespaceClassEnum)
            {
                case EnumPluginContext.NamespaceClass.RuleTriggerAccountPlanUpdatePostOperationSynchronous:
                    abstractFactoryAccountPlan = new HandlerAccountPlanUpdatePostOperationSynchronous();
                    break;
                case EnumPluginContext.NamespaceClass.RuleTriggerAccountPlanUpdatePreOperationSynchronous:
                    abstractFactoryAccountPlan = new HandlerAccountPlanUpdatePreOperationSynchronous();
                    break;
                case EnumPluginContext.NamespaceClass.RuleTriggerAccountPlanCreatePreValidationSynchronous:
                    abstractFactoryAccountPlan = new HandlerAccountPlanCreatePreValidationSynchronous();
                    break;
                default:
                    break;
            }
            return abstractFactoryAccountPlan;
        }
    }
}
