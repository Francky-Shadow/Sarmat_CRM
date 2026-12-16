# API et contrats • 16 décembre 2026

**Aucun endpoint CRM métier vérifié.** Inventaire statique, sans session HTTP. Le catalogue reste une hypothèse de routage jusqu’à comparaison au document OpenAPI généré.

| Surface | Preuve | Vérification attendue |
|---|---|---|
| Account, Identity, tenants, paramètres, fonctionnalités, permissions | CrmHttpApiModule.cs lignes 14–21 importe les modules HTTP ABP. | Inventorier méthodes, chemins et politiques. Vérifier 401 sans identité sur opération protégée, 403 sans droit, succès autorisé et absence de données croisées. |
| Audit | docs/api/api-catalog.md ligne 15 annonce une API. Aucun module HTTP d’audit explicite dans cette liste. | Confirmer par OpenAPI ou retirer la mention disponible. UseAuditing concerne la collecte. |
| OIDC | CrmHttpApiHostModule.cs lignes 214–221 et OpenIddictDataSeedContributor.cs lignes 63–112. Swagger utilise le code. Crm_App public est configuré sans URL racine dans le fichier de base. | Tester URI, code et PKCE, audience, expiration et renouvellement. Ne pas présumer qu’un grant déclaré est utilisable. |
| Documentation | /swagger/v1/swagger.json déclaré ligne 294, middleware sans garde d’environnement. | Capturer le contrat en Development et vérifier la fermeture hors développement. Le nom v1 ne garantit pas une politique de compatibilité. |
| Santé | /health-status dans HealthChecksBuilderExtensions.cs ligne 19. | Vérifier succès et indisponibilité sans détail sensible. |
| Comptes et contacts | CrmController est une base. Le catalogue planifie Accounts.Archive et les permissions définissent Customers.Delete. | Arbitrer le droit d’archiver, conserver les noms déjà consommés ou prévoir des alias contrôlés. |

Avant phase 2, spécifier les DTO d’entrée sans TenantId imposable, limites de taille, validation, pagination bornée, tri autorisé, erreurs localisables et contrôle de concurrence. Tester la reprise d’une création après perte réseau avec une clé d’idempotence limitée au tenant et à l’opération. Comparer le contrat versionné avant tout changement incompatible.
