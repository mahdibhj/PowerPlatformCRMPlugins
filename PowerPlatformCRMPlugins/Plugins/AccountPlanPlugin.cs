using System;
using System.ServiceModel;
using DataverseModel;
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.Factory.AccountPlan;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Manager;
using PowerPlatform.Plugins.Manager.AccountPlan;

namespace PowerPlatform.Plugins
{
    /// <summary>
    /// The plug-in is the front door to the Account Plan plugin.
    /// </summary>
    /// <remarks>Start with the ManagerAccountPlanAggregator To validate the use case (preoperation, update, etc...)
    /// </remarks>
    public class AccountPlanPlugin : PluginBase 
    {
        public AccountPlanPlugin(string unsecureConfiguration, string secureConfiguration)
            : base(typeof(AccountPlanPlugin)) { }
        
        protected override void ExecuteDataversePlugin(ILocalPluginContext localPluginContext)
        {
            if (localPluginContext == null)
            {
                throw new ArgumentNullException(nameof(localPluginContext));
            }            
            var tracingService = localPluginContext.TracingService; // Obtain the tracing service for use in debugging sandboxed plug-ins.
            var context = localPluginContext.PluginExecutionContext; // Obtain the execution context from the local context.

            try
                {                                                           
                    var contextService = new ContextService(string.Empty, localPluginContext);
                    var dataverseContext = new DataverseContext<ISi_AccountPlan>(string.Empty, context, localPluginContext);
                    var globalContext = new Context<ISi_AccountPlan>(string.Empty, string.Empty, string.Empty, contextService, dataverseContext, localPluginContext);
                    var manager = ManagerServices.BuildAccountPlanManager(globalContext);
                    var contextValidationPlugin = manager.ProcessAccountPlanRuleTrigger(globalContext);
                    //Factory 
                    var factory = new FactoryPluginObjectAccountPlan();
                    var instanciatedFactory = factory.InstanciatePlugin(contextValidationPlugin);
                    if (instanciatedFactory == null)
                    {
                        tracingService.Trace("AccountPlanPlugin: no handler for {0} / stage {1}.", context.MessageName, context.Stage);
                        return;
                    }
                    instanciatedFactory.ProcessPluginAccountPlan(ref contextValidationPlugin, globalContext);

                }
                catch (FaultException<OrganizationServiceFault> ex)
                {
                    throw new InvalidPluginExecutionException("An error occurred in the AccountPlan PLUGIN plug-in.", ex);
                }
            catch (Exception ex)
            {
                tracingService.Trace("AccountPlanPlugin: {0}", ex.ToString());
                throw;
            }
            
        }
    }
}