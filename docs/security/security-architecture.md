# Architecture sécurité

## Couches

```mermaid
flowchart TB
  Client[Client HTTPS] --> TLS[TLS termination]
  TLS --> AuthZ[OpenIddict validation]
  AuthZ --> Tenancy[Multi-tenancy middleware]
  Tenancy --> AuthN[Authorization policies]
  AuthN --> App[AppServices / Controllers]
  App --> Audit[Audit logging]
  App --> DB[(PostgreSQL)]
```

## Authentification (Phase 1)

- **OpenIddict** serveur + validation dans `CrmHttpApiHostModule`
- Audience `Crm` ; client Swagger `Crm_Swagger` (seed)
- Certificats : dev auto / prod `openiddict.pfx` + passphrase config

## Autorisation

- Claims : `sub`, `role`, permissions ABP en claim si activé
- Futur : permissions `Crm.*` via `IPermissionChecker`

## Multi-tenant

- Résolution tenant **avant** logique métier
- Filtres EF globaux sur `IMultiTenant`

## Audit

- Module `AbpAuditLogging` — actions AppService et mutations entités configurées

## Secrets

- `StringEncryption:DefaultPassPhrase` — settings chiffrés ABP
- **Ne pas** réutiliser passphrases dev en prod (TD-001)

## ABP OSS vs Commercial

- Pas de module **Identity Pro** — politiques mot de passe via `ChangeIdentityPasswordPolicySettingDefinitionProvider` existant
- Pas de **SaaS** module pour edition management — contrôles billing planifiés maison

## Références

- `threat-model.md`, `data-protection.md`, `security-checklist.md`
- ADR-005, ADR-015