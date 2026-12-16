# Registre des vérifications • 16 décembre 2026

Répertoire de travail — D:\Projects\Mine\Sarmat CRM\Sarmat.Crm. Durées indiquées lorsqu’émises par les outils. Aucun démarrage de service ou accès à des données réelles.

| Commande | Résultat |
|---|---|
| git status -sb, git status --short, git log -3 --oneline | Aucun dépôt Git détecté. Branche, commit et modifications locales indéterminables. |
| dotnet --list-sdks et dotnet --version | 9.0.321, 10.0.301, 11.0.101. SDK sélectionné 11.0.101. |
| dotnet restore Sarmat.Crm.slnx -v:q | Premier essai bloqué par le registre Windows. Reprise autorisée avec télémétrie désactivée, succès avec NU1900 pour ConsoleTestApp. |
| dotnet build --no-restore -v:q | Debug, 43,67 s, 0 erreur, 3 avertissements. NU1900 et CS8604 aux lignes 83 et 112 du seed OpenIddict. |
| dotnet test --no-build -v:minimal | Code 0. Application 1 (295 ms), Architecture 2 (1 s), Domain 1 (328 ms), EF 5 (30 s). Total 9 réussis, 0 échec, 0 ignoré. TestBase ne découvre aucun test. |
| dotnet package list --no-restore --include-transitive | Versions résolues consultées. Aucun contrôle exhaustif des licences. |
| Même commande avec --vulnerable puis --outdated | Deux codes 1, proxy HTTP 407 sur l’index NuGet. Rejouer sur un runner autorisé. Aucun diagnostic de sécurité déductible. |
| docker --version puis docker version --format '{{.Server.Version}}' | CLI 29.5.3, canal dockerDesktopLinuxEngine absent. |
| docker compose -f deploy/docker/docker-compose.yml --env-file .env config -q puis ps avec les mêmes options | Configuration valide, code 0. ps échoue faute de moteur. |

## Acceptation de la phase 1

| Critère de docs/testing/acceptance-criteria.md | Preuve |
|---|---|
| AC-PLAT-001 | Non exécuté, PostgreSQL isolé indisponible. |
| AC-PLAT-002 | Sonde non appelée, aucun host isolé lancé. |
| AC-PLAT-003 | Swagger et OAuth non exercés, seed et base non validés. |
| AC-PLAT-004 | Parcours création tenant, utilisateur et connexion non exécuté. |
| AC-PLAT-005 | Confirmé par MultiTenancyConsts.cs ligne 9 et assertion MultiTenancyIsolationTests.cs ligne 32. |

Les quatre critères non exécutés ne sont pas des tests xUnit ignorés. MultiTenancyIsolationTests.cs lignes 40–63 vérifie la visibilité Identity de A, son absence en B et le retour en A. Lignes 87–92, la lecture host utilise une désactivation explicite du filtre dans le test. Elle ne prouve aucun droit HTTP. LayerDependencyTests.cs lignes 17–32 vérifie quelques références interdites. Les tests de noms et de définitions ne vérifient pas l’application des droits.

Rejouer T04 sur PostgreSQL jetable puis les quatre parcours ci-dessus avec comptes fictifs. Ajouter un cas négatif par permission utilisée, vérifier les effets en base et conserver les résultats expurgés. Aucun taux de couverture, essai de charge, test de restauration ou résultat GitLab disponible.
