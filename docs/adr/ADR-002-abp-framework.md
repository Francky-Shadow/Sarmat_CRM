# ADR-002: ABP Framework (Open Source)

## Context

Backend-first CRM on ASP.NET Core needs Identity, multi-tenancy, permissions, EF integration, and OpenAPI.

## Problem

Build from scratch vs adopt a modular application framework.

## Options

1. **Plain ASP.NET Core** + custom auth/tenancy  
2. **ABP Framework OSS** (Identity, TenantManagement, OpenIddict integration)  
3. **ABP Commercial** (SaaS, Identity Pro, LeptonX full)

## Decision

Use **ABP Framework Open Source** only; **no Commercial license assumed**.

## Justification

- Template already generated: app, no-ui, EF, PostgreSQL, multi-tenancy  
- OSS modules cover Phase 1 platform needs  
- Commercial SaaS module not required if custom Billing (ADR-009)

## Consequences

- (+) Faster Identity/Tenant/Permission baseline  
- (−) Team must learn ABP conventions (`.cursor/rules/framework/`)  
- (−) Some template comments reference Commercial editions — ignore for design

## Risks

| Risk | Mitigation |
|------|------------|
| Hitting Commercial-only feature | Design custom or reassess license explicitly |
| Vendor coupling | Keep domain logic in our modules, use abstractions for AI |

## Status

Accepted

## Date

2026-03-16