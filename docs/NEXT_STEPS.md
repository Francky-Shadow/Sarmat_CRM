# Prochaines étapes

**Date :** 2026-03-16

## Immédiat (environnement local)

1. Démarrer **Docker Desktop**.
2. `docker compose -f deploy/docker/docker-compose.yml --env-file .env up -d`
3. `dotnet run --project src/Sarmat.Crm.DbMigrator` (seed `demo-alpha` / `demo-beta`)
4. `dotnet run --project src/Sarmat.Crm.HttpApi.Host`
5. Vérifier Swagger + `/health-status` (depuis le navigateur / session utilisateur — pas via PowerShell localhost si politique Defender)

## Phase 2 — CRM Core (priorité produit)

1. Organizations (Branch, SalesTeam, Territory, targets)
2. CustomerAccount + Contact + tags/notes (Customer 360 API paginée)
3. Leads (cycle de vie, assign, qualify, convert transactionnel)
4. Pipelines + Opportunities
5. Activities / Tasks / Timeline unifiée
6. Import CSV initial
7. Remplacer `NullDataScopeEvaluator` par une implémentation réelle

## Phase 1bis — infra (en parallèle si besoin)

- Câbler Redis cache ABP
- Event bus RabbitMQ + outbox
- Worker host dédié
- `Directory.Packages.props` (CPM)
- Testcontainers PostgreSQL pour tests d’intégration
