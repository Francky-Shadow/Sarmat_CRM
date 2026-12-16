# Stratégie de migrations

## Outil

- **EF Core Migrations** via projet `Sarmat.Crm.EntityFrameworkCore`
- Application : **`Sarmat.Crm.DbMigrator`** (console hostée ou conteneur)

## Workflow développeur

1. Modifier entités / `OnModelCreating` / `Configure*`
2. `dotnet ef migrations add <Name> --project src/Sarmat.Crm.EntityFrameworkCore`
3. Revoir SQL généré (indexes `TenantId`, contraintes uniques)
4. Exécuter DbMigrator localement contre PostgreSQL dev
5. Commit migration + snapshot ensemble

## Environnements

| Env | Applicateur | Note |
|-----|-------------|------|
| Local | DbMigrator ou `dotnet run` migrator | DB `Crm` sur localhost:5432 |
| Staging / Prod | Conteneur DbMigrator **avant** roll host | Job unique, pas au request path |

## Règles

- **Pas** de `EnsureCreated()` en production.
- Migrations **idempotentes** ; pas de données seed sensibles en prod (sauf OpenIddict clients configurés).
- Longues migrations : script SQL revue + fenêtre maintenance.
- Rollback : préférer **forward-fix** migration ; downgrade rare.

## Multi-tenant

- Schéma unique partagé — pas de migration par tenant en Phase 1–3.
- Si `TenantConnectionString` utilisé plus tard : migrator ABP multi-DB selon doc Volo.

## Modules futurs

- `ConfigureCrmCore(builder)` dans module EF — garder fichiers migration lisibles.
- Séparer migrations lourdes (pgvector) avec `CREATE EXTENSION IF NOT EXISTS vector`.

## Sauvegarde avant prod

Voir `deployment/backup-restore.md` — snapshot PG obligatoire avant DbMigrator prod.