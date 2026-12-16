# Exigences métier

**Référent :** exigences stables `CRM-<domaine>-<numéro>`  
**Légende état :** **Phase 1** = plateforme existante | **Planifié** = non implémenté

---

## SaaS & plateforme (`CRM-SAA`)

| ID | Énoncé | Priorité | État |
|----|--------|----------|------|
| CRM-SAA-001 | Le système doit supporter plusieurs organisations clientes (tenants) isolées logiquement. | Must | **Phase 1** (`MultiTenancyConsts.IsEnabled`) |
| CRM-SAA-002 | Chaque tenant dispose d’utilisateurs, rôles et permissions gérés par la plateforme. | Must | **Phase 1** (ABP Identity) |
| CRM-SAA-003 | L’API doit être consommable sans UI métier intégrée (contrats REST documentés). | Must | **Phase 1** (Swagger) |
| CRM-SAA-004 | Abonnements par plan (Starter/Pro/Enterprise) avec quotas configurables. | Should | **Planifié** (Phase 6) |
| CRM-SAA-005 | Facturation récurrente et limites d’usage (utilisateurs, stockage, tokens IA). | Should | **Planifié** (Phase 6) |

---

## Sécurité & conformité (`CRM-SEC`)

| ID | Énoncé | Priorité | État |
|----|--------|----------|------|
| CRM-SEC-001 | Authentification OAuth2/OIDC pour clients API et utilisateurs. | Must | **Phase 1** (OpenIddict) |
| CRM-SEC-002 | Autorisation fine par permission sur chaque opération métier. | Must | **Phase 1** (infra) ; métier **Planifié** |
| CRM-SEC-003 | Journal d’audit des actions sensibles. | Must | **Phase 1** (Audit Logging ABP) |
| CRM-SEC-004 | Chiffrement des secrets et données sensibles au repos (config + champs PII). | Must | Partiel **Phase 1** ; renforcement **Planifié** |
| CRM-SEC-005 | Modèle de menaces documenté et revu à chaque phase majeure. | Should | **Phase 0** (doc STRIDE) |

---

## Clients & comptes (`CRM-CUS`)

| ID | Énoncé | Priorité | État |
|----|--------|----------|------|
| CRM-CUS-001 | Créer, lire, mettre à jour, archiver un **compte** (entreprise ou particulier pro). | Must | **Planifié** (Phase 2) |
| CRM-CUS-002 | Associer plusieurs **contacts** à un compte avec rôles (décideur, facturation). | Must | **Planifié** (Phase 2) |
| CRM-CUS-003 | Recherche full-text et filtres (secteur, ville, propriétaire). | Should | **Planifié** (Phase 2–3) |
| CRM-CUS-004 | Segmentation et tags multi-tenant. | Could | **Planifié** (Phase 3) |
| CRM-CUS-005 | Déduplication suggérée (règles + IA assistée). | Could | **Planifié** (Phase 5) |

---

## Prospection & leads (`CRM-LEAD`)

| ID | Énoncé | Priorité | État |
|----|--------|----------|------|
| CRM-LEAD-001 | Capturer un lead (source, campagne, score initial). | Must | **Planifié** (Phase 3) |
| CRM-LEAD-002 | Convertir lead qualifié en compte/contact + opportunité. | Must | **Planifié** (Phase 3) |
| CRM-LEAD-003 | Attribution automatique ou manuelle à un commercial. | Should | **Planifié** (Phase 3) |
| CRM-LEAD-004 | SLA de traitement et alertes retard. | Could | **Planifié** (Phase 4) |

---

## Ventes & pipeline (`CRM-SALES`)

| ID | Énoncé | Priorité | État |
|----|--------|----------|------|
| CRM-SALES-001 | Gérer opportunités avec étapes de pipeline configurables par tenant. | Must | **Planifié** (Phase 3) |
| CRM-SALES-002 | Montants, devises et probabilité par opportunité. | Must | **Planifié** (Phase 3 + multi-devise Phase 6) |
| CRM-SALES-003 | Prévisions pondérées par commercial et équipe. | Should | **Planifié** (Phase 4) |
| CRM-SALES-004 | Historique des changements d’étape (audit métier). | Must | **Planifié** (Phase 3) |

---

## Intelligence artificielle (`CRM-AI`)

| ID | Énoncé | Priorité | État |
|----|--------|----------|------|
| CRM-AI-001 | Fournisseur IA interchangeable via couche d’abstraction. | Must | **Planifié** (Phase 5) |
| CRM-AI-002 | Assistant contextuel sur fiche compte/opportunité (RAG documents + CRM). | Should | **Planifié** (Phase 5) |
| CRM-AI-003 | Quotas tokens/coût par tenant et par plan. | Must | **Planifié** (Phase 5–6) |
| CRM-AI-004 | Journalisation des prompts/réponses pour audit (sans données sensibles en clair). | Must | **Planifié** (Phase 5) |
| CRM-AI-005 | Évaluation qualité (jeux de tests, régression). | Should | **Planifié** (Phase 5) |

---

## Facturation & monétisation (`CRM-BILL`)

| ID | Énoncé | Priorité | État |
|----|--------|----------|------|
| CRM-BILL-001 | Plans tarifaires alignés matrice fonctionnelle. | Must | **Planifié** (Phase 6) |
| CRM-BILL-002 | Intégration passerelle paiement (mobile money / carte — marché RDC). | Should | **Planifié** (Phase 6–7) |
| CRM-BILL-003 | Factures PDF et historique paiements. | Should | **Planifié** (Phase 6) |
| CRM-BILL-004 | Suspension tenant en cas d’impayé (soft lock). | Must | **Planifié** (Phase 6) |