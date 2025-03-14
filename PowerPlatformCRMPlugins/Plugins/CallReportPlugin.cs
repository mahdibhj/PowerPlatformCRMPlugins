using DataverseModel;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using PowerPlatform.Plugins.Factory;
using PowerPlatform.Plugins.Factory.CallReport;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Manager;
using PowerPlatform.Plugins.Manager.CallReport;
using System;
using System.Collections.Generic;
using System.Linq;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace PowerPlatform.Plugins
{
    public class CallReportPlugin : PluginBase
    {
        public CallReportPlugin(string unsecureConfiguration, string secureConfiguration)
            : base(typeof(CallReportPlugin)) { }


        protected override void ExecuteDataversePlugin(ILocalPluginContext localPluginContext)
        {
            if (localPluginContext == null)
                throw new ArgumentNullException(nameof(localPluginContext));

            var tracingService = localPluginContext.TracingService;
            var context = localPluginContext.PluginExecutionContext;


            if (context.InputParameters.Contains(ConstantePlugin.entity_target) && context.InputParameters[ConstantePlugin.entity_target] is Entity)
            {
                Entity entity = (Entity)context.InputParameters[ConstantePlugin.entity_target];// Obtain the target entity from the input parameters.

                // Verify that the target entity represents a callreport.                
                if (entity.LogicalName != ConstantePlugin.entity_callreport)
                    return;
            }

            try
            {
                var contextService = new ContextService(string.Empty, localPluginContext);
                var dataverseContext = new DataverseContext<ISi_CallReport>(string.Empty, context, localPluginContext);
                var globalContext = new Context<ISi_CallReport>(string.Empty, string.Empty, string.Empty, contextService, dataverseContext, localPluginContext);
                var manager = ManagerServices.BuildCallReportManager(globalContext);
                var contextValidationPlugin = manager.ProcessCallReportRuleTrigger(globalContext);

                var factory = new FactoryPluginObjectCallReport();
                var instanciatedFactory = factory.InstanciatePlugin(contextValidationPlugin);
                if (instanciatedFactory == null)
                {
                    tracingService.Trace("CallReportPlugin: no handler for {0} / stage {1}.", context.MessageName, context.Stage);
                    return;
                }
                instanciatedFactory.ProcessPluginCallReport(ref contextValidationPlugin, globalContext);

            }
            catch (FaultException<OrganizationServiceFault> ex)
            {
                throw new InvalidPluginExecutionException("An error occurred in the Call Report PLUGIN plug-in.", ex);
            }
            catch (Exception ex)
            {
                tracingService.Trace("CallReportPlugin: {0}", ex.ToString());
                throw;
            }
        }

    }
}
