# Développement local

## Prérequis

- .NET SDK (version SDK du repo / `global.json` si présent)
- PostgreSQL 14+ local ou conteneur
- IDE : Visual Studio / Rider / VS Code
- (Optionnel) Docker Desktop pour DbMigrator/host conteneurisés

## Workspace

```text
D:\Projects\Mine\Sarmat CRM\Sarmat.Crm
```

## Base de données

Connection string par défaut (`appsettings.json`) :

```text
Host=localhost;Port=5432;Database=Crm;User ID=root;Password=myPassword;
```

**Recommandé :** surcharger via User Secrets sur `Sarmat.Crm.HttpApi.Host` :

```powershell
cd "D:\Projects\Mine\Sarmat CRM\Sarmat.Crm\src\Sarmat.Crm.HttpApi.Host"
dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5432;Database=Crm;User ID=crm_dev;Password=***;"
```

## Migrations

```powershell
cd "D:\Projects\Mine\Sarmat CRM\Sarmat.Crm\src\Sarmat.Crm.DbMigrator"
dotnet run
```

## Lancer l’API

```powershell
cd "D:\Projects\Mine\Sarmat CRM\Sarmat.Crm\src\Sarmat.Crm.HttpApi.Host"
dotnet run
```

- URL template : `https://localhost:44313`
- Swagger : `/swagger`
- Health : `/health-status`

## Multi-tenant local

- Créer tenant via API/host admin puis envoyer `__tenant: <name>` sur requêtes API.

## Services planifiés (non requis Phase 1)

| Service | Port suggéré |
|---------|--------------|
| Redis | 6379 |
| RabbitMQ | 5672 / UI 15672 |
| MinIO | 9000 |

Compose à versionner (TD-002).

## Fichiers utiles

- `wwwroot/dev-login-helper.js` — aide dev login
- Dockerfiles : `Dockerfile`, `Dockerfile.local` (host et migrator)