# Glossaire

| Terme | Définition |
|-------|------------|
| **Tenant** | Organisation cliente isolée dans le SaaS (locataire). Identifié par `TenantId` en base partagée. |
| **Host** | Contexte administrateur plateforme (gestion des tenants), sans tenant courant ou tenant « null ». |
| **Compte (Account)** | Entité représentant une organisation ou un client pro — agrégat métier **Planifié** Phase 2. |
| **Contact** | Personne liée à un compte — **Planifié** Phase 2. |
| **Lead** | Prospect non encore qualifié — **Planifié** Phase 3. |
| **Opportunité** | Affaire en cours dans le pipeline — **Planifié** Phase 3. |
| **Pipeline** | Enchaînement d’étapes de vente configurables — **Planifié** Phase 3. |
| **DSF** | Dossier de Spécifications Fonctionnelles — voir `functional/dsf.md`. |
| **DST** | Dossier de Spécifications Techniques — voir `architecture/dst.md`. |
| **ABP OSS** | ABP Framework open source (sans modules Commercial Volo). |
| **OpenIddict** | Serveur/client OAuth2/OIDC intégré à l’application. |
| **RAG** | Retrieval-Augmented Generation — recherche documentaire + LLM — **Planifié** Phase 5. |
| **Quota IA** | Limite tokens/requêtes par tenant — **Planifié** CRM-AI-003. |
| **Monolithe modulaire** | Un processus déployable, plusieurs modules/bounded contexts dans la solution. |
| **IMultiTenant** | Interface ABP marquant une entité scoping par tenant. |

## Sigles exigences

| Préfixe | Domaine |
|---------|---------|
| CRM-SAA | SaaS / plateforme |
| CRM-SEC | Sécurité |
| CRM-CUS | Comptes & contacts |
| CRM-LEAD | Leads |
| CRM-SALES | Ventes |
| CRM-AI | Intelligence artificielle |
| CRM-BILL | Facturation |