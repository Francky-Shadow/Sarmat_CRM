# ADR-004: PostgreSQL

## Context

ABP template selected PostgreSQL; future RAG needs vector search.

## Problem

Choose primary relational database.

## Options

1. **SQL Server**  
2. **PostgreSQL**  
3. **MySQL**

## Decision

**PostgreSQL** as the sole relational store for platform and CRM data.

## Justification

- Template and `ConnectionStrings:Default` already PostgreSQL  
- **pgvector** extension for embeddings (ADR-008)  
- Strong JSON, indexing, open-source friendly on VPS

## Consequences

- (+) Unified DB for CRM + vectors  
- (−) Team Windows dev must run PostgreSQL locally or Docker

## Risks

| Risk | Mitigation |
|------|------------|
| Managed PG cost | Start self-hosted on VPS; migrate to managed if needed |
| Extension support on host | Verify `vector` available on chosen PG version |

## Status

Accepted

## Date

2026-03-16