using Microsoft.Xrm.Sdk;
using System;

namespace PowerPlatform.Plugins.Infrastructure
{
    public interface IDataverseContext<T> where T : Entity
    {
        string NameServices { get; set; }
        ITracingService TracingService { get; set; }
        IOrganizationServiceFactory OrganizationServiceFactory { get; set; }
        IOrganizationService OrganizationService { get; set; }
        Guid UserId { get; set; }

        string NameProcess { get; set; }
        string Message { get; set; }
        bool Synchronous { get; set; }
        int Stage {  get; set; }
        Entity EntityInput { get; set; }
        T EntityCurrent { get; set; }
        T EntityPrevious { get; set; }
        T EntityNext { get; set; }
        EntityReference EntityInputReference { get; set; }
        Guid UserInitiatorId { get; set; }
        string NameOrganization { get; set; }
    }
}
