# ADR-015: Data protection

## Context

CRM holds PII; AI phase increases external data transfer risk (CRM-SEC-004).

## Problem

Define baseline data protection approach across storage, transit, and AI.

## Options

1. **TLS only, no field-level encryption**  
2. **TLS + encryption at rest (disk) + ABP setting encryption + AI minimization**  
3. **Full field-level encryption all PII**

## Decision

**TLS everywhere** in prod; **PostgreSQL volume encryption** at infrastructure level; **ABP `StringEncryption`** for app secrets/settings; **no PII in AI logs**; document retention and export in `data-protection.md`; field-level encryption only for designated attributes if legal requires later.

## Justification

- Balances SMB team effort vs risk  
- Aligns with threat model STRIDE  
- Avoids query complexity of universal field encryption

## Consequences

- (+) Clear ops checklist  
- (−) DB admin with disk access can read PII — mitigate via access control

## Risks

| Risk | Mitigation |
|------|------------|
| Dev secrets in repo | TD-001 User Secrets policy |
| LLM subprocessors | DPA and allow-list URLs |

## Status

Accepted

## Date

2026-03-16