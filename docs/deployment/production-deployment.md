# Déploiement production

**Stratégie initiale :** VPS unique (ADR-013)

## Architecture cible

```text
Internet → Nginx/Caddy (TLS) → Kestrel :443/internal
                → PostgreSQL (même VPS ou managé)
                → (futur) Redis, RabbitMQ, MinIO
```

## Artefacts

| Composant | Image / binaire |
|-----------|-----------------|
| API | `Sarmat.Crm.HttpApi.Host` Dockerfile |
| Migrations | `Sarmat.Crm.DbMigrator` **job avant** trafic |

## Variables d’environnement (exemples)

| Clé | Description |
|-----|-------------|
| `ConnectionStrings__Default` | Chaîne PostgreSQL prod |
| `AuthServer__Authority` | URL publique HTTPS |
| `AuthServer__CertificatePassPhrase` | PFX OpenIddict |
| `App__SelfUrl` | URL publique app |
| `StringEncryption__DefaultPassPhrase` | Fort, unique prod |

## OpenIddict production

- `openiddict.pfx` monté en secret (non dans image Git)
- `IsDevelopment() == false` → certificat production dans `CrmHttpApiHostModule`

## Checklist déploiement

1. Sauvegarde PG (`backup-restore.md`)
2. Run DbMigrator
3. Deploy host rolling (un instance si VPS simple)
4. Smoke : health, token, création tenant test
5. Désactiver ou restreindre Swagger si politique sécurité l’exige

## Scale (Phase 8)

- Plusieurs instances host derrière LB **sticky tenant optionnel**
- Redis cache données permission
- RabbitMQ bus

## Hors scope Phase 1

- Kubernetes obligatoire — option future