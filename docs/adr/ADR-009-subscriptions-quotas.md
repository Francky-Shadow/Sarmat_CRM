# ADR-009: Subscriptions and quotas

## Context

Monetization via Starter/Pro/Enterprise plans with AI and storage limits (CRM-SAA-004/005, CRM-BILL-001).

## Problem

Implement tenancy plans without assuming ABP Commercial SaaS module.

## Options

1. **Volo.Saas / ABP Commercial SaaS**  
2. **Custom `Crm.Billing` module** (plans, subscription state, usage counters)  
3. **External billing only** (Stripe) with minimal local state

## Decision

**Custom Billing module** storing plans, tenant subscription, and usage quotas; optional payment provider webhooks Phase 6–7.

## Justification

- OSS stack constraint (ADR-002)  
- Kinshasa-specific payment channels need custom integration  
- Quotas unify AI tokens, seats, storage

## Consequences

- (+) Full control soft-lock (CRM-BILL-004)  
- (−) Engineering cost vs Commercial SaaS  
- (−) Must keep billing rules synchronized with `feature-matrix-by-plan.md`

## Risks

| Risk | Mitigation |
|------|------------|
| Billing bugs block tenants | Grace period; read-only vs hard lock policy tested |
| Quota bypass | Enforce in application layer, not UI only |

## Status

Accepted (implementation Planned Phase 6)

## Date

2026-03-16