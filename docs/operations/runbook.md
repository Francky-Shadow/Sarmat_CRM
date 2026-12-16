# Runbook opérationnel

## Contacts

| Rôle | Action |
|------|--------|
| On-call dev | Incidents P1 API down |
| DBA / ops | PostgreSQL, backups |
| Produit | Communication tenant |

*(Compléter noms / numéros internes.)*

## Vérifications quotidiennes

- [ ] Health endpoint prod
- [ ] Espace disque VPS + PG
- [ ] Dernière sauvegarde réussie
- [ ] Logs erreurs 5xx (Serilog)

## Déploiement standard

1. Annoncer fenêtre si DbMigrator
2. Backup PG
3. Run migrator container/job
4. Deploy nouvelle image host
5. Smoke tests (token + health)
6. Surveiller 30 min

## Rollback application

- Redéployer image **précédente** (tag immuable)
- Migrations : **forward-fix** préféré ; rollback DB seulement si migration isolée non destructive et testé

## Redis / RabbitMQ (quand actifs)

| Service | Symptôme | Action |
|---------|----------|--------|
| Redis down | Latence auth permissions | Mode dégradé cache miss → DB |
| RabbitMQ down | Événements locaux seulement | Redémarrer broker ; rejouer outbox planifié |

## OpenIddict

- Expiration cert : renouveler PFX 30 j avant
- Symptôme `invalid_signature` : vérifier horloge serveur NTP

## URLs dev référence

- Host local : `https://localhost:44313`
- Logs : `Logs/logs.txt` sous répertoire host

## Escalade

Voir `incident-management.md`.