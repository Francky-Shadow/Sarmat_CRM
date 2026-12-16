# Sarmat CRM Intelligence — Revue technique initiale

## 1. Executive Summary

**REMEDIATION_REQUIRED — Suspendre le passage en phase 2.** Le socle ABP compile et 9 tests passent. Un seul des cinq critères de plateforme est démontré. Le migrateur peut créer des comptes prévisibles, les diagnostics IdentityModel sont permissifs et les tests ne valident pas les refus HTTP. Continuer les corrections et les essais isolés. Aucune ouverture à des clients réels.

## 2. Review Scope

16 décembre 2026 • D:\Projects\Mine\Sarmat CRM\Sarmat.Crm. Copie locale sans métadonnées Git accessibles. Branche, commit, diff et travail concurrent inconnus. SHA-256 du seul manifeste Sarmat.Crm.slnx — 5281957A243E787A0A55DDC12184D701F6C4138E2FF606FE3F7B284684FB00DA.

Inspection ciblée des deux README, AGENTS, règles projet Cursor, livraison, état et prochaines étapes, vision, BRS, DSF, DST, décisions ADR-001 à 015, critères, modèle STRIDE, catalogue, références des projets, modules ABP, seed, configuration, migration, tests, Compose et GitLab. Aucun handoff antérieur dédié trouvé. Les annexes précisent les fichiers et limites. Aucune vérification d’un déploiement, d’un historique distant ou d’une conformité légale.

## 3. Environment

Windows, SDK sélectionné 11.0.101, cible net10.0, CI SDK 10. Résolution locale Volo.Abp.Core 10.4.1, EF Core 10.0.7, Npgsql.EntityFrameworkCore.PostgreSQL 10.0.0, OpenIddict.Core 7.5.0. Compilation compatible dans cet environnement. ADR-002 retient ABP OSS. Aucun droit commercial présumé. Inventaire des licences transitives, obsolescence et avis de sécurité à compléter avant diffusion. Docker CLI disponible sans moteur joignable.

## 4. Architecture Review

Références directes des neuf projets src, avec préfixe Sarmat.Crm omis. Les flèches pointent vers le projet consommé.

```mermaid
graph TD
 Host[HttpApi.Host] --> Application
 Host --> HttpApi
 Host --> EF[EntityFrameworkCore]
 HttpApi --> Contracts[Application.Contracts]
 Client[HttpApi.Client] --> Contracts
 Application --> Contracts
 Application --> Domain
 EF --> Domain
 Domain --> Shared[Domain.Shared]
 Contracts --> Shared
 DbMigrator --> EF
 DbMigrator --> Contracts
```

Graphe sans cycle applicatif visible. Le domaine ne référence pas le projet EF. Le monolithe convient au lancement sur VPS et à un coût initial modéré (ADR-001/013). Les frontières métier restent à éprouver avec Crm.Core (ADR-012). Aucun besoin actuel de séparer les services. ADR-006 privilégie les événements locaux. Exiger outbox transactionnelle, consommateurs idempotents et contexte tenant avant toute publication distribuée critique. Aucun worker métier observé.

## 5. Domain Review

Le code spécifique porte sur le provisionnement, les permissions, les fonctionnalités et la portée. TenantLifecycleStatus et SubscriptionPlanNames décrivent un vocabulaire. Ils ne démontrent ni transition de suspension ni facturation. Aucun agrégat Account, Lead ou Opportunity. Les invariants de création, d’archivage et de conversion appartiennent aux futures phases. Le premier risque actuel est l’accès accordé par défaut par NullDataScopeEvaluator.

## 6. Multi-tenancy Review

Le filtre est activé dans CrmDomainModule.cs ligne 45. Le test Identity A/B établit une isolation de lecture SQLite. L’autorisation par rôle, la résolution HTTP contradictoire, la séparation des écritures et les accès host restent à démontrer. Les ressources Redis, fichiers, messages et IA n’ont pas de parcours métier à qualifier. Voir [frontières de confiance](CODEX_SECURITY_REVIEW.md).

## 7. Security Review

OpenIddict et ABP Identity sont intégrés. Les défauts de provisionnement et de journalisation rendent une configuration standard impropre à un pilote. Aucun secret de production identifié comme tel et aucune compromission établie. Les flux du client public et la protection des diagnostics nécessitent une revue avant exposition. Voir [sécurité](CODEX_SECURITY_REVIEW.md).

## 8. Database Review

Migration Initial présente, 40 créations de tables dans le script C#. Npgsql en application, SQLite en test. Aucun résultat de migration PostgreSQL ou de restauration. Voir [schéma et protocole](CODEX_DATABASE_REVIEW.md).

