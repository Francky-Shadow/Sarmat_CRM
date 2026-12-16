# ADR-010: Document storage (MinIO/S3)

## Context

CRM attachments and RAG ingestion need durable binary storage beyond EF blob tables.

## Problem

Select document object storage approach.

## Options

1. **ABP BlobStoring.Database only** (current Phase 1)  
2. **MinIO self-hosted** S3-compatible on VPS  
3. **Cloud S3** (AWS, etc.)

## Decision

Phase 1–3: acceptable **database blobs** for small files; Phase 4+ migrate to **MinIO** (self-hosted) or S3-compatible with private buckets per environment.

## Justification

- MinIO fits VPS cost model (ADR-013)  
- S3 API portable to cloud later  
- Large RAG documents impractical in PG bytea

## Consequences

- (+) Scalable storage, pre-signed URLs  
- (−) Extra service to operate and backup

## Risks

| Risk | Mitigation |
|------|------------|
| Bucket misconfiguration public | IaC policy, no public ACL, integration tests |
| Orphan objects | GC job on entity delete events |

## Status

Accepted (MinIO Planned Phase 4)

## Date

2026-03-16