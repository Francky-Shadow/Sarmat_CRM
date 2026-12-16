# Règles métier

| ID | Domaine | Règle | Phase | Exigence |
|----|---------|-------|-------|----------|
| BR-PLAT-001 | Tenant | Toute entité métier porte un `TenantId` non null sauf données host explicites. | 1+ | CRM-SAA-001 |
| BR-PLAT-002 | Sécurité | Aucune opération métier sans permission nommée `Crm.*`. | 2+ | CRM-SEC-002 |
| BR-CUS-001 | Compte | Nom de compte normalisé (trim, casse) unique par tenant. | 2 | CRM-CUS-001 |
| BR-CUS-002 | Contact | Au moins email **ou** téléphone renseigné. | 2 | CRM-CUS-002 |
| BR-CUS-003 | Compte | Archivage : plus de modification sauf `reactivate` par manager. | 2 | CRM-CUS-001 |
| BR-CUS-004 | Contact | Un contact appartient à un seul compte à la fois (pas de partage inter-comptes). | 2 | CRM-CUS-002 |
| BR-LEAD-001 | Lead | Lead converti ne peut pas être reconverti (statut terminal). | 3 | CRM-LEAD-002 |
| BR-SALES-001 | Opportunité | Montant ≥ 0 ; devise ISO 4217. | 3 | CRM-SALES-002 |
| BR-SALES-002 | Pipeline | Transition d’étape suit l’ordre défini par tenant (pas de saut arrière sans permission). | 3 | CRM-SALES-001 |
| BR-SALES-010 | Compte | Interdiction archiver compte avec opportunités ouvertes. | 3 | CRM-CUS-001 |
| BR-AI-001 | IA | Requête refusée si quota tenant épuisé (HTTP 429 + code métier). | 5 | CRM-AI-003 |
| BR-AI-002 | IA | Données d’un tenant jamais incluses dans le contexte d’un autre. | 5 | CRM-SEC-002 |
| BR-BILL-001 | Billing | Tenant suspendu : lecture seule métier, auth admin toujours possible pour paiement. | 6 | CRM-BILL-004 |

## Règles de validation techniques (transverses)

- Identifiants GUID générés côté serveur pour agrégats racines.
- Horodatage UTC (`CreationTime`, `LastModificationTime` ABP).
- Soft delete **à décider** par agrégat — par défaut **non** pour comptes (archivage préféré).