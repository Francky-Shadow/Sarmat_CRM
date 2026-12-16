# État du projet — Sarmat CRM Intelligence

## Revue indépendante du 16 décembre 2026

**Phase 1 partielle · REMEDIATION_REQUIRED.** Le bilan de livraison ci-dessous est historique. Le socle compile avec trois avertissements et les neuf tests découverts passent. Seul AC-PLAT-005 est confirmé. Les parcours PostgreSQL, santé, Swagger/OAuth et création tenant avec connexion restent à démontrer. Cinq P1 ouverts. Aucun parcours commercial validé. Phase 2 en attente de contre-revue.

[Rapport et scores](engineering/reviews/CODEX_INITIAL_TECHNICAL_REVIEW.md) · [Instructions Cursor](engineering/handoff/CODEX_TO_CURSOR.md) · [Backlog](engineering/handoff/REMEDIATION_BACKLOG.md)

## Bilan de livraison initial

**Date :** 2026-03-16  
**Phase :** 0 documentée · **1 livrée** (socle SaaS)

## Synthèse

| Zone | État | Commentaire |
|------|------|-------------|
| Documentation Phase 0 | **Livrée** | `docs/` + 15 ADR + règles Cursor + `AGENTS.md` |
| Solution ABP | **Livrée** | ABP 10.4.1 / .NET 10 / no-ui / PostgreSQL / OpenIddict |
| Permissions & Features CRM | **Livrées** | `Crm.*` / `Crm.Features.*` |
| Migration `Initial` | **Livrée** | EF Core |
| Docker Compose | **Livré** | Postgres+pgvector, Redis, RabbitMQ (+ profils) |
| Tests isolation / architecture | **Passés** | Voir rapport de livraison |
| Modules CRM métier | **Planifié** | Phase 2+ |
| Redis/RabbitMQ câblage app | **Planifié** | Conteneurs prêts, pas encore consommés |
| Frontend métier | **Hors scope** | |

## Workspace

- **Retenu :** `D:\Projects\Mine\Sarmat CRM\Sarmat.Crm`
- **Non retenu :** `D:\Projects\Sarmat.CRM` (inexistant)

## Références

- Rapport : `docs/delivery/PHASE_0_1_DELIVERY_REPORT.md`
- Roadmap : `docs/business/product-roadmap.md`
- Next : `docs/NEXT_STEPS.md`