## 9. API Review

Modules HTTP ABP présents. Swagger v1 enregistré sans garde d’environnement. Les contrats CRM sont prévisionnels. Les noms des permissions et la distinction entre archivage et suppression doivent être arbitrés. Voir [catalogue vérifié statiquement](CODEX_API_REVIEW.md).

## 10. AI Architecture Review

ADR-007/008/009 prévoient fournisseurs interchangeables, pgvector et quotas. CrmFeatureDefinitionProvider.cs lignes 14–15 et 28–29 désactive les deux fonctions IA et définit des plafonds. Aucun débit réel, appel ou coût mesuré. Avant le premier appel, réserver atomiquement le budget par tenant, rapprocher consommation et coût réel, plafonner les reprises et conserver l’identifiant de requête. Filtrer les sources par tenant et droits avant recherche, minimiser les données, versionner les prompts et valider les sorties structurées. Tester avec fournisseur simulé, dépassement concurrent, délai, injection et fuite croisée. Exiger validation humaine avant écriture ou communication. Ces contrôles futurs ne diminuent pas le score du socle.

## 11. DevSecOps Review

Compose valide décrit PostgreSQL avec pgvector, Redis, RabbitMQ et services optionnels. Aucune preuve de fonctionnement. GitLab sépare restauration, build et tests. Cache, rapports et exécution à froid à vérifier. Serilog et sonde présents. Avant pilote, démontrer alertes, sauvegarde restaurée, rotation, contrôles de dépendances, secrets, SBOM et retour arrière. Aucun déploiement effectué.

## 12. Test Review

9/9 réussis, zéro ignoré. AC-PLAT-005 confirmé, 001 à 004 non exécutés. La vérification du filtre ne couvre pas le contrôle d’accès. Voir [commandes, durées et limites](CODEX_TEST_REVIEW.md).

## 13. Documentation Review

La documentation couvre les 15 ADR et les exigences identifiées. La livraison présente le socle comme livré alors que les parcours PostgreSQL et HTTP restent à faire. ADR-014 prévoit PostgreSQL et WebApplicationFactory. Le README associe Swagger au développement et security.mdc exige une politique explicite en production. Le middleware est inconditionnel. Le mandat situe ventes et activités en phase 2 et IA en 4. La roadmap les place en 3, 4 et 5 et ai-governance.mdc indique 5+. Maintenir la phase 1 en correction et soumettre les phases suivantes au responsable produit. Aucune réécriture silencieuse de la feuille de route.

## 14. Findings

P0 — 0 établi. P1 — 5. P2 — 3. P3 — 1. P4 — 1. Tous ouverts sur la copie locale sans commit accessible. Les P1 décrivent des contrôles insuffisants ou des preuves critiques manquantes. Ils ne constituent pas des incidents observés. Les chemins abrégés reprennent le répertoire du projet cité.

### CRM-REV-001 — P1 — Administrateurs prévisibles et démos actives

- Statut Open · Identity · CRM-SEC-001 · responsable Cursor · commit indisponible.
- Fichier et lignes — src/Sarmat.Crm.DbMigrator/appsettings.json:6, src/Sarmat.Crm.Domain/Data/DemoTenantDataSeedContributor.cs:77–80,116–117, src/Sarmat.Crm.Domain/Data/CrmDbMigrationService.cs:54,82,111–112, src/Sarmat.Crm.Domain/CrmConsts.cs:10
- Preuve et impact — Le migrateur active les démos sur simple booléen et transmet une constante à Identity pour le host et les tenants. Une installation neuve pourrait donner des droits administratifs avec un secret connu.
- Reproduction — Suivre SeedDataAsync et ShouldSeedDemoData avec la configuration de base.
- Correction — Exiger Development et activation explicite pour les démos. Prévoir une invitation à usage unique ou un secret injecté distinct par administrateur à créer. Refuser les valeurs du gabarit avant écriture.
- Acceptation — Aucune démo hors développement même avec le drapeau actif. Aucun compte à secret prédéfini. Préserver les comptes existants et inventorier ceux à renouveler.
- Régression — Base vide, seconde exécution, configuration absente et trois environnements.

### CRM-REV-002 — P1 — Diagnostics IdentityModel trop détaillés

