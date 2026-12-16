# DSF — Dossier de spécifications fonctionnelles (aperçu)

**Version :** 0.1 | **Date :** 2026-03-16  
**Périmètre document :** Phase **1** (réel) + **CRM Core planifié** (Phase 2) + aperçu phases 3–5

## 1. Introduction

Sarmat CRM Intelligence est un SaaS CRM API-first. Ce DSF décrit le comportement attendu côté métier et utilisateur, indépendamment de l’implémentation ABP.

## 2. Phase 1 — Plateforme (implémentée)

### 2.1 Authentification

- Utilisateur s’authentifie via **OpenIddict** (flux authorization code pour clients confidents, client credentials pour machines selon configuration).
- Jeton d’accès porte les claims Identity (user id, rôles, tenant si résolu).

### 2.2 Résolution tenant

- Requête HTTP peut inclure en-tête **`__tenant`** (convention ABP) ou sous-domaine (config future).
- Données filtrées par `TenantId` lorsque l’entité est multi-tenant.

### 2.3 Administration plateforme

- Création tenant (host) via module TenantManagement ABP.
- Gestion utilisateurs/rôles par tenant.

**Exigences :** CRM-SAA-001/002, CRM-SEC-001/003.

## 3. Phase 2 — CRM Core (planifié)

### 3.1 Compte (Account)

| Champ (conceptuel) | Obligatoire | Règles |
|--------------------|-------------|--------|
| Raison sociale / nom | Oui | Unique par tenant (nom normalisé) — voir `business-rules.md` BR-CUS-001 |
| Type (Entreprise, Particulier pro) | Oui | |
| Secteur, ville, pays | Non | Pays défaut CD pour onboarding Kinshasa |
| Propriétaire (commercial) | Oui | Utilisateur Identity du tenant |
| Statut (Actif, Archivé) | Oui | Archivage = lecture seule |

**UC :** UC-CUS-001 à UC-CUS-004 (`use-cases.md`).

### 3.2 Contact

| Champ | Obligatoire | Règles |
|-------|-------------|--------|
| Nom, prénom | Oui | |
| Email ou téléphone | Au moins un | BR-CUS-002 |
| Compte parent | Oui | |
| Rôle sur compte | Non | Décideur, Technique, Facturation |

### 3.3 Recherche

- Liste paginée avec filtres propriétaire, statut, texte libre sur nom compte/contact.

## 4. Aperçu Phase 3 — Ventes (planifié)

- Lead → qualification → conversion (compte + contact + opportunité).
- Opportunité : montant, devise, étape, date clôture prévue.

## 5. Aperçu Phase 5 — IA (planifié)

- Assistant en lecture contexte CRM autorisé + documents indexés tenant.
- Refus si quota dépassé (CRM-AI-003).

## 6. Interfaces utilisateur

**Phase 0–2 :** aucune UI métier livrée — consommation via **Swagger** ou client API tiers.

## 7. Documents liés

- `use-cases.md`, `business-rules.md`, `permission-matrix.md`, `requirements-traceability.md`