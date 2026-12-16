# Catalogue API

**Dernière mise à jour :** 2026-03-16

## Phase 1 — Disponible (modules ABP / template)

| Zone | Base path | Description | Auth |
|------|-----------|-------------|------|
| Account | `/api/account/*` | Profil, login pages (web) | Mixte |
| Identity | `/api/identity/*` | Users, roles, OUs | Oui |
| Tenant management | `/api/multi-tenancy/tenants/*` | CRUD tenants (host) | Oui |
| Features | `/api/feature-management/*` | Features | Admin |
| Permissions | `/api/permission-management/*` | Grants | Admin |
| Settings | `/api/setting-management/*` | Settings | Admin |
| Audit | `/api/audit-logging/*` | Logs | Admin |

> Chemins exacts selon controllers générés ABP — vérifier Swagger local `https://localhost:44313/swagger`.

## Phase 1 — Application custom minimale

| Endpoint | État | Note |
|----------|------|------|
| `CrmController` | Template | Pas d’API métier CRM |

## Planifié — Phase 2 Core

| Ressource | Méthodes | Permission |
|-----------|----------|------------|
| `/api/crm/accounts` | GET, POST | `Crm.Accounts.*` |
| `/api/crm/accounts/{id}` | GET, PUT | |
| `/api/crm/accounts/{id}/archive` | POST | `Crm.Accounts.Archive` |
| `/api/crm/contacts` | GET, POST | `Crm.Contacts.*` |

## Planifié — Phase 3 Sales

| Ressource | Méthodes |
|-----------|----------|
| `/api/crm/leads` | CRUD + `convert` |
| `/api/crm/opportunities` | CRUD + `change-stage` |
| `/api/crm/pipeline-stages` | GET, PUT (admin) |

## Planifié — Phase 5 Intelligence

| Ressource | Méthodes |
|-----------|----------|
| `/api/crm/ai/assistant/complete` | POST |
| `/api/crm/ai/documents` | POST upload metadata |
| `/api/crm/ai/usage` | GET quotas |

## Planifié — Phase 6 Billing

| Ressource | Méthodes |
|-----------|----------|
| `/api/crm/billing/subscription` | GET |
| `/api/crm/billing/checkout` | POST |

## Health

| Path | Description |
|------|-------------|
| `/health-status` | Config `App:HealthCheckUrl` |