- Statut Open · Confidentialité · CRM-SEC-004 · responsable Cursor · commit indisponible.
- Fichier et lignes — src/Sarmat.Crm.HttpApi.Host/appsettings.json:4, CrmHttpApiHostModule.cs:94–98
- Preuve et impact — Les deux options ShowPII et LogCompleteSecurityArtifact sont activées par défaut. Une erreur peut exposer des données ou un jeton dans les journaux.
- Reproduction — Évaluer la condition avec la valeur fournie puis avec la clé absente.
- Correction — Désactiver les deux options par défaut, interdire les artefacts complets et filtrer les sorties Serilog.
- Acceptation — Aucune donnée témoin dans les sorties fichier et console, identifiant de corrélation conservé.
- Régression — Erreur OIDC synthétique en production simulée avec configuration absente puis permissive.

### CRM-REV-003 — P1 — Portée métier permissive

- Statut Open · Autorisation · CRM-SEC-002 · responsable Cursor · commit indisponible.
- Fichier et lignes — src/Sarmat.Crm.Domain/Authorization/NullDataScopeEvaluator.cs:11–20
- Preuve et impact — Le service injectable renvoie toute la société et accepte chaque accès. Aucun appel métier identifié. Sa première utilisation élargirait les droits dans un tenant.
- Reproduction — Lire les deux retours pour un utilisateur sans affectation.
- Correction — Refuser par défaut ou rendre le service explicitement indisponible tant que les politiques ne sont pas définies. Séparer permission, tenant et portée.
- Acceptation — Une portée absente ne donne jamais accès, même pour une liste ou un export.
- Régression — Résolution DI, utilisateur anonyme, propriétaire inconnu, autre équipe et contexte host.

### CRM-REV-004 — P1 — Refus HTTP et isolation PostgreSQL non démontrés

- Statut Open · Tests · CRM-SAA-001/002 · responsable Cursor · commit indisponible.
- Fichier et lignes — test/Sarmat.Crm.TestBase/CrmTestBaseModule.cs:27, test/Sarmat.Crm.EntityFrameworkCore.Tests/EntityFrameworkCore/CrmEntityFrameworkCoreTestModule.cs:56,72
- Preuve et impact — AddAlwaysAllowAuthorization et SQLite limitent les preuves. Une régression de permission peut laisser la suite verte.
- Reproduction — Comparer la fixture à ADR-014 et aux deux scénarios MultiTenancyIsolationTests.
- Correction — Créer une suite séparée avec WebApplicationFactory, authentification et politiques réelles, PostgreSQL éphémère et migrateur.
- Acceptation — Migration rejouable, accès légitime réussi, refus sans droit et aucune lecture ou écriture croisée, résultats CI disponibles.
- Régression — A/B/host, jeton A et en-tête B, liste et détail Identity, mutation refusée avec relecture en B.

### CRM-REV-005 — P1 — Révocation du jeton historique non attestée

- Statut Open · Secrets · CRM-SEC-004 · responsable titulaire du jeton avec suivi Cursor · commit indisponible.
- Fichier et lignes — docs/delivery/PHASE_0_1_DELIVERY_REPORT.md:57,90
- Preuve et impact — La livraison relate un jeton retiré et laisse sa révocation en suspens. Sa validité et ses privilèges restent inconnus.
- Reproduction — Comparer les deux mentions et rechercher une attestation expurgée.
- Correction — Faire vérifier la révocation ou expiration par le titulaire, examiner les usages et analyser l’historique autorisé quand disponible.
- Acceptation — Décision du titulaire datée, périmètre et résultat consignés sans valeur sensible.
- Régression — Contrôle administratif et scan expurgé, sans utiliser le jeton.

### CRM-REV-006 — P2 — Configuration incomplète du client public

- Statut Open · OpenIddict · CRM-SEC-001 · responsable Cursor · commit indisponible.
- Fichier et lignes — src/Sarmat.Crm.DbMigrator/appsettings.json:12–16, src/Sarmat.Crm.Domain/OpenIddict/OpenIddictDataSeedContributor.cs:63–84,112
- Preuve et impact — Crm_App est déclaré sans RootUrl. La liste reçoit une valeur potentiellement nulle. Le client public demande aussi Password et ClientCredentials. Échec de seed possible, non observé.
- Reproduction — Comparer les clés aux deux CS8604 et aux grants déclarés.
- Correction — Omettre le client inutilisé, valider les URI des clients actifs avant seed et limiter les flux au besoin approuvé.
- Acceptation — Aucun CS8604, redirections valides, aucun grant machine sur client public.
- Régression — Client absent, URI invalide, code avec PKCE et seconde migration.

### CRM-REV-007 — P2 — Surface de diagnostic et ports locaux

