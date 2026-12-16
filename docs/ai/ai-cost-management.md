# Gestion des coûts IA

## Modèle de coût

```
Coût mensuel tenant ≈ Σ (tokens_in × prix_in + tokens_out × prix_out) + coût embedding ingestion
```

## Quotas (CRM-AI-003)

| Compteur | Scope | Action si dépassement |
|----------|-------|------------------------|
| Tokens complétion / mois | Tenant | HTTP 429, BR-AI-001 |
| Requêtes assistant / jour | Tenant | Throttle |
| Mo documents indexés | Tenant | Refus upload |
| Embedding jobs / heure | Tenant | Queue différée |

Intégration module **Billing** Phase 6 (`CrmUsageQuotas`).

## Optimisations

- Cache réponse synthèse compte 15 min (clé tenant+account+template version)
- Modèle **small** pour classification ; **large** pour synthèses longues
- Tronquer historique conversation assistant (fenêtre tokens)

## Observabilité

- Métrique Prometheus/OpenTelemetry : `ai_tokens_total`, `ai_cost_usd_estimate`
- Alerte si dépassement budget plateforme global 80%

## Budget plateforme

| Phase | Budget indicatif mensuel |
|-------|--------------------------|
| Pilote Kinshasa | Fixe bas + marge 20% |
| Scale | Repricing plans Pro/Enterprise |

## Rapports

- Dashboard admin host : top tenants par coût IA
- Export CSV mensuel pour finance