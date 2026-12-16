# Traçabilité des exigences

| Exigence | Document fonctionnel | Architecture / ADR | Implémentation | Tests | État |
|----------|---------------------|-------------------|----------------|-------|------|
| CRM-SAA-001 | dsf.md §2.2 | multi-tenancy.md, ADR-003 | `MultiTenancyConsts`, `AbpAspNetCoreMultiTenancyModule` | À ajouter | **Phase 1** |
| CRM-SAA-002 | dsf.md §2.3 | module-boundaries.md | ABP Identity | Sample tests | **Phase 1** |
| CRM-SAA-003 | dsf.md §6 | api-guidelines.md | Swagger `AbpSwashbuckleModule` | Manuel Swagger | **Phase 1** |
| CRM-SAA-004 | feature-matrix | ADR-009 | — | — | **Planifié** |
| CRM-SAA-005 | business-model | ADR-009 | — | — | **Planifié** |
| CRM-SEC-001 | UC-PLAT-001 | security-architecture.md, ADR-005 | OpenIddict | À ajouter | **Phase 1** |
| CRM-SEC-002 | permission-matrix | ADR-005 | Infra only | — | Partiel |
| CRM-SEC-003 | — | security-architecture.md | Audit Logging module | — | **Phase 1** |
| CRM-SEC-004 | — | data-protection.md, ADR-015 | String encryption config | — | Partiel |
| CRM-SEC-005 | — | threat-model.md | Docs | — | **Phase 0** |
| CRM-CUS-001 | UC-CUS-001, BR-CUS-001 | erd.md | — | — | **Planifié** |
| CRM-CUS-002 | UC-CUS-002 | erd.md | — | — | **Planifié** |
| CRM-CUS-003 | UC-CUS-004 | — | — | — | **Planifié** |
| CRM-LEAD-001..004 | use-cases | erd.md | — | — | **Planifié** |
| CRM-SALES-001..004 | use-cases, BR-SALES | erd.md, ADR-011 | — | — | **Planifié** |
| CRM-AI-001..005 | UC-AI-001 | ai-architecture.md, ADR-007/008 | — | ai-evaluation.md | **Planifié** |
| CRM-BILL-001..004 | feature-matrix | ADR-009/011 | — | — | **Planifié** |

## Mise à jour

À chaque merge livrant une exigence : compléter colonne **Implémentation** (classe/projet) et **Tests**, et `IMPLEMENTATION_LOG.md`.