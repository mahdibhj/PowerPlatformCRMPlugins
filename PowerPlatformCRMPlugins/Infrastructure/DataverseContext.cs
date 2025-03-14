using Microsoft.Xrm.Sdk;
using System;

namespace PowerPlatform.Plugins.Infrastructure
{
    public class DataverseContext<T> : IDataverseContext<T> where T : Entity, new()
    {
        public string NameServices { get ; set; }
        public ITracingService TracingService { get ; set ; }
        public IOrganizationServiceFactory OrganizationServiceFactory { get; set; }
        public IOrganizationService OrganizationService { get; set; }
        public Guid UserId { get; set; }
        public string NameProcess { get; set; }
        public string Message { get; set; }
        public bool Synchronous { get; set; }
        public int Stage { get; set; }
        public Entity EntityInput { get; set; }
        public T EntityCurrent { get; set; }
        public T EntityPrevious { get; set; }
        public T EntityNext { get; set; }
        public EntityReference EntityInputReference { get; set; }
        public Guid UserInitiatorId { get; set; }
        public string NameOrganization { get; set; }


        public DataverseContext(string nameServices, IPluginExecutionContext pluginExecutionContext, ILocalPluginContext context)
        {
            NameServices = nameServices;
            Message = pluginExecutionContext.MessageName;
            Stage = pluginExecutionContext.Stage;
            Synchronous = pluginExecutionContext.Mode == 0;
            EntityInput = pluginExecutionContext.InputParameters["Target"] as Entity;
            EntityCurrent = EntityInput?.ToEntity<T>();
            EntityInputReference = pluginExecutionContext.InputParameters["Target"] as EntityReference;
            var instance = Activator.CreateInstance<T>();
            var preEntityImage = GetPreEntityImage(pluginExecutionContext, "PreImage"); //instance.LogicalName
            var postEntityImage = GetPostEntityImage(pluginExecutionContext, "PostImage"); //instance.LogicalName
            EntityPrevious = preEntityImage?.ToEntity<T>();
            EntityNext = postEntityImage?.ToEntity<T>();
            UserId = pluginExecutionContext.UserId;
            UserInitiatorId = pluginExecutionContext.InitiatingUserId;
            NameOrganization = pluginExecutionContext.OrganizationName;
            OrganizationServiceFactory = context.OrgSvcFactory;
            OrganizationService = context.InitiatingUserService;
        }

        /// <summary>
        /// Extension Method to retrieve the pre-image of the entity
        /// </summary>
        /// <param name="context"></param>
        /// <param name="imageName"></param>
        /// <returns></returns>
        private static Entity GetPreEntityImage(IPluginExecutionContext context, string imageName)
        {
            if (string.IsNullOrEmpty(imageName) || context == null || !context.PreEntityImages.Contains(imageName))
                return null;
            return context.PreEntityImages[imageName];
        }

        /// <summary>
        /// Extension Method to retrieve the post-image of the entity
        /// </summary>
        /// <param name="context"></param>
        /// <param name="imageName"></param>
        /// <returns></returns>
        private static Entity GetPostEntityImage(IPluginExecutionContext context, string imageName)
        {
            if (context.MessageName == "Delete")
                return null;
            if (string.IsNullOrEmpty(imageName) || !context.PostEntityImages.Contains(imageName))
                return null;
            return context.PostEntityImages[imageName];
        }
    }
}
