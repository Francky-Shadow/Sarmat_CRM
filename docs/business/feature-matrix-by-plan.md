# Matrice fonctionnelle par plan

**État implémentation :** sauf mention **Phase 1**, tout est **Planifié**.

| Fonctionnalité | Starter | Pro | Enterprise | Exigence | Phase cible |
|----------------|---------|-----|------------|----------|-------------|
| Multi-tenant & utilisateurs | ✓ | ✓ | ✓ | CRM-SAA-001/002 | 1 |
| OIDC / API | ✓ | ✓ | ✓ | CRM-SAA-003, CRM-SEC-001 | 1 |
| Comptes & contacts | ✓ (limite 500 comptes) | ✓ | ✓ illimité | CRM-CUS-001/002 | 2 |
| Recherche avancée | Basique | ✓ | ✓ | CRM-CUS-003 | 2–3 |
| Leads & conversion | — | ✓ | ✓ | CRM-LEAD-001/002 | 3 |
| Pipeline opportunités | — | ✓ | ✓ | CRM-SALES-001 | 3 |
| Activités & calendrier | — | ✓ | ✓ | — | 4 |
| Stockage documents (Go) | 1 | 10 | 100+ | — | 4 (ADR-010) |
| Assistant IA | — | Quota bas | Quota élevé | CRM-AI-002/003 | 5 |
| RAG documents | — | ✓ | ✓ | CRM-AI-002 | 5 |
| Multi-devise | ✓ (1 devise) | ✓ (3) | ✓ illimité | CRM-SALES-002 | 6 |
| Facturation & plans | — | ✓ | ✓ | CRM-BILL-001 | 6 |
| Webhooks / intégrations | — | Limité | ✓ | — | 7 |
| SLA support | — | — | ✓ | — | 8 |
| Redis / bus événements | — | — | Infra | CRM-SAA | 8 |

## Quotas IA indicatifs (à calibrer)

| Plan | Tokens / mois / tenant | Requêtes assistant / jour |
|------|------------------------|---------------------------|
| Pro | 500k | 50 |
| Enterprise | 5M+ | 500+ |

Voir `ai/ai-cost-management.md` pour le modèle de coût.

## Notes ABP OSS vs Commercial

- **Edition utilisée :** open source (Identity, TenantManagement modules gratuits).
- **Non requis pour cette matrice :** Volo.Saas (commercial) — abonnements CRM-BILL implémentés en module maison **Planifié** Phase 6.