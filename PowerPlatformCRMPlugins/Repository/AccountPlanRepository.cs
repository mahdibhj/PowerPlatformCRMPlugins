using System;
using DataverseModel;
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Repository
{
    public class AccountPlanRepository : DataverseRepository<ISi_AccountPlan>
    {
        public AccountPlanRepository(IContext<ISi_AccountPlan> dataverseContext) : base(dataverseContext)
        {
        }

        /// <summary>
        /// Update the account plan.
        /// </summary>
        /// <param name="entity"></param>
        public override void Save(ISi_AccountPlan entity)
        {
            OrganizationService.Update(entity);
        }

        /// <summary>
        /// Associate the related entities to Account Plan
        /// </summary>
        /// <param name="entityLogicalName"></param>
        /// <param name="entityReference"></param>
        /// <param name="relationShip"></param>
        /// <param name="relatedEntities"></param>
        public override void Associate(string entityLogicalName, EntityReference entityReference, Relationship relationShip, EntityReferenceCollection relatedEntities)
        {
            OrganizationService.Associate(entityLogicalName, entityReference.Id, relationShip, relatedEntities);
        }
    }
}
