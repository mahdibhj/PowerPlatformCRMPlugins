using System;
using System.Linq;
using System.Runtime.Remoting.Services;
using DataverseModel;
using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using PowerPlatform.Plugins.Infrastructure;
using PowerPlatform.Plugins.Repository;

namespace PowerPlatform.Plugins.BusinessRules.CallReport
{
    public class BusinessRuleUpdateCR
    {
        public void ApplyBusinessRuleUpdateAttendeesYesBlockingSave(IContext<ISi_CallReport> context)
        {
            ISi_CallReport callReport = context.DataverseContext.EntityPrevious;
            var service = context.LocalPluginContext.PluginUserService;

            if (context.DataverseContext.EntityCurrent.ISi_Attended.HasValue && context.DataverseContext.EntityCurrent.ISi_Attended != true ) 
            {
                return;
            }

            if ( !(context.DataverseContext.EntityCurrent.ISi_Attended.HasValue) && context.DataverseContext.EntityPrevious.ISi_Attended != true) 
            {
                return;
            }
            // Charger les enregistrements AMPLC (ISi_AccountPlan_ISi_CallReport), ici on peut utiliser EntityPreviou car les modifications AMPLC s'enregistrent à la volée
            var query = QueryUtils.BuildSystemUserRelationsQuery(callReport.Id);
            var relations = service.RetrieveMultiple(query).Entities;
            // Si Attendees Oui & Si la grille est vide --> Erreur
            if (!relations.Any())
                throw new InvalidPluginExecutionException("The AMPLC Grid is empty – add a record.");
            //Si Attendees Oui & Si le manager du CR (ownerid) est dans la grille AMPLC --> Erreur
            var ownerRef = context.DataverseContext.EntityCurrent.OwnerId;
            Guid crOwnerId = default(Guid);
            if (ownerRef != null)
            {
                crOwnerId = context.DataverseContext.EntityCurrent.OwnerId.Id;
            }
            else
            {
                crOwnerId = context.DataverseContext.EntityPrevious.OwnerId.Id;                
            }

            bool managerInGrid = relations.Any(r =>
                r.Contains("systemuser.systemuserid") &&                       // l'attribut lié existe
                ((Guid)((AliasedValue)r["systemuser.systemuserid"]).Value)     // on récupère le Guid du SystemUser
                    == crOwnerId 
            );

            if (managerInGrid)
                throw new InvalidPluginExecutionException(
                    "The manager of the CR cannot be added to the AMPLC Grid."
                );



            if (context.DataverseContext.EntityCurrent.ISi_NumberOfAttendees == null)
            {
                if (context.DataverseContext.EntityPrevious.ISi_NumberOfAttendees == null)
                    {
                    throw new InvalidPluginExecutionException(
                        "The field « Number of Attendees » is null, please select a value."
                    );
                }
            }

            int attendeesCount;

            if (context.DataverseContext.EntityCurrent.ISi_NumberOfAttendees != null)
            {
                switch (context.DataverseContext.EntityCurrent.ISi_NumberOfAttendees.Value)
                {
                    case ISi_NumberOfAttendees.One:
                        attendeesCount = 1;
                        break;
                    case ISi_NumberOfAttendees.Two:
                        attendeesCount = 2;
                        break;
                    default:
                        attendeesCount = 0;
                        break;
                }
            }
            else if (context.DataverseContext.EntityPrevious.ISi_NumberOfAttendees != null)
            {
                switch (context.DataverseContext.EntityPrevious.ISi_NumberOfAttendees.Value)
                {
                    case ISi_NumberOfAttendees.One:
                        attendeesCount = 1;
                        break;
                    case ISi_NumberOfAttendees.Two:
                        attendeesCount = 2;
                        break;
                    // …etc…
                    default:
                        attendeesCount = 0;
                        break;
                }
            }
            else 
            {
                attendeesCount = 0;
            }

            // Erreur si le count de la grille != nombre d'Attendees
            if (attendeesCount != relations.Count )
            throw new InvalidPluginExecutionException(
                $"The number of Attendees ({attendeesCount}) should be equal to the number of records in the AMPLC Grid ({relations.Count})."
            ); 
        }


        public void ApplyBusinessRuleUpdateAttendeesNoRemovingAttendeesTeam(IContext<ISi_CallReport> context)
        {
            
            ISi_CallReport callReport = context.DataverseContext.EntityPrevious;
            var service = context.LocalPluginContext.PluginUserService;

            if (context.DataverseContext.EntityCurrent.ISi_Attended == true || (!(context.DataverseContext.EntityCurrent.ISi_Attended.HasValue) && context.DataverseContext.EntityPrevious.ISi_Attended == true) )
                return;

            //Si attendees est Non & que la grille.count > 0 --> vider la grille
            // Charger les enregistrements AMPLC (ISi_AccountPlan_ISi_CallReport)
            var query = QueryUtils.BuildSystemUserRelationsQuery(callReport.Id);

            var relations = service.RetrieveMultiple(query).Entities.Select(e => e.ToEntity<IsI_CallReport_SystemUser>()).ToList();

            var target = context.LocalPluginContext.PluginExecutionContext.InputParameters["Target"] as Entity;


            // Si la grille est non vide --> la vider
            if (relations.Any())
            {
                var relationship = new Relationship(ConstantePlugin.relationship_CallReport_SystemUser);

                foreach (var rel in relations)
                {
                    var callReportRef = new EntityReference(ISi_CallReport.EntityLogicalName, rel.ISi_CallReportId.Value);
                    var relatedEntities = new EntityReferenceCollection
                     {
                        new EntityReference(SystemUser.EntityLogicalName, rel.SystemUserId.Value)
                     };
                    //Il faut disassocier les records
                    service.Disassociate(
                        callReportRef.LogicalName,    // Nom logique de l'entité parente (isi_callreport)
                        callReportRef.Id,             // Id de l'enregistrement CallReport
                        relationship,                 // Relationship (schema name)
                        relatedEntities               // Collection d'EntityReference à désassocier
                    );
                }
                target["isi_numberofattendees"] = null;
            }
        }
    }
}
