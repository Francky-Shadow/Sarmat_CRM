# PostgreSQL et EF Core • 16 décembre 2026

**AC-PLAT-001 reste ouvert.** Inspection statique de src/Sarmat.Crm.EntityFrameworkCore, du migrateur et des tests. Le schéma physique n’a pas été interrogé.

| Objet | Preuve et interprétation |
|---|---|
| Contexte | CrmEntityFrameworkCoreModule.cs lignes 45–62 configure les dépôts par défaut pour toutes les entités et Npgsql. Réserver les écritures métier aux agrégats. |
| Migration | Migrations/20261216105851_Initial.cs contient 40 appels CreateTable pour l’infrastructure. Aucun agrégat client ou vente identifié. |
| Index | Lignes 1044 et 1131–1146, index de recherche des rôles et utilisateurs. Ces index ne démontrent aucune unicité métier par tenant. Ne pas modifier les tables ABP sans vérifier leur contrat. |
| Portée | Catalogue des tenants administré par le host. Les identités peuvent appartenir au host ou à un tenant. CrmDbMigrationService.cs lignes 54–82 exécute le seed host puis change de contexte par tenant. |
| Vérification | SQLite en mémoire ne valide ni les migrations Npgsql, ni les contraintes et plans PostgreSQL. Le conteneur cible pgvector/pgvector:pg16. L’image seule ne prouve pas l’activation d’une extension. |

## Protocole de validation T04

1. Créer une base PostgreSQL jetable vide avec accès limité. Contrôler la cible des deux processus avant toute écriture. Appliquer le migrateur corrigé et vérifier l’historique EF, les tables et le bootstrap.
2. Rejouer le migrateur. Comparer les effectifs et identifiants des tenants, rôles, utilisateurs et clients OIDC. Aucun doublon, aucune réinitialisation implicite.
3. Vérifier les recherches A/B avec identifiants utilisateurs identiques dans deux tenants puis les refus de mise à jour. Vérifier la restauration du contexte après erreur.
4. Avant pilote, restaurer une sauvegarde chiffrée dans une autre base isolée. Mesurer le délai et la perte maximale, contrôler les mêmes effectifs et droits. Ne jamais lancer Down sur les données réelles.

## Conditions pour le premier agrégat

Pour Account et Contact, affecter le tenant depuis le contexte serveur et refuser une valeur nulle dans le domaine et en base. Définir la normalisation et le sort des archives avant un index unique par tenant. Garantir une relation par clé étrangère composite (TenantId, AccountId) vers une clé candidate (TenantId, Id). Tester concurrence, doublon intra-tenant, homonyme inter-tenant et refus de liaison croisée directement en base. Mesurer les plans sur données synthétiques avec tri stable. Aucun changement de schéma proposé pour la phase 1.
