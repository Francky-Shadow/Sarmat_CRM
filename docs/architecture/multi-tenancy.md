# Multi-tenancy

## Stratégie retenue

| Aspect | Choix | ADR |
|--------|-------|-----|
| Modèle | **Base partagée**, colonne `TenantId` | ADR-003 |
| Résolution | En-tête / domaine (ABP standard) | |
| Données host | `TenantId = null` pour admin plateforme | |
| Évolution | DB par tenant possible plus tard (connection strings ABP) | Option |

## Implémentation Phase 1

- `MultiTenancyConsts.IsEnabled = true` dans `Sarmat.Crm.Domain.Shared`.
- `AbpAspNetCoreMultiTenancyModule` dans le host.
- `CrmDbContext` implémente `ITenantManagementDbContext` — tables `AbpTenants`, etc.

## Règles pour entités métier (Phase 2+)

```csharp
// Pattern attendu (illustratif — non présent en code métier aujourd'hui)
public class Account : AggregateRoot<Guid>, IMultiTenant
{
    public Guid? TenantId { get; protected set; }
}
```

- Activer **filtre global** multi-tenant EF pour toutes entités `IMultiTenant`.
- Index composés `(TenantId, BusinessKey)` pour unicité métier.

## Isolation et tests

- Tests d’intégration : créer tenant A/B, prouver qu’une requête tenant A ne lit pas B (TD-008).
- Pas de cache distribué sans **préfixe tenant** dans clés Redis (planifié).

## Sécurité

- Ne jamais faire confiance au `TenantId` envoyé par le client — dérivé du résolveur ABP + token.
- Background jobs : définir `ICurrentTenant` dans scope job.

## Limites actuelles

- Pas de stratégie shard géographique — Kinshasa/UE même DB tant que latence acceptable.
- Quotas par plan (CRM-SAA-004) non appliqués — module Billing planifié.