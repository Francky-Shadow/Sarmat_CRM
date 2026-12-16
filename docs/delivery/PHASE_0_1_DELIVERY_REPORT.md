# Rapport de livraison — Phases 0 & 1

**Produit :** Sarmat CRM Intelligence  
**Date :** 2026-03-16  
**Éditeur :** Sarmat  
**Signature :** Know your customers. Grow your business.

---

## Executive Summary

Le socle backend ABP (Open Source) est créé, documenté et vérifié par compilation + tests.  
Le workspace retenu est `D:\Projects\Mine\Sarmat CRM\Sarmat.Crm` car `D:\Projects\Sarmat.CRM` n’existait pas.  
Aucun frontend métier n’a été développé. Les modules CRM Core restent **Planifiés** (Phase 2+).

## Architecture

| Décision | Choix |
|---|---|
| Style | Modular Monolith (ABP layered) |
| Runtime | .NET 10 (`net10.0`) |
| Framework | ABP Framework **10.4.1** (OSS, LGPL-3.0) |
| UI template | `no-ui` (API Host only ; LeptonX Lite présent pour pages Account/OpenIddict) |
| ORM / DB | EF Core + PostgreSQL |
| Auth | OpenIddict + ABP Identity |
| Multi-tenancy | Activé (`TenantId`, shared database) |
| Licence Commercial | **Non assumée** — pas de modules Saas/Pro commerciaux |

## Implemented Features

- Solution ABP layered + DbMigrator + HttpApi.Host
- Multi-tenancy, Identity, OpenIddict, Feature Management, Permission Management, Audit Logging
- Permissions CRM granulaires (`Crm.*`)
- Feature flags & quotas (`Crm.Features.*`)
- Enums SaaS (`TenantLifecycleStatus`, `SubscriptionPlanNames`)
- Contrat Data Scope + `NullDataScopeEvaluator` (Phase 1)
- Seed optionnel `demo-alpha` / `demo-beta` (DbMigrator / Development uniquement)
- Migration EF `Initial`
- Docker Compose (PostgreSQL+pgvector, Redis, RabbitMQ ; profils mail/storage)
- GitLab CI skeleton
- Tests isolation multi-tenant, naming permissions/features, architecture couches
- Documentation Phase 0 (BRS/DSF/DST/ADR/rules)

## Database

- Migration : `src/Sarmat.Crm.EntityFrameworkCore/Migrations/20261216105851_Initial.cs`
- Schéma ABP : Identity, Tenants, Permissions, Features, OpenIddict, Audit, Settings, BackgroundJobs, BlobStoring
- Aucune table métier CRM (Customers/Leads…) — Phase 2

## API

Endpoints ABP standards exposés par HttpApi.Host (Identity, Tenants, Account, Permissions, Features, Swagger en Development, health `/health-status`).  
Routes métier `/api/v1/crm/*` : **Planifiées**.

## Security

- Secrets template NuGet GitHub **retirés** du `NuGet.Config` (token en clair détecté à la génération ABP)
- `.env` / `appsettings.secrets.json` ignorés
- Isolation tenant testée (filtre `IMultiTenant`)
- Seed démo **opt-in** (`Crm:SeedDemoTenants`), jamais par défaut en Production

## Testing (résultats réels)

| Suite | Résultat |
|---|---|
| Domain.Tests | 1 passed |
| Application.Tests | 1 passed |
| ArchitectureTests | 2 passed |
| EntityFrameworkCore.Tests | 5 passed (incl. isolation multi-tenant) |
| **Build** | **Succeeded** (0 error) |

## Known Issues

1. **Docker Desktop** non démarré sur la machine de livraison → `docker compose up` non exécuté ici ; stack définie et documentée.
2. Proxy entreprise (407) peut bloquer NuGet/ABP CLI ; contournement : `NO_PROXY=*` / config NuGet locale.
3. Script `initialize-solution.ps1` bloqué par Execution Policy Windows à la création ; solution utilisable sans ce script.
4. Data Scope réel (équipes/agences) reporté Phase 2.
5. Worker dédié, Redis/RabbitMQ wiring applicatif, CPM `Directory.Packages.props` : dette volontaire Phase 1.

## Technical Debt

- Versions packages encore déclarées par projet (pas encore CPM complet)
- `NullDataScopeEvaluator` temporaire
- Pas de Testcontainers PostgreSQL encore (tests EF via SQLite ABP)
- Images Docker applicatives HttpApi.Host non finalisées

## Pending Decisions

- Validation ABP **10.4.1** vs montée vers **10.7** / **11.x**
- Politique de révocation du PAT GitHub accidentellement présent dans le template d’origine (déjà retiré du repo)
- Choix hébergeur VPS initial et domaine API
- Activation réelle Mobile Money / WhatsApp (Phase 5/7) sous accords commerciaux

## Next Steps

1. Démarrer Docker Desktop puis `docker compose -f deploy/docker/docker-compose.yml --env-file .env up -d`
2. Exécuter `dotnet run --project src/Sarmat.Crm.DbMigrator`
3. Démarrer `Sarmat.Crm.HttpApi.Host`, vérifier Swagger + `/health-status`
4. Enchaîner **Phase 2 — CRM Core** (Organizations, Customers, Leads, Pipelines, Opportunities, Activities)

## How to Run

```powershell
cd "D:\Projects\Mine\Sarmat CRM\Sarmat.Crm"
copy .env.example .env
# Démarrer Docker Desktop, puis :
docker compose -f deploy/docker/docker-compose.yml --env-file .env up -d
dotnet restore Sarmat.Crm.slnx
dotnet build Sarmat.Crm.slnx
dotnet run --project src/Sarmat.Crm.DbMigrator
dotnet run --project src/Sarmat.Crm.HttpApi.Host
dotnet test Sarmat.Crm.slnx
```

Comptes démo (si seed activé) : tenants `demo-alpha` / `demo-beta`, user `admin` / `1q2w3E*` — **dev/test uniquement**.
