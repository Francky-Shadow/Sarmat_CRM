# Architecture IA

**État :** entièrement **Planifié** (Phase 5) — aucun code module IA dans la solution actuelle.

## Objectifs

- Assistant contextuel CRM (synthèse compte, prochaine action)
- RAG sur documents tenant + champs CRM autorisés
- **Gouvernance** : quotas, audit, fournisseur interchangeable

## Composants planifiés

```mermaid
flowchart LR
  API[Crm.Intelligence.HttpApi] --> Gateway[IA Gateway Service]
  Gateway --> Quota[Quota Checker Billing]
  Gateway --> RAG[RAG Retriever pgvector]
  Gateway --> Provider[IAProvider abstraction]
  Provider --> Ext[LLM API externe]
  RAG --> PG[(PostgreSQL)]
  Ingest[Document Ingestion Worker] --> RAG
  Ingest --> Obj[MinIO]
```

## Couches

| Couche | Responsabilité |
|--------|----------------|
| **Application** | `IAssistantAppService`, orchestration, mapping DTO |
| **Domain** | Politiques quota, value objects `PromptTemplateId` |
| **Infrastructure** | Clients HTTP, embeddings, stockage vecteurs |
| **Contracts** | DTOs stables pour clients API |

## Flux requête (UC-AI-001)

1. Vérifier permission `Crm.AI.UseAssistant`
2. Vérifier quota tenant (BR-AI-001)
3. Construire contexte **minimal** (IDs, champs non sensibles)
4. Retrieval top-k chunks document + fiches CRM
5. Appel LLM via `IAICompletionProvider`
6. Persister audit (hash prompt, latence, tokens, pas de PII en clair)

## Isolation tenant

- Index vectoriel **filtré** `TenantId` obligatoire (BR-AI-002)
- Jamais de cache embedding cross-tenant

## Non-objectifs v1 IA

- Agents autonomes modifiant données sans confirmation
- Entraînement modèle propriétaire

## Références

ADR-007, ADR-008, `prompt-governance.md`, `ai-cost-management.md`, `ai-evaluation.md`