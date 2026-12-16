# ADR-014: Testing strategy

## Context

Quality required for multi-tenant CRM and future billing/AI without large QA team.

## Problem

Define default testing approach for all phases.

## Options

1. **Manual testing only**  
2. **Pyramid: unit + integration + selective API E2E**  
3. **100% E2E browser**

## Decision

**Test pyramid** with xUnit; PostgreSQL integration via Testcontainers for EF; API smoke via `WebApplicationFactory`; AI provider mocked in unit tests; evaluation sets nightly for prompts.

## Justification

- Existing test projects from ABP template  
- Tenant isolation bugs are high impact — integration tests mandatory from Phase 2  
- Documented in `testing/test-strategy.md`

## Consequences

- (+) Confidence for refactors  
- (−) CI time increases with Testcontainers

## Risks

| Risk | Mitigation |
|------|------------|
| Flaky integration tests | Deterministic seeds, isolated databases |
| Untested permissions | Each `Crm.*` permission has at least one deny test |

## Status

Accepted

## Date

2026-03-16