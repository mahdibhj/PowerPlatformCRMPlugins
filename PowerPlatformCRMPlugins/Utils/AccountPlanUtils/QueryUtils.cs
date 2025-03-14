using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;

namespace PowerPlatform.Plugins.Utils.AccountPlanUtils
{
    internal class QueryUtils
    {
        public static QueryExpression FetchDuplicateAccountPlanQuery(
            Guid accountId,
            string annee,
            Guid ownerId,
            int statusCodeVal
        )
        {
            var query = new QueryExpression(ISi_AccountPlan.EntityLogicalName)
            {
                ColumnSet = new ColumnSet(true),   // true pour tous les champs, ou listez les champs dont vous avez besoin
                Criteria = new FilterExpression(LogicalOperator.And)
                {
                    Conditions =
                {
                    new ConditionExpression("isi_account", ConditionOperator.Equal, accountId),
                    new ConditionExpression("isi_annee", ConditionOperator.Equal, annee),
                    new ConditionExpression("ownerid", ConditionOperator.Equal, ownerId),
                    new ConditionExpression("statuscode", ConditionOperator.Equal, statusCodeVal),
                }
                }
            };


            return query;
        }
    }
}
