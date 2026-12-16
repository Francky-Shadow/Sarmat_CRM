# ADR-003: Multi-tenancy (shared database)

## Context

SaaS CRM with many SMB tenants; team size and budget favor single PostgreSQL instance initially.

## Problem

Select tenancy data isolation model for Phase 1–6.

## Options

1. **Database per tenant**  
2. **Schema per tenant**  
3. **Shared database, shared schema, `TenantId` column** (ABP default)  
4. Hybrid (shared default + dedicated DB for enterprise)

## Decision

**Shared database + `TenantId`** with ABP global filters (`MultiTenancyConsts.IsEnabled = true`).

## Justification

- Lowest cost and simplest migrations (single migrator)  
- ABP first-class support and proven pattern  
- Enterprise dedicated DB remains optional via `TenantConnectionString` later

## Consequences

- (+) One migration stream, simpler backup  
- (−) Strict coding discipline required to prevent cross-tenant leaks (tests TD-008)

## Risks

| Risk | Mitigation |
|------|------------|
| Noisy neighbor performance | Indexing, connection pooling, scale-up VPS / read replica Phase 8 |
| Cross-tenant bug | Integration tests, code review, IMultiTenant on all aggregates |

## Status

Accepted

## Date

2026-03-16