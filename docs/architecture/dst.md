# DST — Dossier de spécifications techniques

**Produit :** Sarmat CRM Intelligence  
**Style :** Monolithe modulaire, DDD, API-first  
**Date :** 2026-03-16

## 1. Objectifs techniques

- Une base de code déployable en **un artefact** (HttpApi.Host) avec **modules** à frontières claires.
- **PostgreSQL** comme SGBD unique Phase 1–6 (extensions pgvector Phase 5).
- **ABP Framework OSS** pour Identity, Tenancy, Permissions, UoW, EF.
- **OpenIddict** embarqué — pas de Keycloak obligatoire en Phase 1.
- Préparer **événements** (local puis RabbitMQ) sans microservices prématurés.

## 2. Stack

| Couche | Technologie | État |
|--------|-------------|------|
| Runtime | .NET (version du template solution) | Phase 1 |
| Framework | ABP OSS | Phase 1 |
| ORM | EF Core | Phase 1 |
| DB | PostgreSQL | Phase 1 |
| Auth | OpenIddict | Phase 1 |
| Cache | Redis + `IDistributedCache` | Planifié |
| Bus | RabbitMQ / `IDistributedEventBus` | Planifié |
| Objets | MinIO ou S3-compatible | Planifié |
| Conteneurs | Docker (host, migrator) | Partiel |
| IA | Abstraction + fournisseurs HTTP | Planifié |

## 3. Structure solution actuelle

Projets sous `src/` :

- **Domain.Shared** — constantes, enums, localisation
- **Domain** — agrégats (vide métier), seed OpenIddict
- **Application.Contracts** — DTOs, interfaces AppServices
- **Application** — orchestration (vide métier)
- **EntityFrameworkCore** — `CrmDbContext`, mappings
- **HttpApi** — controllers
- **HttpApi.Host** — pipeline ASP.NET, auth, Swagger, theme LeptonX Lite minimal
- **DbMigrator** — migrations

## 4. Modèle de déploiement cible

- **Phase 1–6 :** VPS unique (ADR-013) : reverse proxy TLS → Kestrel → PostgreSQL.
- **Phase 8+ :** séparation read replicas, Redis cluster, workers bus optionnels.

## 5. Qualité

- Tests : xUnit projets template — stratégie dans `testing/test-strategy.md`.
- Observabilité : Serilog fichier/console ; OpenTelemetry planifié.

## 6. Décisions d’architecture

Voir `docs/adr/README.md` (ADR-001 à ADR-015).

## 7. Workspace

Chemin physique : `D:\Projects\Mine\Sarmat CRM\Sarmat.Crm` — voir `AGENTS.md` pour le choix vs `D:\Projects\Sarmat.CRM`.