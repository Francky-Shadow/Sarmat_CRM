# ADR-006: Event-driven integration

## Context

Multiple modules (Core, Sales, Intelligence, Billing) must stay loosely coupled inside the monolith.

## Problem

Choose integration style between modules.

## Options

1. **Direct Domain/repository calls across modules**  
2. **In-process domain/integration events (`ILocalEventBus`)**  
3. **Distributed bus (RabbitMQ) immediately**

## Decision

Start with **ABP local events**; introduce **RabbitMQ distributed bus** in Phase 8 scale. Design handlers **idempotent** for future distribution.

## Justification

- No RabbitMQ dependency for Phase 1–2 delivery  
- Events already align with ABP patterns (`event-driven-design.md`)  
- Clear upgrade path when multiple host instances exist

## Consequences

- (+) Simpler local dev  
- (−) Events lost if process crashes before handler — acceptable early; outbox later

## Risks

| Risk | Mitigation |
|------|------------|
| Hidden synchronous chains | Document events in DSF; forbid cross-module repository access |
| Dual-write without outbox | Add outbox table before multi-instance prod |

## Status

Accepted

## Date

2026-03-16