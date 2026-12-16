# ADR-008: RAG with pgvector

## Context

Tenant document assistance requires semantic retrieval scoped per tenant.

## Problem

Choose vector storage for RAG.

## Options

1. **Dedicated vector DB** (Pinecone, Weaviate)  
2. **PostgreSQL pgvector** in same CRM database  
3. **Elasticsearch kNN**

## Decision

Store embeddings in **PostgreSQL via pgvector** (`CrmDocumentChunks.embedding vector(n)`), filtered by `TenantId`.

## Justification

- ADR-004 single-database ops  
- Transactional consistency with document metadata  
- Adequate scale for SMB tenant document volumes initially

## Consequences

- (+) No extra service Phase 5  
- (−) DBA must tune indexes (IVFFlat/HNSW per PG version)  
- (−) Large tenants may require archiving or dedicated search later

## Risks

| Risk | Mitigation |
|------|------------|
| DB size growth | Quotas storage per plan, lifecycle policies |
| Recall quality | Re-embedding pipeline on model change |

## Status

Accepted (implementation Planned Phase 5)

## Date

2026-03-16