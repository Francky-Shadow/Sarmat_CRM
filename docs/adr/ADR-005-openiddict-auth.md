# ADR-005: OpenIddict authentication

## Context

API-first CRM requires OAuth2/OIDC for Swagger, partner apps, and future mobile clients.

## Problem

Select identity server approach for Phase 1.

## Options

1. **External IdP** (Keycloak, Auth0)  
2. **OpenIddict embedded** in ABP host (template default)  
3. **Azure AD B2C** only

## Decision

**OpenIddict** integrated in `Sarmat.Crm.HttpApi.Host` with validation middleware and seeded clients (e.g. `Crm_Swagger`).

## Justification

- Already implemented in template (`CrmHttpApiHostModule`, `OpenIddictDataSeedContributor`)  
- No extra infrastructure on small VPS  
- Supports authorization code + extension for client credentials

## Consequences

- (+) Single deployable for auth + API Phase 1  
- (−) Certificate lifecycle (`openiddict.pfx`) is our responsibility in prod

## Risks

| Risk | Mitigation |
|------|------------|
| Compromise signing key | Secure PFX storage, rotation runbook |
| Scale auth separately later | Possible extraction to dedicated auth service Phase 8+ |

## Status

Accepted

## Date

2026-03-16