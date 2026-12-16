# ADR-011: Multi-currency model

## Context

Kinshasa market uses CDF and USD; opportunities need consistent reporting (CRM-SALES-002).

## Problem

How to store and display monetary amounts.

## Options

1. **Single currency per tenant** only  
2. **Amount + ISO 4217 currency code** per opportunity; reporting via FX table  
3. **Store everything in USD** internally only

## Decision

Store **decimal amount + `CurrencyCode` (ISO 4217)** on monetary entities; tenant default currency setting; optional daily FX rates table for dashboards (not for legal accounting).

## Justification

- Transparent for local users (CDF invoices mindset)  
- Avoid silent FX errors in single-field amount  
- Enterprise plan allows multiple active currencies per feature matrix

## Consequences

- (+) Clear semantics  
- (−) Aggregation across currencies requires FX service or explicit conversion rules

## Risks

| Risk | Mitigation |
|------|------------|
| Stale FX rates | Source metadata + admin refresh; label reports "indicative" |
| Rounding | Use `numeric(18,2)` and banker's rounding in domain |

## Status

Accepted (implementation Planned Phase 3/6)

## Date

2026-03-16