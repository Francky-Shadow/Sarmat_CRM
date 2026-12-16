# Feuille de route produit (Phases 0–8)

**Date :** 2026-03-16  
**Légende :** ✅ Livré / en place | 📋 Planifié | 🔄 En cours

| Phase | Nom | Objectif | État |
|-------|-----|----------|------|
| **0** | Fondations & gouvernance | Architecture, docs, ADR, règles IA, traçabilité exigences | 🔄 Documentation baseline |
| **1** | Plateforme ABP | Host API, OpenIddict, Identity, Tenants, EF PostgreSQL, DbMigrator, health | ✅ Gabarit solution |
| **2** | CRM Core | Comptes, contacts, recherche, permissions métier de base | 📋 Planifié |
| **3** | Pipeline ventes | Leads, opportunités, étapes, conversion | 📋 Planifié |
| **4** | Activités & collaboration | Tâches, rendez-vous, timeline, notifications | 📋 Planifié |
| **5** | Intelligence | Abstraction fournisseur IA, RAG/pgvector, assistant, quotas | 📋 Planifié |
| **6** | Monétisation | Plans, abonnements, facturation, multi-devise, suspension tenant | 📋 Planifié |
| **7** | Écosystème | Webhooks, intégrations tierces, SDK clients, partenaires | 📋 Planifié |
| **8** | Scale & résilience | Redis, RabbitMQ, observabilité, HA, optimisation coûts | 📋 Planifié |

## Jalons par phase (extrait)

### Phase 0
- [x] Structure `docs/` complète
- [x] 15 ADR + index
- [x] `AGENTS.md` + règles Cursor projet

### Phase 1 (déjà en code)
- [x] Multi-tenancy activée
- [x] `CrmDbContext` modules infra
- [ ] Compose local documenté et versionné (suite Phase 0/1bis)

### Phase 2 (prochaine)
- Module `Crm.Core`, API Accounts/Contacts, ERD métier, tests tenant

### Phases 5–6 (IA + billing)
- Voir exigences `CRM-AI-*`, `CRM-BILL-*` et ADR 007–009, 011

## Principes de priorisation

1. **Sécurité & tenant** avant features IA.
2. **API stable** avant tout frontend métier.
3. **Valeur Kinshasa** : francisation, devises locales, partenaires paiement.

## Hors roadmap immédiate

- Réécriture Nexus
- Modules ABP Commercial payants (SaaS edition) sans décision budget