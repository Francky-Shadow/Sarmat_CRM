# Stratégie de tests

## Pyramide

```text
        / E2E API (peu) \
       / Intégration EF   \
      / Unité Domaine     \
```

## Projets existants (Phase 1)

| Projet | Rôle |
|--------|------|
| `Sarmat.Crm.TestBase` | Fakes sécurité |
| `Sarmat.Crm.Domain.Tests` | Samples |
| `Sarmat.Crm.Application.Tests` | Samples |
| `Sarmat.Crm.EntityFrameworkCore.Tests` | Samples EF |

## Par couche (cible)

| Couche | Focus | Outils |
|--------|-------|--------|
| Domain | Règles BR-*, agrégats | xUnit |
| Application | AppServices, permissions | xUnit + substitute repos |
| EF | Requêtes, filtres tenant | Testcontainers PostgreSQL |
| API | Contrats HTTP | WebApplicationFactory |

## Multi-tenant (priorité Phase 2)

- Fixture : `TenantA`, `TenantB`, utilisateurs distincts
- Prouver qu’un GET account A avec contexte B → 404 ou vide

## IA (Phase 5)

- Mocks `IAICompletionProvider` en unitaires
- Jeux évaluation hors chemin critique CI (nightly)

## CI (planifié)

```text
dotnet restore → build → test → (option) dotnet ef migrations script --idempotent
```

## Couverture

- Pas de seuil % aveugle — exiger tests pour chaque exigence Must livrée (traceability).

ADR-014 — Testing strategy.