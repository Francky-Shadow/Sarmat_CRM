# Diagramme conteneurs (C4 — Niveau 2)

**État Phase 1** : conteneurs en traits pleins ; planifiés en pointillés conceptuels dans la description.

```mermaid
flowchart TB
  subgraph clients [Clients]
    Swagger[Swagger UI]
    ExtApp[Apps tierces OAuth]
  end

  subgraph vps [Déploiement VPS / Docker]
    Host[Sarmat.Crm.HttpApi.Host\nASP.NET Core + ABP + OpenIddict]
    Migrator[Sarmat.Crm.DbMigrator]
  end

  subgraph data [Données]
    PG[(PostgreSQL\ncrm + modules ABP)]
    Redis[(Redis — planifié)]
    MQ[RabbitMQ — planifié]
    Obj[MinIO/S3 — planifié]
  end

  Swagger --> Host
  ExtApp --> Host
  Host --> PG
  Migrator --> PG
  Host -.-> Redis
  Host -.-> MQ
  Host -.-> Obj
```

## Responsabilités

| Conteneur | Responsabilité |
|-----------|----------------|
| **HttpApi.Host** | HTTP, auth OIDC, multi-tenancy middleware, controllers, Swagger, pages Account |
| **DbMigrator** | Appliquer migrations EF au démarrage déploiement |
| **PostgreSQL** | Persistance relationnelle ; extensions `vector` futures |
| **Redis** | Cache permissions/settings, verrous distribués (planifié) |
| **RabbitMQ** | Événements intégration entre modules / externes (planifié) |
| **MinIO/S3** | Binaires documents CRM (planifié, ADR-010) |

## Communication

- Synchrone : REST/JSON uniquement Phase 1–2.
- Asynchrone : `LocalEventBus` ABP aujourd’hui ; `RabbitMQ` pour scale (ADR-006).

## Note ABP OSS

Pas de conteneur **SaaS Edition** séparé Volo : billing maison planifié module `Crm.Billing`.