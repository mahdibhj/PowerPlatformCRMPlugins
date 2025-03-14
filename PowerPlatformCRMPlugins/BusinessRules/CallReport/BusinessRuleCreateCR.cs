using System;
using System.Linq;
using DataverseModel;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Repository;

namespace PowerPlatform.Plugins.BusinessRules.CallReport
{
    public class BusinessRuleCreateCR
    {
        public void ApplyBusinessRuleCreateAttendeesYesBlockingSave(IContext<ISi_CallReport> context)
        {            
            ISi_CallReport callReport = context.DataverseContext.EntityCurrent;
            var service = context.LocalPluginContext.PluginUserService;
            // 1) Si Attended != Oui, on ne fait rien
            if (context.DataverseContext.EntityCurrent.ISi_Attended != true)
            {
                return;
            }
            //Si Attendees Oui & le nombre d'Attendees = To Define ou Null --> Erreur
            if (callReport.ISi_NumberOfAttendees == ISi_NumberOfAttendees.ToDefine || callReport.ISi_NumberOfAttendees == null)
            {
                throw new InvalidPluginExecutionException(
                    "The number of attendees cannot be “To Define” or empty when Attendees is Yes."
                );
            }
        }

        public void ApplyBusinessRuleCreateCallReportAssociateWithAccountPlans(IContext<ISi_CallReport> context)
        {
            //Après la création du CR : Associer le CR au Account Plan
            ISi_CallReport callReport = context.DataverseContext.EntityCurrent;
            ISi_CallReport nextCallReport = context.DataverseContext.EntityNext;
            // Si aucun compte associé, on sort
            var accountRef = callReport.ISi_Account;
            if (accountRef == null)
                return;
            var orgService = context.ContextService.OrganizationService;
            // Rechercher tous les AccountPlan liés au même compte
            var planQuery = QueryUtils.AssociateCallReportsAccountPlanRelationsQuery(accountRef.Id);
            var currentYear = DateTime.Today.Year;
            var accountPlan = orgService.RetrieveMultiple(planQuery).Entities.Select(e => e.ToEntity<ISi_AccountPlan>()).ToList().Where(a => a.CreatedOn.Value.ExtractYearDateTime()==currentYear.ToString()
                                                                                                                                    && a.StateCode== ISi_AccountPlan_StateCode.Active).FirstOrDefault();
            if (accountPlan == null)
                return;
            var relationship = new Relationship(ConstantePlugin.relationship_AccountPlan_CallReport);
            var referenceAccountPlan = new EntityReference(ISi_AccountPlan.EntityLogicalName, accountPlan.ISi_AccountPlanId.Value);
            var relatedEntities = new EntityReferenceCollection();
            relatedEntities.Add(new EntityReference(ISi_CallReport.EntityLogicalName, nextCallReport.ISi_CallReportId.Value));
            orgService.Associate(ISi_AccountPlan.EntityLogicalName, referenceAccountPlan.Id, relationship, relatedEntities);
        }
    }
}
