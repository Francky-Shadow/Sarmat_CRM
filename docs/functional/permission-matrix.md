# Matrice des permissions

Convention : `Crm.<Ressource>.<Action>` enregistrées via `PermissionDefinitionProvider` (à créer avec module métier).

## Phase 1 — Permissions infrastructure (ABP)

Fournies par modules **Identity**, **TenantManagement**, **FeatureManagement**, etc. Exemples :

| Permission (groupe ABP) | Rôle typique |
|-------------------------|--------------|
| `AbpIdentity.Users.*` | Admin tenant |
| `AbpTenantManagement.Tenants.*` | Admin host uniquement |
| `AbpAuditLogging.*` | Admin / conformité |

**CRM métier :** aucune permission `Crm.*` en code aujourd’hui.

## Phase 2+ — Permissions métier (planifié)

| Permission | Description | Admin | Manager | Commercial | Lecture seule |
|------------|-------------|:-----:|:-------:|:----------:|:-------------:|
| `Crm.Accounts.Default` | Voir comptes | ✓ | ✓ | ✓ | ✓ |
| `Crm.Accounts.Create` | Créer | ✓ | ✓ | ✓ | — |
| `Crm.Accounts.Update` | Modifier | ✓ | ✓ | ✓ | — |
| `Crm.Accounts.Archive` | Archiver | ✓ | ✓ | — | — |
| `Crm.Contacts.Default` | Voir contacts | ✓ | ✓ | ✓ | ✓ |
| `Crm.Contacts.Create` | Créer | ✓ | ✓ | ✓ | — |
| `Crm.Contacts.Update` | Modifier | ✓ | ✓ | ✓ | — |
| `Crm.Leads.*` | Leads | ✓ | ✓ | ✓ | partiel |
| `Crm.Opportunities.*` | Opportunités | ✓ | ✓ | ✓ | partiel |
| `Crm.AI.UseAssistant` | Assistant IA | ✓ | ✓ | ✓ | — |
| `Crm.Billing.Manage` | Abonnement tenant | ✓ | — | — | — |

## Règles d’autorisation

1. **Défaut deny** : pas de `[AllowAnonymous]` sur AppServices métier.
2. **Host vs tenant** : opérations host (création tenant) réservées permissions host.
3. **Propriétaire enregistrement** (option Phase 3+) : commercial peut modifier ses comptes ; manager tous — via policy custom.

## Mapping exigences

| Exigence | Permission / mécanisme |
|----------|-------------------------|
| CRM-SEC-002 | Matrice `Crm.*` + policies |
| CRM-SAA-002 | Identity roles |