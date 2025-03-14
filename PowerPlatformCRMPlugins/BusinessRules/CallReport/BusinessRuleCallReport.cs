using System;
using DataverseModel;
using Microsoft.Xrm.Sdk.Messages;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatformCRMPlugins.BusinessRules.CallReport;

namespace PowerPlatform.Plugins.BusinessRules.CallReport
{
    public class BusinessRuleCallReport
    {
        private readonly BusinessRuleUpdateCR businessRuleUpdate;
        private readonly BusinessRuleCreateCR businessRuleCreate;
        private readonly BusinessRuleAssignCR businessRuleAssign;
        private readonly BusinessRuleAssociateCR businessRuleAssociate;
        public BusinessRuleCallReport()
        {
            businessRuleUpdate = new BusinessRuleUpdateCR();
            businessRuleCreate = new BusinessRuleCreateCR();
            businessRuleAssign = new BusinessRuleAssignCR();
            businessRuleAssociate = new BusinessRuleAssociateCR();
        }
        public void ApplyBusinessRuleUpdatePreOperation(IContext<ISi_CallReport> contextCallReport)
        {
            businessRuleUpdate.ApplyBusinessRuleUpdateAttendeesYesBlockingSave(contextCallReport);
            businessRuleUpdate.ApplyBusinessRuleUpdateAttendeesNoRemovingAttendeesTeam(contextCallReport);
        }

        public void ApplyBusinessRuleCreatePreValidation(IContext<ISi_CallReport> contextCallReport)
        {
            businessRuleCreate.ApplyBusinessRuleCreateAttendeesYesBlockingSave(contextCallReport);
        }

        public void ApplyBusinessRuleCreatePostOperation(IContext<ISi_CallReport> contextCallReport)
        {
            businessRuleCreate.ApplyBusinessRuleCreateCallReportAssociateWithAccountPlans(contextCallReport);
        }

        public void ApplyBusinessRuleAssignPreValidation(IContext<ISi_CallReport> contextCallReport)
        {
            businessRuleAssign.ApplyBusinessRuleManagerInAmplcTeamBlockingAssign(contextCallReport);
        }
        public void ApplyBusinessRuleAssociatePreValidation(IContext<ISi_CallReport> contextCallReport)
        {
            businessRuleAssociate.ApplyBusinessRuleAssociateBlockManagerInAMPLC(contextCallReport);
        }
    }
}
