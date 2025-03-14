using Microsoft.Crm.Sdk.Messages;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Messages;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace PowerPlatform.Plugins.Repository
{
    public interface IDataverseRepository<T> where T : Entity
    {
        T Find(Guid id);

        IEnumerable<T> FindAllWithFilter(params object[] args);
        T FindWithFilter(params object[] args);

        IEnumerable<T> FindFor(Expression<Func<T, bool>> predicate);

        IEnumerable<T> FindFor(QueryBase query);

        IEnumerable<T> FindAll();

        IEnumerable<T> FindAll(QueryExpression qe);

        IEnumerable<T> FindAllForDictionary(QueryExpression qe);

        T FindByName(string attributeName, string value);

        IEnumerable<T> FindByFieldStringType(string attributeName, string value);

        IEnumerable<T> FindByNameAndStatus(string attributeName, int statecode, int statuscode);

        void Save(T entity);

        void SaveWithOrganizationService(T entity);

        void Execute(OrganizationRequestCollection collection);

        void Execute(AssociateRequest request);

        void LoadProperty(T entity, string relationshipSchemaName);

        Guid Create(T entity);

        void Associate(string entityLogicalName, EntityReference entityReference, Relationship relationShip, EntityReferenceCollection relatedEntities);
        void Disassociate(string entityLogicalName, EntityReference entityReference, Relationship relationShip, EntityReferenceCollection relatedEntities);

        void Delete(T entity);

        SetStateResponse Disable(SetStateRequest setStateRequest);

        string GetOptionSetValueLabel(string fieldName, int optionSetValue);
    }
}
