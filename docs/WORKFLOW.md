# Logique de travail

Ce document suit un événement Dataverse de bout en bout, puis détaille chaque règle métier.

## 1. Le parcours d'une requête

```mermaid
sequenceDiagram
    autonumber
    actor U as Utilisateur
    participant DV as Dataverse
    participant PL as CallReportPlugin
    participant MG as ManagerCallReportAggregator
    participant FA as FactoryPluginObjectCallReport
    participant HD as Handler
    participant BR as BusinessRule*

    U->>DV: Enregistre un Call Report (Update)
    DV->>PL: Execute(serviceProvider)<br/>Stage 20, Mode 0, Target, PreImage
    PL->>PL: Vérifie Target.LogicalName == isi_callreport
    PL->>PL: Construit Context<ISi_CallReport>
    PL->>MG: ProcessCallReportRuleTrigger(context)
    MG->>MG: Évalue chaque RuleTrigger jusqu'au premier qui correspond
    MG-->>PL: ContextValidationPlugin (UpdatePreOperationSynchronous)
    PL->>FA: InstanciatePlugin(contextValidation)
    FA-->>PL: HandlerCallReportUpdatePreOperationSynchronous
    PL->>HD: ProcessPluginCallReport(...)
    HD->>BR: ApplyBusinessRuleUpdatePreOperation(...)
    alt règle violée
        BR-->>DV: InvalidPluginExecutionException (message affiché)
        DV-->>U: Erreur, la transaction est annulée
    else règle respectée
        BR-->>DV: Target éventuellement modifié
        DV-->>U: Enregistrement réussi
    end
```

À chaque étape, le plugin trace dans le **Plugin Trace Log**. Chaque ligne est préfixée par le délai écoulé depuis la ligne précédente (`[+12ms]`), ce qui aide à mesurer les performances.

## 2. Comment le contexte est lu

`DataverseContext<T>` normalise ce que Dataverse transmet :