- Statut Open · Exploitation · CRM-SEC-004 · responsable Cursor · commit indisponible.
- Fichier et lignes — src/Sarmat.Crm.HttpApi.Host/CrmHttpApiHostModule.cs:291–298, HealthChecks/HealthChecksBuilderExtensions.cs:50–55, deploy/docker/docker-compose.yml:17,33,52–53,69–70,83–84
- Preuve et impact — Swagger sans condition, sonde détaillée et ports sans adresse locale explicite. Exposition réseau effective inconnue.
- Reproduction — Comparer pipeline hors Development et déclarations ports au règlement Cursor.
- Correction — Limiter Swagger au développement par défaut, publier une sonde minimale, réserver les détails aux opérateurs et lier les ports locaux à la boucle locale.
- Acceptation — Documentation indisponible publiquement hors développement, sonde sans exception, outils locaux accessibles.
- Régression — Tests HTTP par environnement et validation Compose de tous les profils.

### CRM-REV-008 — P2 — Reproductibilité et rapports GitLab

- Statut Open · CI · ADR-014 · responsable Cursor · commit indisponible.
- Fichier et lignes — .gitlab-ci.yml:27,35,52,65
- Preuve et impact — Seul obj est transmis au build sans restore. Cache NuGet non garanti sur runner vierge. Les fichiers TRX sont déclarés JUnit.
- Reproduction — Comparer les artefacts reçus aux besoins du build et lire le format des rapports.
- Correction — Restaurer dans le job de compilation, produire du JUnit réel et conserver les TRX bruts comme artefacts.
- Acceptation — Runner sans cache opérationnel, compteur GitLab identique au résultat CLI.
- Régression — Pipeline à froid puis à chaud, contrôle de remontée d’un échec sur fixture isolée.

### CRM-REV-009 — P3 — Catalogue et calendrier divergents

- Statut Open · Contrats · CRM-CUS-001 · responsable Cursor · commit indisponible.
- Fichier et lignes — docs/api/api-catalog.md:15,29–31, src/Sarmat.Crm.Application.Contracts/Permissions/CrmPermissions.cs:10–12, docs/business/product-roadmap.md:9–14
- Preuve et impact — Accounts et Archive annoncés divergent de Customers et Delete. Les phases IA et ventes varient entre sources. Risque de contrats incompatibles.
- Reproduction — Comparer catalogue, permissions, roadmap et mandat.
- Correction — Faire arbitrer le vocabulaire et les phases, aligner catalogue, matrice et règles Cursor. Distinguer archivage et suppression.
- Acceptation — Chaque opération prévue a une permission identifiée et une phase unique.
- Régression — Comparer les permissions aux constantes et les routes livrées à OpenAPI.

### CRM-REV-010 — P4 — SDK local différent de la CI

- Statut Open · Outillage · ADR-002 · responsable Cursor · commit indisponible.
- Fichier et lignes — .gitlab-ci.yml:15
- Preuve et impact — La CI cible le SDK 10 et le poste sélectionne 11.0.101. Écart potentiel de diagnostics.
- Reproduction — Comparer dotnet --version et image CI.
- Correction — Choisir une politique de sélection du SDK 10 compatible avec les correctifs disponibles.
- Acceptation — Version retenue documentée et reproductible.
- Régression — Build et tests sur poste et runner propre.

## 15. Quality Scorecard

Appréciation technique de la phase 0–1, sans pénalité pour l’absence de features futures. Les points mesurent les preuves disponibles et la robustesse des choix actuels.

| Domaine | Points | Preuve, risque et action | Confiance |
|---|---:|---|---|
| Sécurité | 8/20 | Identity et audit présents. Secrets de bootstrap et diagnostics à corriger, T01–02, T05. | Haute sur le code |
| Multi-tenancy | 8/15 | Lecture A/B vérifiée. Refus HTTP et écritures à établir, T03–04. | Moyenne |
| Architecture | 13/15 | Graphe cohérent et tests de couches. Étendre les contrôles aux futurs modules. | Haute |
| Domaine | 7/10 | Définitions séparées, portée permissive. Définir le refus avant usage, T03. | Moyenne |
| Base | 6/10 | Migration et mapping présents. Rejeu et sauvegarde non prouvés, T04. | Moyenne |
| API | 4/8 | Modules et Swagger intégrés. Parcours OIDC et catalogue à confirmer, T06–07, T09. | Moyenne |
| Tests | 5/10 | 9 succès, autorisations simulées. Ajouter les contrôles réels T04. | Haute |
| IA | 5/5 | Périmètre de conception uniquement. ADR, règles, plafonds et désactivation cohérents. Valider les coûts avant activation. | Moyenne |
| DevSecOps | 2/5 | Compose valide, CI non démontrée. T07–08, puis reprise des scans. | Moyenne |
| Documentation | 1/2 | BRS et ADR structurés, calendrier et contrats divergents, T09. | Haute |
| **Total** | **59/100** | **Qualité insuffisante pour valider la phase.** | **Moyenne** |

