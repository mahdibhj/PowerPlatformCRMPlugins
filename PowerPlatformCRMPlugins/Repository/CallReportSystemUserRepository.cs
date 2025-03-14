using DataverseModel;
using PowerPlatform.Plugins.Infrastructure;

namespace PowerPlatform.Plugins.Repository
{
    public class CallReportSystemUserRepository : DataverseRepository<IsI_CallReport_SystemUser>
    {
        public CallReportSystemUserRepository(IContext<IsI_CallReport_SystemUser> dataverseContext) : base(dataverseContext)
        {
        }
    }
}
