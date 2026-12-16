# Critères d’acceptation

## Phase 1 — Plateforme (acceptation actuelle)

| ID | Critère | Vérification |
|----|---------|--------------|
| AC-PLAT-001 | DbMigrator applique migrations sans erreur sur PG vide | Exécution manuelle / CI |
| AC-PLAT-002 | Health check retourne succès | GET `/health-status` |
| AC-PLAT-003 | Swagger charge et authorize OAuth fonctionne | Manuel |
| AC-PLAT-004 | Création tenant + utilisateur + login token | Script Postman |
| AC-PLAT-005 | `MultiTenancyConsts.IsEnabled` true | Revue code |

## Phase 2 — CRM Core (planifié)

| ID | Critère | Exigence |
|----|---------|----------|
| AC-CUS-001 | Créer compte avec nom unique tenant | CRM-CUS-001, BR-CUS-001 |
| AC-CUS-002 | Rejeter contact sans email ni téléphone | BR-CUS-002 |
| AC-CUS-003 | Utilisateur sans permission ne crée pas compte | CRM-SEC-002 |
| AC-CUS-004 | Tenant B ne lit pas compte tenant A | CRM-SAA-001 |

## Phase 3 — Ventes (planifié)

| ID | Critère | Exigence |
|----|---------|----------|
| AC-SALES-001 | Conversion lead crée compte + opportunité | CRM-LEAD-002 |
| AC-SALES-002 | Historique changement étape visible | CRM-SALES-004 |

## Phase 5 — IA (planifié)

| ID | Critère | Exigence |
|----|---------|----------|
| AC-AI-001 | Quota dépassé → 429 | CRM-AI-003 |
| AC-AI-002 | Template versionné utilisé | CRM-AI-004 |

## Phase 6 — Billing (planifié)

| ID | Critère | Exigence |
|----|---------|----------|
| AC-BILL-001 | Tenant impayé → écriture métier bloquée | CRM-BILL-004 |

## Definition of Done (transverse)

- Code revu + migrations + tests + docs traceability + pas de secret commité.