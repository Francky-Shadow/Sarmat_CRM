# Remédiation du socle SaaS • 16 décembre 2026

Lire les tâches dans cet ordre. T05 relève du titulaire du jeton et doit démarrer immédiatement en parallèle du traitement technique. T04 peut commencer par la fixture, puis intégrer T06 avant validation du migrateur. Les chemins abrégés sont relatifs au dernier projet cité.

## T01 — Administrateurs prévisibles et démos actives

- Task ID — T01
- Finding ID — CRM-REV-001
- Priority — P1
- Module — Identity
- Objective — Administrateurs prévisibles et démos actives
- Current Behavior — Le migrateur active les démos sur simple booléen et transmet une constante à Identity pour le host et les tenants. Une installation neuve pourrait donner des droits administratifs avec un secret connu.
- Expected Behavior — Aucune démo hors développement même avec le drapeau actif. Aucun compte à secret prédéfini. Préserver les comptes existants et inventorier ceux à renouveler.
- Files Concerned — src/Sarmat.Crm.DbMigrator/appsettings.json:6, src/Sarmat.Crm.Domain/Data/DemoTenantDataSeedContributor.cs:77–80,116–117, src/Sarmat.Crm.Domain/Data/CrmDbMigrationService.cs:54,82,111–112, src/Sarmat.Crm.Domain/CrmConsts.cs:10
- Implementation Guidance — Exiger Development et activation explicite pour les démos. Prévoir une invitation à usage unique ou un secret injecté distinct par administrateur à créer. Refuser les valeurs du gabarit avant écriture.
- Security Requirements — CRM-SEC-001. Ne jamais journaliser les identifiants de bootstrap.
- Regression Risks — Provisionnement et réexécution du seed.
- Acceptance Criteria — Aucune démo hors développement même avec le drapeau actif. Aucun compte à secret prédéfini. Préserver les comptes existants et inventorier ceux à renouveler.
- Required Tests — Base vide, seconde exécution, configuration absente et trois environnements.
- Dependencies — Décision sur le bootstrap
- Status — Open

## T02 — Diagnostics IdentityModel trop détaillés

- Task ID — T02
- Finding ID — CRM-REV-002
- Priority — P1
- Module — Confidentialité
- Objective — Diagnostics IdentityModel trop détaillés
- Current Behavior — Les deux options ShowPII et LogCompleteSecurityArtifact sont activées par défaut. Une erreur peut exposer des données ou un jeton dans les journaux.
- Expected Behavior — Aucune donnée témoin dans les sorties fichier et console, identifiant de corrélation conservé.
- Files Concerned — src/Sarmat.Crm.HttpApi.Host/appsettings.json:4, CrmHttpApiHostModule.cs:94–98
- Implementation Guidance — Désactiver les deux options par défaut, interdire les artefacts complets et filtrer les sorties Serilog.
- Security Requirements — CRM-SEC-004. Utiliser des marqueurs fictifs.
- Regression Risks — Perte de diagnostics utiles.
- Acceptance Criteria — Aucune donnée témoin dans les sorties fichier et console, identifiant de corrélation conservé.
- Required Tests — Erreur OIDC synthétique en production simulée avec configuration absente puis permissive.
- Dependencies — Aucune
- Status — Open

## T03 — Portée métier permissive

- Task ID — T03
- Finding ID — CRM-REV-003
- Priority — P1
- Module — Autorisation
- Objective — Portée métier permissive
- Current Behavior — Le service injectable renvoie toute la société et accepte chaque accès. Aucun appel métier identifié. Sa première utilisation élargirait les droits dans un tenant.
- Expected Behavior — Une portée absente ne donne jamais accès, même pour une liste ou un export.
- Files Concerned — src/Sarmat.Crm.Domain/Authorization/NullDataScopeEvaluator.cs:11–20
- Implementation Guidance — Refuser par défaut ou rendre le service explicitement indisponible tant que les politiques ne sont pas définies. Séparer permission, tenant et portée.
- Security Requirements — CRM-SEC-002. Ne pas remplacer un refus par un accès global.
- Regression Risks — Blocage de lecteurs légitimes.
- Acceptance Criteria — Une portée absente ne donne jamais accès, même pour une liste ou un export.
- Required Tests — Résolution DI, utilisateur anonyme, propriétaire inconnu, autre équipe et contexte host.
- Dependencies — Inventaire des consommateurs
- Status — Open

