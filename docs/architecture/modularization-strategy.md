# Stratégie de modularisation

## Pourquoi modulariser dans un monolithe

- Limiter le **big ball of mud** avant que CRM, IA et Billing coexistent.
- Permettre extraction future d’un service (ex. `Intelligence`) sans réécriture totale.
- Aligner équipes sur **bounded contexts** DDD.

## Phasage

| Étape | Action | Phase produit |
|-------|--------|---------------|
| 1 | Garder template plat `Sarmat.Crm.*` | 1 ✅ |
| 2 | Extraire `Sarmat.Crm.Core` (nouveaux projets ou dossier `modules/`) | 2 |
| 3 | Ajouter `Sales`, `Activities` avec dépendance Core uniquement | 3–4 |
| 4 | `Intelligence` derrière interfaces dans Contracts | 5 |
| 5 | `Billing` + feature flags quotas | 6 |

## Template module ABP (cible)

Chaque module métier :

```
Sarmat.Crm.<Module>.Domain.Shared
Sarmat.Crm.<Module>.Domain
Sarmat.Crm.<Module>.Application.Contracts
Sarmat.Crm.<Module>.Application
Sarmat.Crm.<Module>.EntityFrameworkCore  # ou mappings dans DbContext principal au début
```

**Approche pragmatique Phase 2 :** un seul `CrmDbContext` avec `ConfigureCrmCore()` extension — scinder DbContext seulement si migrations trop lourdes.

## Intégration au host

```csharp
[DependsOn(typeof(CrmCoreApplicationModule), typeof(CrmCoreEntityFrameworkCoreModule))]
public class CrmHttpApiHostModule : AbpModule { }
```

## Feature flags

- Utiliser `IFeatureChecker` ABP pour activer IA/Billing par tenant (planifié).

## Critères d’extraction microservice (plus tard)

- Scale indépendant prouvé (CPU IA >> API CRM)
- Équipe dédiée + contrat API versionné
- Sinon **rester monolithe modulaire** (ADR-001)

## Référence

ADR-012 — Modularization strategy.