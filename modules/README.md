# Modularization strategy (Phase 1)

Sarmat CRM uses a **modular monolith**. Bounded contexts are documented and prepared, but **physical .NET projects are not created for every future module** until implementation starts.

## Current approach

| Concern | Strategy |
|---|---|
| Platform foundation (Identity, Tenancy, Permissions, Features) | Lives in layered `src/Sarmat.Crm.*` ABP host solution |
| CRM Core modules (Customers, Leads, Sales…) | Logical folders + contracts inside the monolith when Phase 2 starts |
| Future extraction | Explicit application contracts and domain events; no circular module refs |

## Planned module folders (documentation only until built)

- `Saas/` — subscription lifecycle (partially started via features/enums)
- `Organizations/`
- `Customers/`
- `Leads/`
- `Sales/`
- `Activities/`
- `Communications/`
- `Quotations/`
- `Automation/`
- `Intelligence/`
- `Support/`
- `Analytics/`
- `Billing/`
- `Integrations/`

See `docs/architecture/module-boundaries.md` and `docs/adr/ADR-012-modularization.md`.