## T04 — Refus HTTP et isolation PostgreSQL non démontrés

- Task ID — T04
- Finding ID — CRM-REV-004
- Priority — P1
- Module — Tests
- Objective — Refus HTTP et isolation PostgreSQL non démontrés
- Current Behavior — AddAlwaysAllowAuthorization et SQLite limitent les preuves. Une régression de permission peut laisser la suite verte.
- Expected Behavior — Migration rejouable, accès légitime réussi, refus sans droit et aucune lecture ou écriture croisée, résultats CI disponibles.
- Files Concerned — test/Sarmat.Crm.TestBase/CrmTestBaseModule.cs:27, test/Sarmat.Crm.EntityFrameworkCore.Tests/EntityFrameworkCore/CrmEntityFrameworkCoreTestModule.cs:56,72
- Implementation Guidance — Créer une suite séparée avec WebApplicationFactory, authentification et politiques réelles, PostgreSQL éphémère et migrateur.
- Security Requirements — CRM-SAA-001/002. Aucun contournement des politiques ABP.
- Regression Risks — Faux positifs dus à une fixture partagée.
- Acceptance Criteria — Migration rejouable, accès légitime réussi, refus sans droit et aucune lecture ou écriture croisée, résultats CI disponibles.
- Required Tests — A/B/host, jeton A et en-tête B, liste et détail Identity, mutation refusée avec relecture en B.
- Dependencies — T01–03 et T06 pour clôturer
- Status — Open

## T05 — Révocation du jeton historique non attestée

- Task ID — T05
- Finding ID — CRM-REV-005
- Priority — P1
- Module — Secrets
- Objective — Révocation du jeton historique non attestée
- Current Behavior — La livraison relate un jeton retiré et laisse sa révocation en suspens. Sa validité et ses privilèges restent inconnus.
- Expected Behavior — Décision du titulaire datée, périmètre et résultat consignés sans valeur sensible.
- Files Concerned — docs/delivery/PHASE_0_1_DELIVERY_REPORT.md:57,90
- Implementation Guidance — Faire vérifier la révocation ou expiration par le titulaire, examiner les usages et analyser l’historique autorisé quand disponible.
- Security Requirements — CRM-SEC-004. Ne transmettre aucune donnée de connexion.
- Regression Risks — Interruption des consommateurs historiques.
- Acceptance Criteria — Décision du titulaire datée, périmètre et résultat consignés sans valeur sensible.
- Required Tests — Contrôle administratif et scan expurgé, sans utiliser le jeton.
- Dependencies — Titulaire et accès à l’historique
- Status — Open

## T06 — Configuration incomplète du client public

- Task ID — T06
- Finding ID — CRM-REV-006
- Priority — P2
- Module — OpenIddict
- Objective — Configuration incomplète du client public
- Current Behavior — Crm_App est déclaré sans RootUrl. La liste reçoit une valeur potentiellement nulle. Le client public demande aussi Password et ClientCredentials. Échec de seed possible, non observé.
- Expected Behavior — Aucun CS8604, redirections valides, aucun grant machine sur client public.
- Files Concerned — src/Sarmat.Crm.DbMigrator/appsettings.json:12–16, src/Sarmat.Crm.Domain/OpenIddict/OpenIddictDataSeedContributor.cs:63–84,112
- Implementation Guidance — Omettre le client inutilisé, valider les URI des clients actifs avant seed et limiter les flux au besoin approuvé.
- Security Requirements — CRM-SEC-001. Ne pas élargir les redirections.
- Regression Risks — Connexion Swagger et clients inscrits.
- Acceptance Criteria — Aucun CS8604, redirections valides, aucun grant machine sur client public.
- Required Tests — Client absent, URI invalide, code avec PKCE et seconde migration.
- Dependencies — Inventaire des clients, coordonner avec T01
- Status — Open

## T07 — Surface de diagnostic et ports locaux

