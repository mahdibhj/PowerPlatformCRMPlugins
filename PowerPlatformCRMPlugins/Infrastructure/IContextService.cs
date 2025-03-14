
using Microsoft.Xrm.Sdk;
using System;

namespace PowerPlatform.Plugins.Infrastructure
{
    public interface IContextService
    {
        string ServiceName { get; set; }
        IOrganizationService OrganizationService { get; set; }
        IOrganizationServiceFactory OrganizationServiceFactory { get; set; }
        Guid UserId { get; set; }
        string OrganizationName { get; set; }
        Guid OrganizationId { get; set; }
    }
}
