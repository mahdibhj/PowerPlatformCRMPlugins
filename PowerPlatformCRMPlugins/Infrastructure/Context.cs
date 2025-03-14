using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PowerPlatform.Plugins.Infrastructure
{
    public class Context<T> : IContext<T> where T : Entity
    {
        #region Properties

        public string ContextName { get; set; }
        public string ConnectedOrgFriendlyName { get; set; }
        public string PowerPlatformUrl { get; set; }
        public IContextService ContextService { get; set; }
        public IDataverseContext<T> DataverseContext { get; set; }
        public ILocalPluginContext LocalPluginContext { get; set; }
        #endregion

        #region Constructor with parameters

        public Context(string nameContext, string connectedOrgFriendlyName, string powerPlatformUrl, IContextService contextService, IDataverseContext<T> dataverseContext, ILocalPluginContext localPluginContext)
        {
            ContextName = nameContext;
            ConnectedOrgFriendlyName = connectedOrgFriendlyName;
            PowerPlatformUrl = powerPlatformUrl;
            ContextService = contextService;
            DataverseContext = dataverseContext;
            LocalPluginContext = localPluginContext;
        }

        #endregion
    }
}
