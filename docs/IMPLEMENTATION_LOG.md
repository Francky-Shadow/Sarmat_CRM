# Journal d’implémentation

## 2026-03-16 — Phases 0 & 1

- Inspection environnement : SDK .NET 8/9/10/11 ; Docker installé ; proxy NuGet 407 contourné
- Choix stack : ABP **10.4.1** + .NET **10** (stable en cache local ; 10.7/11 reportés)
- Création solution `abp new Sarmat.Crm -t app -u no-ui -d ef -dbms PostgreSQL`
- Workspace : `D:\Projects\Mine\Sarmat CRM\Sarmat.Crm` (cible `D:\Projects\Sarmat.CRM` absente)
- Documentation complète Phase 0 + ADR-001…015 + `.cursor/rules`
- Permissions CRM, features/quotas, DataScope contrat, seed démo opt-in
- Docker Compose + `.env.example` + GitLab CI
- Migration EF `Initial`
- Tests : Domain/Application/Architecture/EF (isolation multi-tenant) — **tous verts**
- Build — **succès**
- Secret NuGet GitHub du template ABP **supprimé** du `NuGet.Config`
- Aucun frontend métier
