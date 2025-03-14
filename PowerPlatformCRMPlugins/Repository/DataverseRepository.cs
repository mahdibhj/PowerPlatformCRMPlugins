using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using PowerPlatform.Plugins.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace PowerPlatform.Plugins.Repository
{
    public class DataverseRepository<T> : IDataverseRepository<T> where T : Entity
    {
        protected IOrganizationServiceFactory OrganizationServiceFactory { get; set; }
        protected IOrganizationService OrganizationService { get; set; }

        protected DataverseRepository(IContext<T> dataverseContext)
        {
            OrganizationServiceFactory = dataverseContext.DataverseContext.OrganizationServiceFactory;
            OrganizationService = dataverseContext.DataverseContext.OrganizationService;
        }

        public virtual void Associate(string entityLogicalName, EntityReference entityReference, Relationship relationShip, EntityReferenceCollection relatedEntities)
        {
            throw new NotImplementedException();
        }
        public virtual void Disassociate(string entityLogicalName, EntityReference entityReference, Relationship relationShip, EntityReferenceCollection relatedEntities)
        {
            throw new NotImplementedException();
        }

        public virtual Guid Create(T entity)
        {
            throw new NotImplementedException();
        }

        public virtual void Delete(T entity)
        {
            throw new NotImplementedException();
        }

        public virtual SetStateResponse Disable(SetStateRequest setStateRequest)
        {
            throw new NotImplementedException();
        }

        public virtual void Execute(OrganizationRequestCollection collection)
        {
            throw new NotImplementedException();
        }

        public virtual void Execute(AssociateRequest request)
        {
            throw new NotImplementedException();
        }

        public virtual T Find(Guid id)
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<T> FindAll()
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<T> FindAll(QueryExpression qe)
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<T> FindAllForDictionary(QueryExpression qe)
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<T> FindAllWithFilter(params object[] args)
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<T> FindByFieldStringType(string attributeName, string value)
        {
            throw new NotImplementedException();
        }

        public virtual T FindByName(string attributeName, string value)
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<T> FindByNameAndStatus(string attributeName, int statecode, int statuscode)
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<T> FindFor(Expression<Func<T, bool>> predicate)
        {
            throw new NotImplementedException();
        }

        public virtual IEnumerable<T> FindFor(QueryBase query)
        {
            throw new NotImplementedException();
        }

        public virtual T FindWithFilter(params object[] args)
        {
            throw new NotImplementedException();
        }

        public virtual string GetOptionSetValueLabel(string fieldName, int optionSetValue)
        {
            throw new NotImplementedException();
        }

        public virtual void LoadProperty(T entity, string relationshipSchemaName)
        {
            throw new NotImplementedException();
        }

        public virtual void Save(T entity)
        {
            throw new NotImplementedException();
        }

        public virtual void SaveWithOrganizationService(T entity)
        {
            throw new NotImplementedException();
        }
    }
}
