# ADR-012: Modularization strategy

## Context

ADR-001 modular monolith requires concrete project structure as CRM features grow.

## Problem

When and how to split code from flat `Sarmat.Crm.*` into feature modules.

## Options

1. **Stay single Domain/Application forever**  
2. **Incremental ABP modules** under `modules/` per bounded context  
3. **Separate solutions/repos per module**

## Decision

**Incremental ABP modules** starting Phase 2 with `Crm.Core`; add Sales, Activities, Intelligence, Billing per roadmap. Single `CrmDbContext` with extension methods initially.

## Justification

- Matches `modularization-strategy.md` and DDD boundaries  
- Keeps one deployable until proven otherwise  
- Aligns with ABP `[DependsOn]` composition in host

## Consequences

- (+) Clear ownership per module  
- (−) Solution file growth — use solution folders

## Risks

| Risk | Mitigation |
|------|------------|
| Circular dependencies | Enforce dependency diagram in reviews |
| Premature module split | Split when second team or clear context boundary |

## Status

Accepted

## Date

2026-03-16