using Microsoft.Xrm.Sdk;
using System;

namespace PowerPlatform.Plugins.Infrastructure
{
    public interface IContext<T> where T : Entity
    {
        string ContextName { get; set; }
        string ConnectedOrgFriendlyName { get; set; }
        string PowerPlatformUrl { get; set; }
        IContextService ContextService { get; set; }
        IDataverseContext<T> DataverseContext { get; set; }
        ILocalPluginContext LocalPluginContext { get; set; }
    }
}
