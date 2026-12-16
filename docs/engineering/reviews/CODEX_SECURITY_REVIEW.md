# Sécurité et isolation • 16 décembre 2026

**Priorité immédiate** — CRM-REV-001 à 005. Aucune fuite inter-tenant constatée. Aucun environnement exposé n’a été testé. Voir les [preuves et critères](CODEX_INITIAL_TECHNICAL_REVIEW.md#14-findings).

## Complément au modèle STRIDE

| Frontière et menace | Observation | Contrôle à démontrer |
|---|---|---|
| Migrateur → Identity, usurpation | Le host désactive les démos dans sa configuration de base. Le migrateur les active dans la sienne. Le contributeur ne vérifie que le booléen. Le seed Identity ordinaire fournit aussi un secret fixe. | Séparer les deux chemins. Tester un host neuf et un tenant neuf sans démos ni secret partagé. Inventorier séparément les installations existantes. |
| Identité → journaux, divulgation | Le host active ShowPII et LogCompleteSecurityArtifact, y compris si DisablePII manque. | Injecter des marqueurs factices et vérifier les sorties, la rétention et les accès aux logs. Aucune conclusion sur le contenu historique. |
| Requête → tenant, élévation | CrmHttpApiHostModule.cs lignes 279–289 authentifie, valide, résout le tenant puis autorise. Le DSF mentionne __tenant. La priorité réelle entre jeton et en-tête reste à tester. | Un jeton A ne doit obtenir aucune donnée B. Vérifier aussi les requêtes sans tenant et la gestion réservée au host. |
| Permission → ligne, altération | La permission Customers.View est déclarée côté tenant. Le service de portée renvoie toujours vrai. | Vérifier séparément le droit fonctionnel et la propriété. Contrôler listes et mutations dans la requête avant pagination. |
| Exploitation → service, divulgation et disponibilité | HealthChecksBuilderExtensions transmet un résultat détaillé. CrmDatabaseCheck.cs ligne 29 y associe une exception. Limitation de débit non démontrée. | Simuler une panne isolée, vérifier une réponse publique minimale et réserver les détails au réseau d’exploitation. |
| CI → dépendances, usurpation | Retrait historique signalé. Aucun motif de PAT GitHub ou ClearTextPassword trouvé dans les NuGet.Config inspectés. | Obtenir l’attestation du titulaire et une analyse de l’historique. L’absence de motif local ne prouve aucune révocation. |

## Identité, secrets et audit

Le host exige les métadonnées HTTPS dans la configuration fournie et attend un certificat hors Development. Une option peut désactiver la protection de transport (lignes 100–104). Refuser ce réglage hors développement. Vérifier le proxy de confiance et le renouvellement du certificat. Avec credentials CORS, valider les origines et sous-domaines réellement configurés. La liste de repli est vide.

Les fichiers de configuration prévoient des chaînes de connexion et des phrases secrètes. Leur provenance et leur éventuel usage réel sont inconnus. Externaliser les valeurs par environnement, prévoir la rotation et tester le déchiffrement avant tout remplacement. Ne pas remplacer une clé de chiffrement à l’aveugle. ChangeIdentityPasswordPolicySettingDefinitionProvider.cs lignes 13–31 assouplit quatre critères de composition. Vérifier longueur, verrouillage, récupération et MFA des administrateurs avant pilote.

UseAuditing est présent. Vérifier la traçabilité des changements de rôles, les accès host et la suppression des champs sensibles. Aucun test de restauration, de rétention ou de conformité juridique n’est attesté.

## Frontières futures

Pour chaque message, établir le tenant avant accès, vérifier le consommateur et dédupliquer par tenant et identifiant. Cloisonner cache, fichiers, exports, recherche vectorielle et métriques. Interdire le contexte global par défaut aux workers. Redis et RabbitMQ sont décrits dans Compose, sans scénario métier exécuté. Aucun appel IA effectué.
