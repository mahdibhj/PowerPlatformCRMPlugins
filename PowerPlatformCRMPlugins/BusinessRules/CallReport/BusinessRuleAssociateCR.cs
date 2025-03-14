using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using PowerPlatform.Plugins.BusinessRules.CallReport;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatformCRMPlugins.BusinessRules.CallReport
{
    internal class BusinessRuleAssociateCR
    {
        public void ApplyBusinessRuleAssociateBlockManagerInAMPLC(IContext<ISi_CallReport> context)
        {
            // Vue que le PRT ne permet pas de mentionner les Primary & Secondary entities, retour si ce n'est pas CR
            if (context.DataverseContext.EntityInputReference.LogicalName != "isi_callreport")
                return;
            ISi_CallReport callReport = context.DataverseContext.EntityCurrent;
            EntityReference callReportRef = context.DataverseContext.EntityInputReference;

            // 2) Retrieve just the ownerid attribute:
            var callReportEntity = context.DataverseContext.OrganizationService.Retrieve(
                callReportRef.LogicalName,
                callReportRef.Id,
                new ColumnSet("ownerid")
            );

            // 3) Extract the OwnerId as a Guid:
            var ownerRef = (EntityReference)callReportEntity["ownerid"];
            Guid callReportOwnerId = ownerRef.Id;
            Guid sysUserId = Guid.Empty;
            var parameters = context.LocalPluginContext.PluginExecutionContext.InputParameters;
            if (parameters.Contains("RelatedEntities") && parameters["RelatedEntities"] is EntityReferenceCollection relatedEntities)
            {
                // Avec LINQ : on cherche la première EntityReference à LogicalName "systemuser"
                var sysUserRef = relatedEntities
                    .FirstOrDefault(er =>
                        er.LogicalName.Equals("systemuser", StringComparison.OrdinalIgnoreCase));

                if (sysUserRef != null)
                {
                    sysUserId = sysUserRef.Id;
                }
            }
            if (sysUserId == callReportOwnerId)
                throw new InvalidPluginExecutionException("The manager of the CR cannot be added to the AMPLC Grid.");
        }
    }
}
