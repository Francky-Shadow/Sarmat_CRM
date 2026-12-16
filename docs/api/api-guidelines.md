# Directives API

## Style

- **REST** JSON sur ASP.NET Core controllers ABP
- Préfixe global : `/api/` (convention ABP AppServices auto API)
- Versioning : header `api-version` ou URL `/api/v2/` quand breaking change (introduire en Phase 2)

## Contrats

- DTOs dans `Application.Contracts`
- `FullAuditedEntityDto` pour entités auditées
- Pagination : `PagedResultDto<T>` avec `SkipCount`, `MaxResultCount` (max 100 par défaut)

## Erreurs

- Format `RemoteServiceErrorResponse` ABP
- Codes métier IA quota : `Crm:AI:QuotaExceeded` → HTTP 429

## Auth

- Bearer JWT OpenIddict
- Résolution tenant : en-tête `__tenant` (nom tenant) selon config ABP

## OpenAPI

- Swagger activé via `AbpSwashbuckleModule`
- Client ID dev : `Crm_Swagger`

## Bonnes pratiques

- Idempotency-Key pour POST critiques (conversion lead — planifié)
- Pas d'exposition champs `NormalizedName` si interne
- Validation serveur **obligatoire** (never trust client)

## ABP OSS

- Pas de génération Angular commercial — consommateurs externes documentés dans `api-catalog.md`