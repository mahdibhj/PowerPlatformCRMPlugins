using System;
using DataverseModel;
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Repository
{
    public class CallReportRepository : DataverseRepository<ISi_CallReport>
    {
        public CallReportRepository(IContext<ISi_CallReport> dataverseContext) : base(dataverseContext)
        {
        }

        /// <summary>
        /// Update the account plan.
        /// </summary>
        /// <param name="entity"></param>
        public override void Save(ISi_CallReport entity)
        {
            OrganizationService.Update(entity);
        }

        public override void Disassociate(string entityLogicalName, EntityReference entityReference, Relationship relationShip, EntityReferenceCollection relatedEntities)
        {
            OrganizationService.Disassociate(entityLogicalName,  entityReference.Id, relationShip, relatedEntities);
        }

    }
}
