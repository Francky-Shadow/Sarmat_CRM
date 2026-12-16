# ADR-013: Initial VPS deployment

## Context

Early Kinshasa pilot needs predictable cost and simple operations.

## Problem

Choose first production hosting model.

## Options

1. **Kubernetes cluster**  
2. **PaaS (Azure App Service, etc.)**  
3. **Single VPS** with Docker Compose (reverse proxy + app + PostgreSQL)

## Decision

**Single VPS** running Docker containers for `HttpApi.Host`, `DbMigrator` job, PostgreSQL; optional co-located MinIO/Redis later.

## Justification

- Minimal monthly cost for pilot  
- Matches team skill and ADR-001 single artifact  
- Documented in `production-deployment.md`

## Consequences

- (+) Fast path to production  
- (−) Single point of failure until HA Phase 8  
- (−) Manual scaling

## Risks

| Risk | Mitigation |
|------|------------|
| Hardware failure | Automated backups, restore drill |
| Latency DRC ↔ VPS region | Measure; relocate VPS or CDN edge if needed |

## Status

Accepted

## Date

2026-03-16