| Propriété | Source | Usage |
|---|---|---|
| `EntityCurrent` | `InputParameters["Target"]` (Entity) | Les colonnes **modifiées** par la requête (seulement celles-là, lors d'un Update) |
| `EntityInputReference` | `InputParameters["Target"]` (EntityReference) | Assign, Associate |
| `EntityPrevious` | Pre-image nommée **`PreImage`** | Les valeurs **avant** modification |
| `EntityNext` | Post-image nommée **`PostImage`** | Les valeurs **après** écriture (PostOperation) |

**Règle clé :** lors d'un Update, une colonne absente de *Target* n'a pas changé. Pour les champs déterminants, il faut donc lire **d'abord** `EntityCurrent`, puis se rabattre sur `EntityPrevious` si la colonne n'y est pas. Sinon, une valeur existante est prise pour `null`. Ce cas a été rencontré en développement : un *Number of Attendees* déjà renseigné passait pour vide lorsque seul *Attended* changeait.

**Assign :** seule la pre-image décrit l'état antérieur. Elle contient l'**ancien** propriétaire. Le nouveau se lit dans `InputParameters["Assignee"]`.

## 3. Règles métier : Call Report

### 3.1 Create · PreValidation : nombre de participants obligatoire
`BusinessRuleCreateCR.ApplyBusinessRuleCreateAttendeesYesBlockingSave`

- Si `isi_attended` ≠ Oui → rien à faire.
- Si `isi_numberofattendees` est vide ou vaut « To Define » → **erreur** : *The number of attendees cannot be “To Define” or empty when Attendees is Yes.*

### 3.2 Create · PostOperation : rattachement à l'Account Plan
`BusinessRuleCreateCR.ApplyBusinessRuleCreateCallReportAssociateWithAccountPlans`

1. Sans compte (`isi_account`) sur le CR → fin.
2. Recherche des Account Plans du même compte.
3. Sélection du premier qui est **actif** et **créé dans l'année en cours**.
4. Association N:N via la relation `isi_AccountPlan_isi_CallReport_isi_CallRe`.

> Nécessite une post-image `PostImage`, d'où vient l'ID du Call Report créé.

### 3.3 Update · PreOperation : cohérence de la grille AMPLC (Attended = Oui)
`BusinessRuleUpdateCR.ApplyBusinessRuleUpdateAttendeesYesBlockingSave`

La règle s'applique si *Attended* vaut Oui, que ce soit dans la requête ou déjà avant. Elle charge alors les lignes de `isi_callreport_systemuser` (la grille AMPLC) et vérifie trois points :

| Contrôle | Message |
|---|---|
| La grille n'est pas vide | *The AMPLC Grid is empty – add a record.* |
| Le propriétaire du CR (nouveau ou ancien) n'est pas dans la grille | *The manager of the CR cannot be added to the AMPLC Grid.* |
| *Number of Attendees* est renseigné (nouvelle valeur ou ancienne) | *The field « Number of Attendees » is null, please select a value.* |
| Le nombre de lignes de la grille égale *Number of Attendees* (One = 1, Two = 2) | *The number of Attendees (n) should be equal to the number of records in the AMPLC Grid (m).* |

Les ajouts et retraits dans la grille AMPLC sont enregistrés immédiatement par l'interface. Lire la grille en base reflète donc bien son état courant.

### 3.4 Update · PreOperation : nettoyage de la grille (Attended = Non)
`BusinessRuleUpdateCR.ApplyBusinessRuleUpdateAttendeesNoRemovingAttendeesTeam`

- La règle s'applique si *Attended* vaut Non, ou s'il est absent de la requête alors qu'il valait déjà Non.
- Chaque utilisateur de la grille est **désassocié** (relation `isi_CallReport_SystemUser_SystemUser`).
- `isi_numberofattendees` est remis à `null` dans *Target*, puisqu'on est en PreOperation.

Comportement observé en recette : passer de **Oui → Non → Oui** remet *Number of Attendees* à vide. C'est voulu : la grille a été vidée, il faut la remplir à nouveau.

### 3.5 Assign · PreValidation : nouveau propriétaire hors grille
`BusinessRuleAssignCR.ApplyBusinessRuleManagerInAmplcTeamBlockingAssign`

- Si le nouveau propriétaire (`Assignee`) est l'ancien (pre-image) → fin.
- S'il figure dans la grille AMPLC → **erreur** : *The manager of the CR cannot be added to the AMPLC Grid.*

### 3.6 Associate · PreValidation : pas de propriétaire dans la grille
`BusinessRuleAssociateCR.ApplyBusinessRuleAssociateBlockManagerInAMPLC`

- Le message Associate ne peut pas être filtré par table dans le Plugin Registration Tool. Le code ignore donc toute association dont la cible n'est pas `isi_callreport`.
- Il lit le propriétaire du CR, puis l'utilisateur ajouté (`RelatedEntities`). S'ils sont identiques → **erreur**.

## 4. Règles métier : Account Plan

### 4.1 Create · PreValidation : anti-doublon
`BusinessRuleCreateAccountPlan.ApplyBusinessRulePreventDuplicateOnCreate`

Recherche un Account Plan existant avec le même **compte** (`isi_account`), la même **année** (`isi_annee`), le même **propriétaire** et le même **statut**. S'il en existe un → **erreur** : *An Account Plan copy already exists for the same target year.*

### 4.2 Update · PreOperation : traçabilité Révision / Complétion
`BusinessRuleUpdateAccountPlan.ApplyBusinessRuleUpdateRevisionCompletion`

| Champ modifié | Effet si coché | Effet si décoché |
|---|---|---|
| `isi_revise` | `isi_revisele` = maintenant (UTC), `isi_revisepar` = utilisateur initiateur | les deux champs sont vidés |
| `isi_complete` | `isi_completele` = maintenant (UTC), `isi_completepar` = utilisateur initiateur | les deux champs sont vidés |

Les valeurs sont écrites dans *Target* en PreOperation. Elles sont donc enregistrées dans la même transaction, sans second Update.

### 4.3 Prévu : copie d'un Account Plan
`HandlerAccountPlanUpdatePostOperationSynchronous` et `HandlerAccountPlanUpdatePreValidationSynchronous` sont réservés à la copie d'un plan vers l'année suivante et au blocage d'une copie existante. Ils ne sont **pas encore implémentés**.

## 5. Gestion des erreurs

| Type | Traitement |
|---|---|
| Règle métier violée | `InvalidPluginExecutionException` avec un message lisible : Dataverse l'affiche à l'utilisateur et annule la transaction. |
| `FaultException<OrganizationServiceFault>` | Encapsulée dans `InvalidPluginExecutionException("An error occurred in the … PLUGIN plug-in.")`. |
| Autre exception | Tracée (`tracingService.Trace`) puis relancée. |
| Aucun handler pour l'étape | Tracé, puis sortie silencieuse : le plugin ne fait pas échouer l'opération. |
