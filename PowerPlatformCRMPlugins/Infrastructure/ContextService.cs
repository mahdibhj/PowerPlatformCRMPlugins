using Microsoft.Xrm.Sdk;
using System;

namespace PowerPlatform.Plugins.Infrastructure
{
    public class ContextService : IContextService
    {
        public string ServiceName { get; set; }
        public IOrganizationService OrganizationService { get; set; }
        public IOrganizationServiceFactory OrganizationServiceFactory { get; set; }
        public Guid UserId { get ; set ; }
        public string OrganizationName { get; set; }
        public Guid OrganizationId { get; set; }

        public ContextService(string serviceName, ILocalPluginContext localPluginContext) 
        {
            ServiceName = serviceName;
            OrganizationService = localPluginContext.PluginUserService;
            OrganizationServiceFactory = localPluginContext.OrgSvcFactory;
            UserId = localPluginContext.PluginExecutionContext.UserId;
            OrganizationId = localPluginContext.PluginExecutionContext.OrganizationId;
            OrganizationName = localPluginContext.PluginExecutionContext.OrganizationName;
        }
    }
}
