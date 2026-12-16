# Dictionnaire de données

## Tables ABP Phase 1 (extraits)

| Table | Colonne | Type | Description |
|-------|---------|------|-------------|
| `AbpTenants` | `Id` | uuid | PK tenant |
| | `Name` | varchar | Nom affiché |
| | `NormalizedName` | varchar | Recherche |
| | `EntityVersion` | int | Concurrence optimiste |
| `AbpUsers` | `TenantId` | uuid? | Null = host |
| | `UserName` | varchar | Unique par tenant |
| | `Email` | varchar | |
| `AbpRoles` | `TenantId` | uuid? | |
| `AbpOpenIddictApplications` | `ClientId` | varchar | ex. `Crm_Swagger` |

Préfixe tables ABP : selon configuration `Abp*` par défaut du template.

## Entités planifiées — `CrmAccounts` (Phase 2)

| Colonne | Type | Contraintes | Description |
|---------|------|-------------|-------------|
| `Id` | uuid | PK | |
| `TenantId` | uuid | NOT NULL, index | Isolation |
| `Name` | varchar(256) | NOT NULL | Raison sociale |
| `NormalizedName` | varchar(256) | UNIQUE (TenantId, NormalizedName) | BR-CUS-001 |
| `AccountType` | smallint | | 0=Entreprise, 1=ParticulierPro |
| `Industry` | varchar(128) | nullable | |
| `City` | varchar(128) | nullable | |
| `CountryCode` | char(2) | default `CD` | ISO 3166-1 |
| `OwnerUserId` | uuid | FK → AbpUsers | |
| `Status` | smallint | | 0=Actif, 1=Archivé |
| `CreationTime` | timestamptz | | ABP audit |
| `CreatorId` | uuid? | | |
| `LastModificationTime` | timestamptz? | | |
| `LastModifierId` | uuid? | | |

## Entités planifiées — `CrmContacts` (Phase 2)

| Colonne | Type | Contraintes |
|---------|------|-------------|
| `Id` | uuid | PK |
| `TenantId` | uuid | NOT NULL |
| `AccountId` | uuid | FK CrmAccounts |
| `FirstName`, `LastName` | varchar(128) | NOT NULL |
| `Email` | varchar(256) | nullable |
| `Phone` | varchar(32) | nullable |
| `ContactRole` | smallint | nullable |

Check applicatif : `Email IS NOT NULL OR Phone IS NOT NULL` (BR-CUS-002).

## Entités planifiées — `CrmOpportunities` (Phase 3)

| Colonne | Type | Note |
|---------|------|------|
| `Amount` | numeric(18,2) | |
| `CurrencyCode` | char(3) | ISO 4217 |
| `Probability` | int | 0–100 |
| `StageId` | uuid | FK pipeline tenant |

## Extensions PostgreSQL planifiées

| Extension | Usage |
|-----------|-------|
| `pgvector` | Embeddings RAG |
| `pg_trgm` | Recherche fuzzy noms |

## Localisation données

Hébergement initial VPS — région à définir (latence Kinshasa) ; documenter dans runbook quand choisi.