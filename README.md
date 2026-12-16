# Sarmat CRM Intelligence — Backend

SaaS B2B multi-tenant CRM platform by **Sarmat**.  
**Know your customers. Grow your business.**

Backend-first · API-first · Security by Design · AI by Design  
Stack: **.NET 10 · ABP Framework 10.4.1 (OSS) · EF Core · PostgreSQL · OpenIddict**

## Quick start

```powershell
cd "D:\Projects\Mine\Sarmat CRM\Sarmat.Crm"
copy .env.example .env

# Requires Docker Desktop running
docker compose -f deploy/docker/docker-compose.yml --env-file .env up -d

dotnet restore Sarmat.Crm.slnx
dotnet build Sarmat.Crm.slnx
dotnet run --project src/Sarmat.Crm.DbMigrator
dotnet run --project src/Sarmat.Crm.HttpApi.Host
```

- Swagger / OpenAPI : disponible en Development sur l’hôte HTTPS (voir `launchSettings.json`)
- Health : `/health-status`
- Demo tenants (DbMigrator / Development) : `demo-alpha`, `demo-beta` — user `admin` / `1q2w3E*`

## Solution layout

| Area | Path |
|---|---|
| Host API | `src/Sarmat.Crm.HttpApi.Host` |
| Domain / Application / EF | `src/Sarmat.Crm.*` |
| Tests | `test/` |
| Docs | `docs/` |
| Docker | `deploy/docker/` |
| Module strategy | `modules/README.md` |
| Agent rules | `AGENTS.md`, `.cursor/rules/` |

## Current phase

**Phase 1 — SaaS Foundation** delivered (see `docs/delivery/PHASE_0_1_DELIVERY_REPORT.md`).  
CRM Core modules (Customers, Leads, Sales…) start in **Phase 2**.

## Tests

```powershell
dotnet test Sarmat.Crm.slnx
```

## Security notes

- Never commit `.env`, `appsettings.secrets.json`, or real API keys
- Demo accounts must never be enabled in Production (`Crm:SeedDemoTenants`)
- No ABP Commercial license is assumed

## Licence note

ABP Framework packages used here are **open source**. Commercial ABP modules (Saas Pro, etc.) are out of scope until a license is acquired and documented via ADR.
