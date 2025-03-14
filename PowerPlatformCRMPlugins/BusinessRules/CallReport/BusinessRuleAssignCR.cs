using DataverseModel;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.Infrastructure;
using System.Linq;
using System;
using System.Threading;
using Microsoft.Crm.Sdk.Messages;

namespace PowerPlatform.Plugins.BusinessRules.CallReport
{
    public class BusinessRuleAssignCR
    {
        public void ApplyBusinessRuleManagerInAmplcTeamBlockingAssign(IContext<ISi_CallReport> context)
        {           
            Guid crOwnerIdNext = context.LocalPluginContext.PluginExecutionContext.InputParameters.TryGetValue("Assignee", out var a) && a is EntityReference er ? er.Id : Guid.Empty;
            if (crOwnerIdNext == (context.DataverseContext.EntityPrevious.OwnerId?.Id ?? Guid.Empty))
            {
                return;
            }

            Guid callReportId = context.LocalPluginContext.PluginExecutionContext.InputParameters.TryGetValue("Target", out var b) && b is EntityReference ercr ? ercr.Id : Guid.Empty;
            var service = context.LocalPluginContext.PluginUserService;
            var query = QueryUtils.BuildSystemUserRelationsQuery(callReportId);
            var relations = service.RetrieveMultiple(query).Entities;
            bool managerInGrid = relations.Any(r =>
                r.Contains("systemuser.systemuserid") &&  
                ((Guid)((AliasedValue)r["systemuser.systemuserid"]).Value) 
                    == crOwnerIdNext
            );
            if (managerInGrid)
                throw new InvalidPluginExecutionException(
                    "The manager of the CR cannot be added to the AMPLC Grid."
                );
        }
    }
}
