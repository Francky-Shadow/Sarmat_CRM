# Frontières des modules

## Aujourd’hui (Phase 1) — couche unique `Sarmat.Crm.*`

Tous les packages ABP infra sont référencés depuis les projets template. **Aucun module métier** `Crm.Sales`, etc.

| Module logique | Projets physiques | Dépendances autorisées |
|----------------|-------------------|------------------------|
| **Host** | HttpApi.Host | Application, HttpApi, EF |
| **API** | HttpApi | Application.Contracts |
| **Application** | Application | Domain, Contracts |
| **Domain** | Domain | Domain.Shared |
| **Infrastructure** | EntityFrameworkCore | Domain |

## Cible (Phase 2+) — modules métier

```
modules/
  Sarmat.Crm.Core/           # Comptes, contacts
  Sarmat.Crm.Sales/          # Leads, opportunités
  Sarmat.Crm.Activities/     # Tâches, timeline
  Sarmat.Crm.Intelligence/   # IA, RAG
  Sarmat.Crm.Billing/        # Abonnements, quotas
  Sarmat.Crm.Integration/    # Webhooks, imports
```

### Règles de dépendance (strict)

```mermaid
flowchart TD
  Host --> HttpApi
  HttpApi --> AppContracts[Application.Contracts]
  App --> Domain
  App --> AppContracts
  EF --> Domain
  Sales --> Core
  Activities --> Core
  Intelligence --> Core
  Intelligence --> Sales
  Billing --> Core
  Integration --> AppContracts
```

- **Interdit :** Domain de `Sales` référence directement entités internes de `Billing`.
- **Autorisé :** communication via **événements** (`LeadConvertedEto`) ou interfaces Application.

## Modules ABP intégrés (OSS)

| Module ABP | Rôle | Remplacement commercial |
|------------|------|-------------------------|
| Identity | Users, roles, OUs | Pas Identity Pro |
| TenantManagement | Tenants | Pas Saas module |
| OpenIddict | Tokens | |
| PermissionManagement | ACL | |
| FeatureManagement | Feature flags | |
| AuditLogging | Piste audit | |
| BlobStoring.Database | Blobs en DB Phase 1 | Migrer MinIO Phase 4+ |

## Contexte éditeur host

- `wwwroot/images/logo.leptonxlite` — assets theme **non** = frontend produit CRM.