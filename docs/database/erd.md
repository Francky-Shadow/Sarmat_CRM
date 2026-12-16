# Modèle entité-relation

## Légende

- **Phase 1** : tables présentes via modules ABP / OpenIddict
- **Planifié** : entités CRM métier non migrées

## Phase 1 — Infra (réel)

```mermaid
erDiagram
  AbpTenants ||--o{ AbpTenantConnectionStrings : has
  AbpTenants ||--o{ AbpUsers : scopes
  AbpUsers }o--|| AbpRoles : member
  AbpOpenIddictApplications ||--o{ AbpOpenIddictTokens : issues

  AbpTenants {
    uuid Id PK
    string Name
    string NormalizedName
  }
  AbpUsers {
    uuid Id PK
    uuid TenantId FK
    string UserName
    string Email
  }
```

Tables additionnelles Phase 1 (non détaillées) : `AbpAuditLogs`, `AbpPermissions`, `AbpSettings`, `AbpFeatures`, `AbpBackgroundJobs`, blobs DB.

## Planifié — CRM Core (Phase 2)

```mermaid
erDiagram
  CrmAccounts ||--o{ CrmContacts : contains
  CrmAccounts {
    uuid Id PK
    uuid TenantId FK
    string Name
    string NormalizedName
    int AccountType
    int Status
    uuid OwnerUserId FK
  }
  CrmContacts {
    uuid Id PK
    uuid TenantId FK
    uuid AccountId FK
    string FirstName
    string LastName
    string Email
    string Phone
    int Role
  }
```

## Planifié — Ventes (Phase 3)

```mermaid
erDiagram
  CrmLeads ||--o| CrmAccounts : converts_to
  CrmAccounts ||--o{ CrmOpportunities : has
  CrmPipelineStages ||--o{ CrmOpportunities : stage
  CrmOpportunities {
    uuid Id PK
    uuid TenantId FK
    uuid AccountId FK
    decimal Amount
    string CurrencyCode
    uuid StageId FK
    date ExpectedCloseDate
  }
```

## Planifié — Documents & RAG (Phase 4–5)

- `CrmDocuments` → stockage objet (MinIO) + métadonnées SQL
- `CrmDocumentChunks` + colonne `embedding vector(1536)` PostgreSQL pgvector

## Planifié — Billing (Phase 6)

- `CrmSubscriptionPlans`, `CrmTenantSubscriptions`, `CrmUsageQuotas`

## DbContext actuel

`CrmDbContext` — section « Add DbSet » **vide** pour métier ; commentaires template Identity Pro/Saas à ignorer (OSS).