- Task ID — T07
- Finding ID — CRM-REV-007
- Priority — P2
- Module — Exploitation
- Objective — Surface de diagnostic et ports locaux
- Current Behavior — Swagger sans condition, sonde détaillée et ports sans adresse locale explicite. Exposition réseau effective inconnue.
- Expected Behavior — Documentation indisponible publiquement hors développement, sonde sans exception, outils locaux accessibles.
- Files Concerned — src/Sarmat.Crm.HttpApi.Host/CrmHttpApiHostModule.cs:291–298, HealthChecks/HealthChecksBuilderExtensions.cs:50–55, deploy/docker/docker-compose.yml:17,33,52–53,69–70,83–84
- Implementation Guidance — Limiter Swagger au développement par défaut, publier une sonde minimale, réserver les détails aux opérateurs et lier les ports locaux à la boucle locale.
- Security Requirements — CRM-SEC-004. Conserver les contrôles réseau.
- Regression Risks — Supervision et développement local.
- Acceptance Criteria — Documentation indisponible publiquement hors développement, sonde sans exception, outils locaux accessibles.
- Required Tests — Tests HTTP par environnement et validation Compose de tous les profils.
- Dependencies — Politique de supervision
- Status — Open

## T08 — Reproductibilité et rapports GitLab

- Task ID — T08
- Finding ID — CRM-REV-008
- Priority — P2
- Module — CI
- Objective — Reproductibilité et rapports GitLab
- Current Behavior — Seul obj est transmis au build sans restore. Cache NuGet non garanti sur runner vierge. Les fichiers TRX sont déclarés JUnit.
- Expected Behavior — Runner sans cache opérationnel, compteur GitLab identique au résultat CLI.
- Files Concerned — .gitlab-ci.yml:27,35,52,65
- Implementation Guidance — Restaurer dans le job de compilation, produire du JUnit réel et conserver les TRX bruts comme artefacts.
- Security Requirements — ADR-014. Ne pas publier de configuration sensible dans les artefacts.
- Regression Risks — Restauration et restitution des tests.
- Acceptance Criteria — Runner sans cache opérationnel, compteur GitLab identique au résultat CLI.
- Required Tests — Pipeline à froid puis à chaud, contrôle de remontée d’un échec sur fixture isolée.
- Dependencies — Runner GitLab et flux NuGet autorisé
- Status — Open

## T09 — Catalogue et calendrier divergents

- Task ID — T09
- Finding ID — CRM-REV-009
- Priority — P3
- Module — Contrats
- Objective — Catalogue et calendrier divergents
- Current Behavior — Accounts et Archive annoncés divergent de Customers et Delete. Les phases IA et ventes varient entre sources. Risque de contrats incompatibles.
- Expected Behavior — Chaque opération prévue a une permission identifiée et une phase unique.
- Files Concerned — docs/api/api-catalog.md:15,29–31, src/Sarmat.Crm.Application.Contracts/Permissions/CrmPermissions.cs:10–12, docs/business/product-roadmap.md:9–14
- Implementation Guidance — Faire arbitrer le vocabulaire et les phases, aligner catalogue, matrice et règles Cursor. Distinguer archivage et suppression.
- Security Requirements — CRM-CUS-001. Préserver les droits existants.
- Regression Risks — Dérive des futurs SDK et droits.
- Acceptance Criteria — Chaque opération prévue a une permission identifiée et une phase unique.
- Required Tests — Comparer les permissions aux constantes et les routes livrées à OpenAPI.
- Dependencies — Arbitrage produit
- Status — Open

## T10 — SDK local différent de la CI

- Task ID — T10
- Finding ID — CRM-REV-010
- Priority — P4
- Module — Outillage
- Objective — SDK local différent de la CI
- Current Behavior — La CI cible le SDK 10 et le poste sélectionne 11.0.101. Écart potentiel de diagnostics.
- Expected Behavior — Version retenue documentée et reproductible.
- Files Concerned — .gitlab-ci.yml:15
- Implementation Guidance — Choisir une politique de sélection du SDK 10 compatible avec les correctifs disponibles.
- Security Requirements — ADR-002. Ne pas changer de framework cible.
- Regression Risks — Disponibilité du SDK en CI.
- Acceptance Criteria — Version retenue documentée et reproductible.
- Required Tests — Build et tests sur poste et runner propre.
- Dependencies — T08
- Status — Open
