# Modèle de menaces (STRIDE)

**Périmètre :** Sarmat.Crm.HttpApi.Host + PostgreSQL (+ services planifiés)  
**Date :** 2026-03-16

## Actifs

- Données CRM tenant (PII, opportunités, documents)
- Jetons OAuth / refresh tokens
- Clés API IA et stockage objet
- Secrets configuration

## Analyse STRIDE

| Menace | Exemple | Mitigation | État |
|--------|---------|------------|------|
| **S** Spoofing | Token volé | TLS, durée vie courte, rotation refresh | Phase 1 partiel |
| **T** Tampering | Altération montant opportunité | AuthZ, audit, validation serveur | Métier planifié |
| **R** Repudiation | Négation action | Audit logs CRM-SEC-003 | Phase 1 |
| **I** Information disclosure | Fuite cross-tenant | `TenantId` filter, tests TD-008 | Métier planifié |
| **D** Denial of service | Flood API | Rate limit reverse proxy, quotas | Planifié |
| **E** Elevation | User obtient rôle admin | Permissions granulaires, pas d’IDOR | Phase 2+ |

## Menaces IA (Phase 5)

| Menace | Mitigation |
|--------|------------|
| Prompt injection vers données autre tenant | RAG scoping strict `TenantId` + BR-AI-002 |
| Fuite PII vers LLM externe | Minimisation contexte, DPA fournisseur, opt-out champs sensibles |
| Coût abusif | Quotas CRM-AI-003 |

## Trust boundaries

1. Internet → reverse proxy
2. Proxy → application (réseau privé Docker)
3. Application → PostgreSQL (credentials limités)
4. Application → LLM (HTTPS, clé par env)

## Revue

- À chaque phase majeure et avant prod Kinshasa pilote.