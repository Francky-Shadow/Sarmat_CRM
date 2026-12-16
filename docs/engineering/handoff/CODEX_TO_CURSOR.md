# Cursor • Prochaine itération de la phase 1

**Objectif de la première livraison** — Supprimer les comptes prévisibles et les diagnostics sensibles (T01 et T02). Aucune nouvelle API métier. Voir le [backlog](REMEDIATION_BACKLOG.md) et le [verdict](../reviews/CODEX_INITIAL_TECHNICAL_REVIEW.md).

1. Retrouver la copie Git de référence avec le propriétaire. Relever branche, HEAD, changements locaux et tâches actives. Cette revue porte sur une copie sans historique. Comparer les lignes avant modification. Ne pas initialiser un dépôt concurrent.
2. Alerter le titulaire pour T05 par le canal interne approuvé. Ne recopier aucun jeton. Obtenir la décision de bootstrap avant toute modification sensible de données existantes.
3. Écrire les tests de configuration et de journalisation qui reproduisent T01 et T02. Corriger dans deux changements isolés. Vérifier les deux processus Host et DbMigrator séparément. Documenter les variables requises sans valeurs réelles et mettre à jour le démarrage local.
4. Livrer ensuite T03 puis la fixture T04. Traiter T06 dans un changement distinct avant le test complet. Utiliser uniquement PostgreSQL jetable, aucun secret partagé. Ne pas désactiver les filtres pour obtenir un succès.
5. Depuis Sarmat.Crm, lancer dotnet restore Sarmat.Crm.slnx, dotnet build --no-restore et dotnet test --no-build. Reprendre les contrôles de l’[annexe tests](../reviews/CODEX_TEST_REVIEW.md). Traiter T07 et T08 avant un pilote.
6. Déposer dans docs/engineering/handoff/CURSOR_TO_CODEX.md le commit, les fichiers, les tests avant/après, les résultats AC-PLAT, les avertissements, les impacts et le retour arrière. Actualiser le journal, le statut, la traçabilité et les identifiants du backlog. Réserver la clôture à la contre-revue.

Pour chaque P1 restant, consigner risque résiduel, mesure compensatoire, responsable, échéance et décision signée du responsable produit et sécurité. Une dérogation ne remplace pas les tests critiques. Aucun déploiement, changement de compte réel, push ou changement de licence dans cette itération.
