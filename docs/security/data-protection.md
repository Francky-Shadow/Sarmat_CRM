# Protection des données

## Classification

| Niveau | Exemples | Contrôles |
|--------|----------|-----------|
| Public | Docs marketing API | Aucun |
| Interne | Logs techniques sans PII | Accès ops |
| Confidentiel | Email client, téléphone | AuthZ tenant, chiffrement transit TLS |
| Restreint | Tokens, mots de passe | Hash (Identity), secrets vault |

## Transit

- HTTPS obligatoire prod (`RequireHttpsMetadata`)
- HSTS au reverse proxy

## Repos

- PostgreSQL : volume chiffré au niveau disque cloud/VPS (responsabilité ops)
- Mots de passe utilisateurs : hash Identity (pas stockage clair)
- Settings sensibles : `IStringEncryptionService` ABP
- Documents binaires : bucket privé MinIO/S3 (planifié) — pas d’URL publique longue durée

## PII & droits personnes (cible)

| Droit | Implémentation cible |
|-------|---------------------|
| Accès | Export JSON compte/contact par admin tenant |
| Rectification | API update standard |
| Effacement | Anonymisation + archivage légal billing |
| Portabilité | Export CSV/JSON |

## Rétention

- Audit logs : 12–24 mois (à valider légal RDC/UE clients)
- Logs IA : métadonnées 90 jours ; pas de prompt complet en prod sans masquage (CRM-AI-004)

## Configuration dev

`appsettings.json` contient exemples **non production** — utiliser :

- User Secrets (`dotnet user-secrets`)
- Variables d’environnement en Docker/K8s

## ADR

ADR-015 — Data protection approach.