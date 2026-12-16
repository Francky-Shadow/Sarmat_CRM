# Cas d’utilisation

## Légende

- **Acteur :** utilisateur métier ou système
- **État :** Phase 1 = disponible (plateforme) | Planifié

---

## Plateforme (Phase 1)

### UC-PLAT-001 — Authentifier un utilisateur API

| | |
|---|---|
| **Acteur** | Utilisateur, Client OAuth |
| **Précondition** | Utilisateur créé dans tenant |
| **Flux principal** | 1. Client redirige vers authorize endpoint 2. Utilisateur s’authentifie 3. Jeton émis 4. Appels API avec Bearer |
| **Postcondition** | `sub`, rôles, tenant disponibles dans le token |
| **Exigences** | CRM-SEC-001 |

### UC-PLAT-002 — Créer un tenant (host)

| | |
|---|---|
| **Acteur** | Admin host |
| **État** | Phase 1 (ABP TenantManagement) |
| **Exigences** | CRM-SAA-001 |

---

## CRM Core (Planifié — Phase 2)

### UC-CUS-001 — Créer un compte

| | |
|---|---|
| **Acteur** | Commercial |
| **Précondition** | Permission `Crm.Accounts.Create` |
| **Flux** | Saisie fiche → validation BR-CUS-001 → persistance avec `TenantId` |
| **Exigences** | CRM-CUS-001 |

### UC-CUS-002 — Ajouter un contact à un compte

| | |
|---|---|
| **Acteur** | Commercial |
| **Exigences** | CRM-CUS-002, BR-CUS-002 |

### UC-CUS-003 — Archiver un compte

| | |
|---|---|
| **Acteur** | Manager |
| **Règle** | Impossible si opportunités ouvertes (Phase 3 — BR-SALES-010 planifié) |
| **Exigences** | CRM-CUS-001 |

### UC-CUS-004 — Rechercher comptes/contacts

| | |
|---|---|
| **Acteur** | Commercial |
| **Exigences** | CRM-CUS-003 |

---

## Ventes (Planifié — Phase 3)

### UC-LEAD-001 — Enregistrer un lead

**Exigences :** CRM-LEAD-001

### UC-LEAD-002 — Convertir un lead

**Exigences :** CRM-LEAD-002

### UC-SALES-001 — Faire avancer une opportunité

**Exigences :** CRM-SALES-001, CRM-SALES-004

---

## IA (Planifié — Phase 5)

### UC-AI-001 — Demander une synthèse compte

| | |
|---|---|
| **Acteur** | Commercial |
| **Précondition** | Quota IA disponible |
| **Flux** | Client appelle endpoint assistant → agrégation données autorisées → réponse tracée |
| **Exigences** | CRM-AI-002, CRM-AI-003, CRM-AI-004 |

## Diagramme (contexte simplifié)

```mermaid
flowchart LR
  Commercial --> API[API Sarmat.Crm]
  AdminHost --> API
  Integrateur --> API
  API --> Identity[Identity / OpenIddict]
  API --> CRM[(PostgreSQL)]
  API -.-> IA[Module IA Planifié]
```