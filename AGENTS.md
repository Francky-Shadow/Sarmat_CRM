# Sarmat CRM — Guide des agents (IA & humains)

**Produit :** Sarmat CRM Intelligence  
**Signature :** *Know your customers. Grow your business.*  
**Référent solution :** `D:\Projects\Mine\Sarmat CRM\Sarmat.Crm`  
**Dernière mise à jour documentation :** 2026-03-16

## Décisions d’environnement

| Sujet | Décision |
|--------|-----------|
| Workspace | `D:\Projects\Mine\Sarmat CRM` — le chemin préféré `D:\Projects\Sarmat.CRM` **n’existait pas** au moment de l’initialisation |
| Racine solution | `Sarmat.Crm\` sous le workspace ci-dessus |
| Frontend métier | **Aucun** — template ABP `no-ui` ; assets LeptonX Lite sur l’hôte pour pages compte/Swagger uniquement |
| Licence ABP | **Open Source** uniquement — ne pas supposer Volo.Abp.* Commercial (SaaS, Identity Pro, etc.) |
| Autres produits Sarmat | Seul `Sarmat.Nexus.Solution` est accessible (stack différente, **pas ABP**) — **ne pas copier** sans autorisation |

## Phase courante

| Phase | Intitulé | État |
|-------|----------|------|
| **0** | Architecture, documentation, gouvernance | **En cours** (ce dépôt `docs/`) |
| **1** | Plateforme ABP (host API, OpenIddict, Identity, Tenant, EF PostgreSQL) | **Implémenté** (gabarit + modules infra) |
| **2–8** | CRM métier, IA, facturation, intégrations, scale | **Planifié** — voir `docs/business/product-roadmap.md` |

## Stack technique (cible Phase 0–1)

- ASP.NET Core, **ABP Framework OSS**, DDD, **monolithe modulaire**
- EF Core + **PostgreSQL**
- **OpenIddict** (auth OAuth/OIDC intégré au host)
- **Multi-tenant** : base partagée + filtre `TenantId` (`MultiTenancyConsts.IsEnabled = true`)
- **Planifié** : Redis (cache), RabbitMQ (bus d’événements), Docker Compose complet, MinIO/S3 (documents)

## Structure projet (couches ABP standard)

```
src/
  Sarmat.Crm.Domain.Shared
  Sarmat.Crm.Domain
  Sarmat.Crm.Application.Contracts
  Sarmat.Crm.Application
  Sarmat.Crm.EntityFrameworkCore   → CrmDbContext
  Sarmat.Crm.HttpApi
  Sarmat.Crm.HttpApi.Host            → point d’entrée API + auth
  Sarmat.Crm.DbMigrator
test/                                 → tests gabarit ABP
docs/                                 → documentation produit & architecture
.cursor/rules/                        → règles Cursor projet (en plus de framework/)
```

**Modules métier CRM** : **non créés** — à ajouter sous `modules/` ou projets dédiés selon `docs/architecture/modularization-strategy.md`.

## Règles impératives pour les agents

1. **Ne pas modifier** le comportement métier CRM tant qu’il n’existe pas — ne pas inventer d’API « déjà en prod ».
2. **API-first** : contrats dans `Application.Contracts`, permissions explicites (`[Authorize]` + définitions).
3. **Multi-tenant** : toute entité métier future doit implémenter `IMultiTenant` ; filtrage global EF activé.
4. **Sécurité** : ne jamais committer secrets production ; remplacer chaînes de `appsettings.json` par variables d’environnement en déploiement.
5. **Documentation** : toute feature livrée met à jour `docs/IMPLEMENTATION_LOG.md`, `docs/PROJECT_STATUS.md`, et la traçabilité (`docs/functional/requirements-traceability.md`).
6. **Langue** : docs business/fonctionnel en **français** ; ADR et technique en anglais ou français selon clarté.
7. **Tests** : suivre `docs/testing/test-strategy.md` ; pas de couverture fictive sur modules planifiés.

## Carte de la documentation

| Besoin | Fichier |
|--------|---------|
| Vision & exigences | `docs/business/` |
| DSF, règles, permissions | `docs/functional/` |
| Architecture & ADR | `docs/architecture/`, `docs/adr/` |
| Données | `docs/database/` |
| Sécurité & IA | `docs/security/`, `docs/ai/` |
| API & déploiement | `docs/api/`, `docs/deployment/` |
| Exploitation | `docs/operations/` |
| Dette & prochaines étapes | `docs/TECHNICAL_DEBT.md`, `docs/NEXT_STEPS.md` |

## Règles Cursor

- Règles framework ABP : `.cursor/rules/framework/`
- Règles projet Sarmat : `.cursor/rules/*.mdc` (architecture, DDD, tenancy, sécurité, etc.)

## Revue indépendante du 16 décembre 2026

Le tableau de phase initial décrit la livraison de Cursor. Pour le statut de validation, consulter [PROJECT_STATUS](docs/PROJECT_STATUS.md) et le [handoff actif](docs/engineering/handoff/CODEX_TO_CURSOR.md). La phase 1 reste en remédiation. Cursor implémente, Codex contre-vérifie et le responsable produit accepte la phase. Vérifier branche, commit, modifications et tâches actives avant édition. En l’absence de Git, signaler la limite et préserver les travaux existants.

Depuis la racine de la solution, exécuter `dotnet restore Sarmat.Crm.slnx`, `dotnet build --no-restore`, `dotnet test --no-build` et `docker compose -f deploy/docker/docker-compose.yml --env-file .env config -q`. Réserver les essais du migrateur à une base jetable identifiée. Ne jamais afficher de secret. Documenter les contrôles non exécutés.

Déduire le tenant du contexte serveur, refuser une portée inconnue et vérifier les relations inter-agrégats. Tester les refus HTTP avec les politiques réelles et PostgreSQL isolé. Ne jamais transformer une permission déclarée en preuve de protection.

Appliquer .cursor/rules/ai-governance.mdc dès la conception. Versionner les prompts, isoler les sources, vérifier les quotas avant appel, suivre les coûts sans données brutes, valider les sorties et les décisions sensibles. Simuler les fournisseurs en CI. Le calendrier IA reste à arbitrer.

Bloquer toute livraison avec P0 ouvert. Corriger ou faire accepter explicitement chaque P1 avec responsable et échéance. Exiger les tests critiques et les preuves de régression. Ne pas déployer, pousser, activer une licence ou modifier des données réelles sans mandat.

## Contacts produit (à compléter)

- Marché initial : **Kinshasa, RDC**, puis Afrique francophone, puis international.
