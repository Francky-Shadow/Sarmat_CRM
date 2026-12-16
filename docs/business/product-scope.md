# Périmètre produit

## Dans le périmètre (vision 0–8)

- CRM B2B léger à moyen : comptes, contacts, leads, opportunités, activités
- Multi-tenant SaaS avec API REST/OIDC
- Couche IA assistée (non autonome sans supervision humaine)
- Abonnements et quotas
- Stockage documents liés aux entités CRM
- Déploiement Docker / VPS documenté

## Hors périmètre (explicite)

| Exclusion | Raison |
|-----------|--------|
| Comptabilité générale / paie | Produit séparé ou intégration tierce |
| Marketing automation massif (email millions) | Phase ultérieure ou partenaire |
| Frontend métier officiel Phase 0–2 | API-first ; consommateurs tiers ou phase dédiée |
| Code copy depuis **Sarmat.Nexus.Solution** | Stack et autorisation différentes |
| Produits Sarmat non accessibles (Talentia, Choralia, Insights) | Non disponibles — pas de spec importée |
| Licence **ABP Commercial** par défaut | Stack OSS — modules payants sur décision |

## Périmètre technique Phase 1 (réel)

```
In scope aujourd'hui:
  - Sarmat.Crm.HttpApi.Host (API + auth + Swagger)
  - Identity, TenantManagement, OpenIddict, Audit, Settings, Permissions
  - PostgreSQL via EF Core migrations (DbMigrator)

Out of scope aujourd'hui:
  - Entités DbSet métier dans CrmDbContext
  - Redis, RabbitMQ, MinIO (planifiés)
  - pgvector / module AI
```

## Frontières d’intégration futures

- **Entrantes :** formulaires web, WhatsApp Business API, import CSV
- **Sortantes :** webhooks, export BI, passerelles paiement RDC

## Environnement de travail

- Workspace : `D:\Projects\Mine\Sarmat CRM` (et non `D:\Projects\Sarmat.CRM`)