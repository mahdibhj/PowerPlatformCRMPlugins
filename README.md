# Power Platform CRM Plugins

Plugins C# pour **Microsoft Dataverse / Dynamics 365** : ils appliquent côté serveur les règles métier de deux tables personnalisées d'un CRM commercial, le **Call Report** (compte rendu de visite client) et l'**Account Plan** (plan de compte annuel).

L'architecture est en couches. Un point d'entrée unique par table détecte le contexte d'exécution (message, étape, mode). Une fabrique choisit ensuite le handler concerné, et ce handler délègue aux règles métier. Ajouter une règle ne touche donc pas au point d'entrée.

> Projet réalisé en mars 2025.

---

## Fonctionnalités

### Call Report (`isi_callreport`)

| Événement | Règle |
|---|---|
| Create · PreValidation | Si *Attended = Oui*, le *Number of Attendees* est obligatoire et ne peut pas valoir « To Define ». |
| Create · PostOperation | Le Call Report est associé automatiquement à l'Account Plan actif de l'année en cours du même compte. |
| Update · PreOperation | Si *Attended = Oui* : la grille AMPLC (participants) ne peut pas être vide, le propriétaire du CR ne peut pas y figurer, et le nombre de lignes doit égaler le *Number of Attendees*. |
| Update · PreOperation | Si *Attended = Non* : la grille AMPLC est vidée (désassociation) et le *Number of Attendees* est remis à vide. |
| Assign · PreValidation | Un CR ne peut pas être assigné à un utilisateur déjà présent dans sa grille AMPLC. |
| Associate · PreValidation | Le propriétaire du CR ne peut pas être ajouté à sa grille AMPLC. |

### Account Plan (`isi_accountplan`)

| Événement | Règle |
|---|---|
| Create · PreValidation | Création bloquée si un Account Plan existe déjà pour le même compte, la même année, le même propriétaire et le même statut. |
| Update · PreOperation | Cocher *Révisé* ou *Complété* renseigne la date et l'utilisateur ; décocher les vide. |

## Stack technique

- C# / .NET Framework **4.6.2** (exigence du sandbox Dataverse)
- `Microsoft.CrmSdk.CoreAssemblies` 9.0.2.59 (`Microsoft.Xrm.Sdk`)
- `Microsoft.CrmSdk.CoreTools` 9.1.0.179 (CrmSvcUtil, pour générer les classes early-bound)
- Modèle early-bound généré dans le namespace `DataverseModel` (`Entities/`, `OptionSets/`)
- Assembly signée par nom fort (obligatoire pour l'enregistrement d'un plugin)

## Structure du dépôt

```
PowerPlatformCRMPlugins.sln
PowerPlatformCRMPlugins/
├── Plugins/          Points d'entrée IPlugin (AccountPlanPlugin, CallReportPlugin)
├── Shared/           PluginBase, constantes, enums, contexte early-bound généré
├── Infrastructure/   Contexte d'exécution (Context<T>, DataverseContext<T>, ContextService)
├── Manager/          Agrégateurs qui évaluent les règles de déclenchement
├── Rule/             Une règle de déclenchement par (message, étape, mode)
├── Factory/          Fabrique : règle détectée → handler
├── HandlerPlugin/    Un handler par cas d'usage, qui appelle les règles métier
├── BusinessRules/    Logique métier (validation, calculs, associations)
├── Repository/       Accès aux données (patron Repository générique)
├── Utils/            Requêtes QueryExpression
├── Entities/         Classes early-bound générées (tables)
└── OptionSets/       Enums early-bound générés (choix)
docs/
├── ARCHITECTURE.md   Couches, patrons de conception, ajout d'une règle
├── WORKFLOW.md       Logique de travail : pipeline et règles en détail
└── DEPLOYMENT.md     Build, signature et déploiement dans Power Platform
```

## Démarrage rapide

```powershell
# 1. Générer une clé de nom fort (non versionnée)
sn -k PowerPlatformCRMPlugins\PowerPlatformCRMPlugins.snk

# 2. Restaurer les paquets NuGet puis compiler en Release
msbuild PowerPlatformCRMPlugins.sln -t:restore -p:RestorePackagesConfig=true
msbuild PowerPlatformCRMPlugins.sln -p:Configuration=Release
```

L'assembly produite, `PowerPlatformCRMPlugins\bin\Release\PowerPlatformCRMPlugins.dll`, s'enregistre dans Dataverse comme décrit dans [docs/DEPLOYMENT.md](docs/DEPLOYMENT.md).

## Documentation

- [Architecture](docs/ARCHITECTURE.md)
- [Logique de travail](docs/WORKFLOW.md)
- [Déploiement dans Power Platform](docs/DEPLOYMENT.md)

## Limites connues

- **Account Plan · Update PostOperation** (copie d'un plan) et **Update PreValidation** ne sont pas encore implémentés : n'enregistrez pas ces étapes.
- La plupart des méthodes de `DataverseRepository<T>` sont des points d'extension (`NotImplementedException`). Les règles métier passent pour l'instant directement par `IOrganizationService`.
- Pas encore de tests unitaires. FakeXrmEasy conviendrait pour simuler le contexte Dataverse.
