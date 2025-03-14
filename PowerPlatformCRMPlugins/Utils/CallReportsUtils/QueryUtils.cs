using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using Microsoft.Xrm.Sdk.Query;

namespace PowerPlatform.Plugins.BusinessRules.CallReport
{
    public class QueryUtils
    {



        public static QueryExpression BuildSystemUserRelationsQuery(Guid callReportId)
        {
            var query = new QueryExpression(IsI_CallReport_SystemUser.EntityLogicalName)
            {
                ColumnSet = new ColumnSet(true),
                Criteria = new FilterExpression
                {
                    Conditions =
                    {
                        new ConditionExpression("isi_callreportid", ConditionOperator.Equal, callReportId)
                    }
                }
            };

            // Jointure vers systemUser pour obtenir SystemUserId
            var link = new LinkEntity(
                IsI_CallReport_SystemUser.EntityLogicalName,
                SystemUser.EntityLogicalName,
                IsI_CallReport_SystemUser.Fields.SystemUserId,
                SystemUser.PrimaryIdAttribute,
                JoinOperator.Inner)
            {
                Columns = new ColumnSet(SystemUser.PrimaryIdAttribute),
                EntityAlias = "systemuser"
            };
            query.LinkEntities.Add(link);

            return query;
        }

        public static QueryExpression BuildCallReportRelationsQuery(Guid callReportId)
        {
            var query = new QueryExpression(IsI_CallReport_SystemUser.EntityLogicalName)
            {
                ColumnSet = new ColumnSet(true),
                Criteria = new FilterExpression
                {
                    Conditions =
                    {
                        new ConditionExpression(
                            IsI_CallReport_SystemUser.Fields.ISi_CallReportId,
                            ConditionOperator.Equal,
                            callReportId)
                    }
                }
            };

            // Jointure vers AccountPlan pour obtenir OwnerId
            query.LinkEntities.Add(new LinkEntity
            {
                LinkFromEntityName = ISi_AccountPlan_ISi_CallReport.EntityLogicalName,
                LinkFromAttributeName = ISi_AccountPlan_ISi_CallReport.Fields.ISi_AccountPlanId,
                LinkToEntityName = ISi_AccountPlan.EntityLogicalName,
                LinkToAttributeName = ISi_AccountPlan.PrimaryIdAttribute,
                Columns = new ColumnSet(ISi_AccountPlan.Fields.OwnerId),
                EntityAlias = "accountplan"
            });

            return query;
        }


        public static QueryExpression AssociateCallReportsAccountPlanRelationsQuery(Guid accountId)
        {
            {
                var query = new QueryExpression(ISi_AccountPlan.EntityLogicalName)
                {
                    ColumnSet = new ColumnSet(ISi_AccountPlan.PrimaryIdAttribute),
                    Criteria = new FilterExpression
                    {
                        Conditions =
                    {
                        new ConditionExpression(
                            ISi_AccountPlan.Fields.ISi_Account,
                            ConditionOperator.Equal,
                            accountId)
                    }
                    }
                };

                return query;
            }

        }
    }
}
