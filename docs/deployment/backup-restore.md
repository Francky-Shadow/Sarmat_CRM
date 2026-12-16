# Sauvegarde et restauration

## PostgreSQL

### Sauvegarde logique (recommandée VPS)

```bash
pg_dump -h localhost -U crm_app -Fc -f crm_backup_$(date +%Y%m%d).dump Crm
```

### Restauration

```bash
pg_restore -h localhost -U crm_app -d Crm --clean --if-exists crm_backup_YYYYMMDD.dump
```

## Fréquence

| Environnement | Rétention |
|---------------|-----------|
| Prod | Quotidien + weekly 4 semaines |
| Staging | Avant chaque release majeure |

## Obets MinIO (planifié)

- Versioning bucket activé
- Réplication cross-region option Enterprise

## Secrets

- Sauvegarder **hors** dump DB : certificats OpenIddict, passphrases dans coffre (pas dans pg_dump).

## Test restore

- Trimestriel : restaurer sur instance staging et exécuter smoke tests.
- Documenter durée RTO/RPO cibles :

| Métrique | Cible initiale |
|----------|----------------|
| RPO | 24 h |
| RTO | 4 h |

## Avant migration

Snapshot obligatoire — `database/migration-strategy.md`.