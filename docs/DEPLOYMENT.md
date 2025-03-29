# Déploiement des plugins dans Power Platform

Ce guide va de la compilation de l'assembly jusqu'à sa mise en production dans un environnement Dataverse, via une solution.

## 0. Prérequis

| Outil | Usage |
|---|---|
| Visual Studio 2022 (charge « Développement .NET Desktop ») ou MSBuild + .NET Framework 4.6.2 Developer Pack | Compilation |
| [Power Platform CLI](https://learn.microsoft.com/power-platform/developer/cli/introduction) (`pac`) | Authentification, Plugin Registration Tool, solutions |
| Rôle **System Customizer** ou **System Administrator** sur l'environnement cible | Enregistrement des plugins |
| Une **solution non gérée** dans l'environnement de développement, avec l'éditeur du préfixe `isi_` | Transport vers les autres environnements |

Les tables `isi_callreport`, `isi_accountplan` et `isi_callreport_systemuser` ainsi que leurs relations doivent déjà exister dans l'environnement.

## 1. Signer et compiler

Dataverse n'accepte que des assemblies **signées par nom fort**. La clé n'est pas versionnée (`*.snk` est dans `.gitignore`) : générez la vôtre une seule fois.

```powershell
# Invite de commandes développeur Visual Studio
sn -k PowerPlatformCRMPlugins\PowerPlatformCRMPlugins.snk
```

> Gardez cette clé en lieu sûr et réutilisez-la. Si elle change, l'identité de l'assembly change aussi, et Dataverse la traite comme une **nouvelle** assembly : les étapes enregistrées ne sont pas reprises.

```powershell
msbuild PowerPlatformCRMPlugins.sln -t:restore -p:RestorePackagesConfig=true
msbuild PowerPlatformCRMPlugins.sln -p:Configuration=Release
```

Résultat : `PowerPlatformCRMPlugins\bin\Release\PowerPlatformCRMPlugins.dll`.

Points de vigilance :
- Cible **.NET Framework 4.6.2** : ne pas la changer, c'est celle du sandbox Dataverse.
- Une assembly de plugin ne peut pas embarquer d'autres DLL. `Microsoft.Xrm.Sdk` et `Microsoft.Crm.Sdk.Proxy` sont fournies par la plateforme. Pour une vraie dépendance tierce, passez par un **package de plugin** (`pac plugin init` / NuGet) au lieu d'une assembly simple.
- Taille maximale de l'assembly : 16 Mo.

## 2. Se connecter à l'environnement

```powershell
pac auth create --name dev --environment https://<org-dev>.crm.dynamics.com
pac auth select --name dev
```

## 3. Enregistrer l'assembly (Plugin Registration Tool)

```powershell
pac tool prt
```

1. **Create New Connection** → Office 365 → choisir l'environnement de développement.
2. **Register → Register New Assembly**.
3. Étape 1 : sélectionner `PowerPlatformCRMPlugins.dll`.
4. Étape 2 : cocher `AccountPlanPlugin` et `CallReportPlugin`.
5. Étape 3 : Isolation Mode **Sandbox**. Étape 4 : Location **Database**.
6. **Register Selected Plugins**.

## 4. Enregistrer les étapes (steps)

Pour chaque ligne : clic droit sur la classe → **Register New Step**. Toutes les étapes sont **synchrones** et exécutées dans le contexte de l'**utilisateur appelant** (*Calling User*).

### CallReportPlugin

| # | Message | Primary Entity | Stage | Filtering Attributes | Image |
|---|---|---|---|---|---|
| 1 | `Create` | `isi_callreport` | PreValidation | — | — |
| 2 | `Create` | `isi_callreport` | PostOperation | — | **Post Image** `PostImage` (au minimum `isi_callreportid`, `isi_account`) |
| 3 | `Update` | `isi_callreport` | PreOperation | `isi_attended`, `isi_numberofattendees`, `ownerid` | **Pre Image** `PreImage` (`isi_attended`, `isi_numberofattendees`, `ownerid`) |
| 4 | `Assign` | `isi_callreport` | PreValidation | — | **Pre Image** `PreImage` (`ownerid`) |
| 5 | `Associate` | *(aucune, le message n'est pas filtrable)* | PreValidation | — | — |

### AccountPlanPlugin

| # | Message | Primary Entity | Stage | Filtering Attributes | Image |
|---|---|---|---|---|---|
| 6 | `Create` | `isi_accountplan` | PreValidation | — | — |
| 7 | `Update` | `isi_accountplan` | PreOperation | `isi_revise`, `isi_complete` | — |

> **Noms des images** : le code lit les images sous les noms exacts `PreImage` et `PostImage` (champ *Entity Alias*). Avec un autre nom, `EntityPrevious` ou `EntityNext` vaut `null`.
>
> **Ne pas enregistrer** `AccountPlan · Update · PostOperation` (lève `NotImplementedException`), ni `AccountPlan · Update · PreValidation` ou `CallReport · Update · PostOperation` (aucune logique pour l'instant).
>
> **Filtering Attributes** : sans filtre, l'étape Update s'exécute à chaque modification, quelle que soit la colonne. Le filtre évite des appels et des requêtes inutiles.
>
> **Associate** s'exécute pour *toutes* les associations N:N de l'organisation. Le code en sort aussitôt quand la cible n'est pas un Call Report, mais gardez cette étape légère.

### Vérification des images
Si une règle se comporte comme si une valeur existante était vide, contrôlez d'abord que l'image est bien enregistrée, sous le bon nom, avec les colonnes nécessaires. Voir [WORKFLOW.md §2](WORKFLOW.md#2-comment-le-contexte-est-lu).

## 5. Ajouter les composants à la solution

Dans [make.powerapps.com](https://make.powerapps.com) → **Solutions** → votre solution non gérée :

1. **Add existing → More → Developer → Plug-in assembly** → `PowerPlatformCRMPlugins`.
2. **Add existing → More → Developer → Plug-in step** → sélectionner les 7 étapes ci-dessus. Les images suivent leurs étapes.

Ou bien, depuis le PRT, choisir la solution directement lors de l'enregistrement de chaque étape (champ *Solution*).

## 6. Tester dans l'environnement de développement

1. Activer les traces : **Paramètres avancés → Administration → Paramètres système → Personnalisation → Activer la journalisation dans le journal de suivi des plug-ins = Tout**.
2. Dérouler les scénarios de test :

| Scénario | Résultat attendu |
|---|---|
| Créer un CR avec *Attended = Oui* et *Number of Attendees* vide | Erreur bloquante |
| Créer un CR lié à un compte qui a un Account Plan actif de l'année | Le CR apparaît dans la sous-grille de l'Account Plan |
| CR *Attended = Oui*, grille AMPLC vide, enregistrer | *The AMPLC Grid is empty* |
| Ajouter le propriétaire du CR dans la grille AMPLC | *The manager of the CR cannot be added…* |
| *Number of Attendees = Two* avec 1 ligne dans la grille | Erreur de cohérence (2 ≠ 1) |
| Passer *Attended* à Non | Grille vidée, *Number of Attendees* vidé |
| Assigner le CR à un membre de sa grille | Erreur bloquante |
| Créer un second Account Plan (même compte, année, propriétaire, statut) | Erreur anti-doublon |
| Cocher *Révisé* sur un Account Plan | *Révisé le* et *Révisé par* renseignés |

3. Consulter **Journal de suivi des plug-ins** (table `plugintracelog`). Chaque exécution affiche `Entered … Execute()`, les traces horodatées `[+Nms]`, puis `Exiting …`.

## 7. Promouvoir vers Test / Production

Déploiement par solution **gérée** :

```powershell
# Exporter depuis DEV
pac solution export --name <NomSolution> --path .\out\<NomSolution>_managed.zip --managed

# Importer dans la cible
pac auth select --name test
pac solution import --path .\out\<NomSolution>_managed.zip --activate-plugins
```

Ou depuis l'interface : **Solutions → Exporter → Gérée**, puis **Importer** dans l'environnement cible.

Bonnes pratiques :
- Ne jamais enregistrer une étape directement en Test ou en Production : tout passe par la solution.
- Incrémenter `AssemblyFileVersion` (`Properties/AssemblyInfo.cs`) à chaque livraison, pour savoir quelle version est déployée.
- Ajouter si besoin la solution à un pipeline (Power Platform Pipelines, Azure DevOps ou GitHub Actions avec `microsoft/powerplatform-actions`).

## 8. Mettre à jour une version

1. Recompiler avec **la même clé `.snk`**.
2. PRT : sélectionner l'assembly → **Update** → choisir la nouvelle DLL → **Update Selected Plugins**. Les étapes existantes sont conservées.
3. Si une règle nécessite une nouvelle étape ou une nouvelle colonne d'image, l'ajouter puis l'inclure dans la solution.
4. Exporter et importer la solution comme au §7.

Seules les versions *Major.Minor* comptent pour l'identité. Changer `AssemblyVersion` 1.0 → 2.0 crée une nouvelle assembly. Modifier uniquement Build/Revision met à jour l'existante.

## 9. Retour arrière

- **Dev** : PRT → Update avec la DLL précédente, ou désactiver l'étape fautive (clic droit → **Disable**).
- **Test/Prod** : réimporter la version précédente de la solution gérée. En urgence, désactiver l'étape via **Solutions → Étapes de traitement des messages SDK**.