Préparation commerciale démontrée — **0/100** sur cinq conditions binaires de 20 points proposées pour un pilote. Aucune n’est intégralement attestée (provisionnement sûr, isolation HTTP PostgreSQL, parcours CRM utilisable, restauration éprouvée, exploitation avec supervision et support validés). Ce résultat mesure la disponibilité pour un pilote, indépendamment de la qualité de conception.

## 16. Functional Maturity Matrix

| Module | Architecture | Implémentation | Tests | Sécurité | Documentation | Statut |
|---|---|---|---|---|---|---|
| SaaS | ABP partagé | Seed et filtres | SQLite | T01, T04 | ADR-003 | Partial |
| Identity | OpenIddict | Modules ABP | Lecture A/B | T01–02, T06 | ADR-005 | Partial |
| Organizations | Portées | Évaluateur provisoire | Aucun métier | T03 | DSF | Scaffolded |
| Customers | Crm.Core prévu | Permissions | Nommage seulement | Non exercée | BRS | Designed |
| Contacts | Crm.Core prévu | Permissions | Aucun métier | Non exercée | BRS | Designed |
| Leads | Conversion prévue | Aucun agrégat | Aucun métier | Non exercée | BRS | Designed |
| Sales | Pipeline prévu | Aucun agrégat | Aucun métier | Non exercée | DSF | Designed |
| Activities | Roadmap | Aucun parcours | Aucun métier | Non exercée | Roadmap | NotStarted |
| Catalog et Quotations | Cible | Aucun parcours | Aucun métier | Non exercée | Mandat | NotStarted |
| AI | ADR-007/008 | Options seules | Aucun fournisseur | Désactivée par défaut | Gouvernance | Designed |
| Billing | ADR-009 | Constantes | Aucun paiement | Non exercée | BRS | Designed |
| Communications et Automation | Cible | Aucun workflow | Aucun métier | Non exercée | Roadmap | NotStarted |
| Support, Analytics et Integrations | Cible | Aucun parcours CRM | Aucun métier | Non exercée | Mandat | NotStarted |

Progression fonctionnelle observée — socle partiel, aucun parcours commercial de bout en bout démontré. Aucun pourcentage de développement extrapolé.

## 17. Technical Debt

Dette active — provisionnement, portée, seed OIDC, preuves d’isolation, CI et divergence documentaire. Dette reportable — centralisation des versions, worker, bus, stockage objet et télémétrie distribuée selon les besoins. Ne pas engager de montée majeure ABP pour résoudre les défauts observés.

## 18. Remediation Plan

| Ordre | Effort estimé | Impact et précautions |
|---|---|---|
| T05 immédiatement, T01–02 en premier lot | Moyen | Opérations sensibles. Inventorier les comptes et consommateurs, préserver l’accès légitime, ne jamais restaurer de secrets connus. |
| T03 puis T04 avec T06 | Élevé | Portées, clients OAuth et provisioning. Tester les refus et conserver les URI déjà autorisées nécessaires. |
| T07–08 | Moyen | Préserver la supervision et les rapports CI. Revenir à une configuration privée validée si nécessaire. |
| T09–10 | Faible | Aligner les futurs consommateurs et la sélection du SDK avant nouveaux contrats. |

Aucune migration métier ou modification d’événement existant nécessaire à ce stade. Préparer un plan séparé si une reprise de données est requise. Voir le [backlog détaillé](../handoff/REMEDIATION_BACKLOG.md).

## 19. Decisions Required

Le responsable produit tranche l’ordre des phases et le vocabulaire Account/Customer. Le responsable sécurité choisit le bootstrap, statue sur le jeton historique et valide les diagnostics autorisés. L’exploitation désigne le dépôt de référence, le runner et le flux NuGet approuvé. Toute intervention sur données ou secrets réels nécessite une autorisation explicite.

## 20. Next Steps

Suivre le [handoff Cursor](../handoff/CODEX_TO_CURSOR.md). Retour attendu avec commit, tests négatifs, parcours AC-PLAT et preuves expurgées. Codex contre-vérifie avant arbitrage du responsable produit.

## 21. Final Verdict

**REMEDIATION_REQUIRED**. La compilation, les tests SQLite et le graphe de couches justifient de conserver le socle. Les cinq P1 ouverts et quatre parcours critiques non exercés empêchent de valider la phase 1. Reprendre la décision après traitement ou acceptation formelle des P1 et réussite des contrôles critiques.
