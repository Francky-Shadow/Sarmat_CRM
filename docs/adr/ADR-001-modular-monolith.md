# ADR-001: Modular monolith

## Context

Sarmat CRM Intelligence targets Kinshasa-first SMB SaaS with a small team, API-first delivery, and future CRM + AI modules without premature microservices complexity.

## Problem

Choose a deployable architecture that supports DDD module boundaries while minimizing operational cost on an initial VPS.

## Options

1. **Microservices** from day one  
2. **Classic layered monolith** without module boundaries  
3. **Modular monolith** (single deployable, explicit module packages and integration events)

## Decision

Adopt a **modular monolith**: one `HttpApi.Host` process, bounded contexts as ABP modules (`Crm.Core`, `Crm.Sales`, etc.).

## Justification

- Ops simplicity on VPS (ADR-013)  
- ABP module system maps cleanly to bounded contexts  
- Extraction path remains open if scale proves need (Phase 8)

## Consequences

- (+) Single pipeline build/deploy  
- (+) ACID transactions across modules via EF UoW initially  
- (−) Risk of tight coupling if dependency rules not enforced (see ADR-012)

## Risks

| Risk | Mitigation |
|------|------------|
| Monolith becomes unmaintainable | Module dependency lint/reviews, event-based integration |
| Over-extraction too early | ADR criteria in modularization-strategy.md |

## Status

Accepted

## Date

2026-03-16