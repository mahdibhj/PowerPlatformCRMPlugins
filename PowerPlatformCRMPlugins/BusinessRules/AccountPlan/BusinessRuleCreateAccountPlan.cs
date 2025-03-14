using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataverseModel;
using Microsoft.Xrm.Sdk.Query;
using Microsoft.Xrm.Sdk;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Utils.AccountPlanUtils;

namespace PowerPlatform.Plugins.BusinessRules.AccountPlan
{
    internal class BusinessRuleCreateAccountPlan
    {
        // Bloquer la création de doublons : déplacer cette méthode vers Update (champ caché)
        public void ApplyBusinessRulePreventDuplicateOnCreate(IContext<ISi_AccountPlan> context)
        {
            // Récupération de l'entité et attributs en cours
            var accountPlan = context.DataverseContext.EntityCurrent;
            Guid accountId = accountPlan.ISi_Account?.Id ?? Guid.Empty;
            Guid ownerId = accountPlan.OwnerId?.Id ?? Guid.Empty;
            int statusCodeVal = accountPlan.StatusCode.HasValue ? (int)accountPlan.StatusCode.Value : 0;


            // Appeler la requête pour chercher les doublons
            var query = QueryUtils.FetchDuplicateAccountPlanQuery(
                accountId, //owner id
                accountPlan.ISi_AnneE,
                ownerId,
                statusCodeVal
            );


            var service = context.LocalPluginContext.PluginUserService;
            var existing = service.RetrieveMultiple(query);

            // Bloquer la création si doublon trouvé
            if (existing.Entities.Count > 0)
            {
                throw new InvalidPluginExecutionException("An Account Plan copy already exists for the same target year.");
            }
        }
    }
}
