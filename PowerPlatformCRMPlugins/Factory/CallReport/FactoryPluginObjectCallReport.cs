using PowerPlatform.Plugins.HandlerPlugin.CallReport;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatformCRMPlugins.HandlerPlugin.CallReport;

namespace PowerPlatform.Plugins.Factory.CallReport
{
    public class FactoryPluginObjectCallReport
    {
        public IAbstractFactoryCallReport InstanciatePlugin(ContextValidationPlugin contextValidationPlugin)
        {
            IAbstractFactoryCallReport abstractFactoryCallReport = null;

            switch(contextValidationPlugin.NamespaceClassEnum)
            {
                case EnumPluginContext.NamespaceClass.RuleTriggerCallReportCreatePostOperationSynchronous:
                    abstractFactoryCallReport = new HandlerCallReportCreatePostOperationSynchronous();
                    break;

                case EnumPluginContext.NamespaceClass.RuleTriggerCallReportCreatePreValidationSynchronous:
                    abstractFactoryCallReport = new HandlerCallReportCreatePreValidationSynchronous();  
                    break;

                case EnumPluginContext.NamespaceClass.RuleTriggerCallReportUpdatePreOperationSynchronous:
                    abstractFactoryCallReport = new HandlerCallReportUpdatePreOperationSynchronous();
                    break;

                case EnumPluginContext.NamespaceClass.RuleTriggerCallReportUpdatePostOperationSynchronous:
                    abstractFactoryCallReport = new HandlerCallReportUpdatePostOperatinSynchronous();
                    break;

                case EnumPluginContext.NamespaceClass.RuleTriggerCallReportAssignPreValidationSynchronous:
                    abstractFactoryCallReport = new HandlerCallReportAssignPreValidationSynchronous();
                    break;
                case EnumPluginContext.NamespaceClass.RuleTriggerCallReportAssociatePreValidationSynchronous:
                    abstractFactoryCallReport = new HandlerCallReportAssociatePreValidationSynchronos();
                    break;
                default:
                    break;
            }
            return abstractFactoryCallReport;
        }

    }
}
