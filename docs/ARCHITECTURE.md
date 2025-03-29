# Architecture

## Vue d'ensemble

Chaque table a **un seul point d'entrée `IPlugin`**, enregistré sur plusieurs étapes. Le cas d'usage n'est pas tranché par un `if/else` dans le plugin. Une chaîne de règles de déclenchement identifie le contexte (message, étape, mode), puis une fabrique choisit le handler qui exécute les règles métier.

```mermaid
flowchart TD
    D[Dataverse<br/>pipeline d'événements] -->|IServiceProvider| P[PluginBase.Execute]
    P --> E[AccountPlanPlugin / CallReportPlugin<br/>ExecuteDataversePlugin]
    E --> C[Construction du contexte<br/>ContextService + DataverseContext&lt;T&gt; → Context&lt;T&gt;]
    C --> M[Manager*Aggregator<br/>parcourt les RuleTrigger*]
    M -->|ContextValidationPlugin<br/>FoundContextPlugin = true| F[FactoryPluginObject*<br/>switch sur NamespaceClassEnum]
    F --> H[Handler*<br/>un par message / étape]
    H --> B[BusinessRule* façade<br/>→ BusinessRuleCreate/Update/Assign/Associate]
    B --> Q[Utils/QueryUtils<br/>QueryExpression]
    B --> R[Repository / IOrganizationService]
    Q --> R
    R --> D
```

## Les couches

| Couche | Dossier | Rôle |
|---|---|---|
| Point d'entrée | `Plugins/` | Classes `IPlugin` enregistrées dans Dataverse. Elles construisent le contexte, appellent le manager et la fabrique, et convertissent les exceptions en `InvalidPluginExecutionException`. |
| Base | `Shared/PluginBase.cs` | Patron *Template Method* : `Execute()` crée un `LocalPluginContext` (services, tracing horodaté), trace l'entrée et la sortie, puis délègue à `ExecuteDataversePlugin()`. |
| Contexte | `Infrastructure/` | `DataverseContext<T>` expose le message, l'étape et le mode, ainsi que l'entité courante (*Target*), l'image précédente (`PreImage` → `EntityPrevious`) et l'image suivante (`PostImage` → `EntityNext`), en early-bound. `ContextService` porte les services d'organisation. `Context<T>` agrège le tout. |
| Détection | `Rule/`, `Manager/` | Chaque `RuleTrigger<Entité><Message><Étape><Mode>` vérifie une combinaison et renvoie un `ContextValidationPlugin`. Le `Manager*Aggregator` les évalue dans l'ordre et s'arrête au premier qui répond `FoundContextPlugin = true` (*Chain of Responsibility*). |
| Sélection | `Factory/` | `FactoryPluginObject*` traduit l'enum `NamespaceClass` détecté en instance de handler (*Factory*). Il renvoie `null` si aucun handler n'existe : le plugin trace alors l'événement et s'arrête proprement. |
| Cas d'usage | `HandlerPlugin/` | Un handler par cas d'usage. Il implémente `IAbstractFactory*` et appelle les méthodes de la façade métier. |
| Métier | `BusinessRules/` | `BusinessRuleCallReport` et `BusinessRuleAccountPlan` sont des façades (*Facade*) qui regroupent des classes spécialisées par message (`BusinessRuleCreateCR`, `BusinessRuleUpdateCR`…). Les erreurs fonctionnelles sont levées sous forme d'`InvalidPluginExecutionException` et l'utilisateur les voit dans l'interface. |
| Données | `Repository/`, `Utils/` | `DataverseRepository<T>` est un repository générique dont les méthodes sont virtuelles. Les spécialisations (`CallReportRepository`, `AccountPlanRepository`) surchargent `Save`, `Associate` et `Disassociate`. Les `QueryUtils` construisent les `QueryExpression` (jointures, filtres). |
| Modèle | `Entities/`, `OptionSets/`, `Shared/DataverseContext.cs` | Classes early-bound générées par CrmSvcUtil (namespace `DataverseModel`). L'attribut `ProxyTypesAssembly` permet à `ToEntity<T>()` de fonctionner dans le sandbox. |

## Convention de nommage

Le nom des classes de détection et de traitement suit un schéma unique :

```
RuleTrigger<Entité><Message><Étape><Mode>   →   Handler<Entité><Message><Étape><Mode>
RuleTriggerCallReportUpdatePreOperationSynchronous → HandlerCallReportUpdatePreOperationSynchronous
```

La valeur `EnumPluginContext.NamespaceClass` qui relie les deux porte le même nom que la règle de déclenchement.

## Valeurs du pipeline utilisées

| Constante | Valeur | Signification |
|---|---|---|
| `PipelineStage.PreValidation` | 10 | Avant les contrôles de sécurité, hors transaction. Sert aux validations bloquantes. |
| `PipelineStage.PreOperation` | 20 | Dans la transaction, avant l'écriture. Sert à modifier *Target*. |
| `PipelineStage.PostOperation` | 40 | Dans la transaction, après l'écriture. L'ID de l'enregistrement est disponible. |
| `Mode == 0` | — | Exécution synchrone. |

## Ajouter une règle métier (checklist)

Exemple : bloquer la suppression d'un Call Report (Delete · PreValidation).

1. **Enum** : ajouter `RuleTriggerCallReportDeletePreValidationSynchronous` dans `Shared/EnumPluginContext.cs`.
2. **Règle de déclenchement** : créer `Rule/CallReport/RuleTriggerCallReportDeletePreValidationSynchronous.cs`, qui teste `MessageName == MessageName.Delete && Stage == PipelineStage.PreValidation && Mode == 0`.
3. **Manager** : l'ajouter à la liste dans `ManagerCallReportAggregator`.
4. **Handler** : créer `HandlerPlugin/CallReport/HandlerCallReportDeletePreValidationSynchronous.cs`, qui implémente `IAbstractFactoryCallReport`.
5. **Fabrique** : ajouter le `case` correspondant dans `FactoryPluginObjectCallReport`.
6. **Métier** : écrire la règle dans `BusinessRules/CallReport/` et l'exposer dans la façade `BusinessRuleCallReport`.
7. **csproj** : ce projet est au format classique. Il faut y ajouter chaque nouveau fichier (`<Compile Include="…" />`).
8. **Enregistrement** : ajouter l'étape dans le Plugin Registration Tool (voir [DEPLOYMENT.md](DEPLOYMENT.md)).

## Régénérer le modèle early-bound

Après un changement de schéma (nouvelle colonne, nouveau choix), régénérez les classes :

```powershell
# Option moderne (Power Platform CLI)
pac auth create --environment https://<org>.crm.dynamics.com
pac modelbuilder build --outdirectory .\PowerPlatformCRMPlugins `
    --namespace DataverseModel --serviceContextName DataverseContext `
    --entitynamesfilter "isi_accountplan;isi_callreport;account;contact;systemuser" `
    --emitfieldsclasses --generateGlobalOptionSets

# Option historique : CrmSvcUtil.exe, fourni par le paquet Microsoft.CrmSdk.CoreTools
```

Ajoutez ensuite au `.csproj` les fichiers nouvellement générés.
