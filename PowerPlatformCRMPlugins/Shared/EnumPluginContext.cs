
namespace PowerPlatform.Plugins
{
    public class EnumPluginContext
    {
        public enum Message
        {
            Update,
            Create,
            Delete,
            Associate,
            Assign
                //TODO etc.
        }

        public enum NamespaceClass
        {
            RuleTriggerAccountPlanCreatePreValidationSynchronous,
            RuleTriggerAccountPlanUpdatePostOperationSynchronous,
            RuleTriggerAccountPlanUpdatePreValidationSynchronous,
            RuleTriggerAccountPlanUpdatePreOperationSynchronous,
            RuleTriggerCallReportCreatePostOperationSynchronous,
            RuleTriggerCallReportCreatePreValidationSynchronous,
            RuleTriggerCallReportUpdatePostOperationSynchronous,
            RuleTriggerCallReportUpdatePreOperationSynchronous,
            RuleTriggerCallReportAssignPreValidationSynchronous,
            RuleTriggerCallReportAssociatePreValidationSynchronous,
            //{ Rule_Trigger_Entity_Message_Step_Sync }
            //TODO
        }
    }
}
