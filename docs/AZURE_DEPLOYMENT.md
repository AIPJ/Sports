# Azure Deployment Guide — Sports Community Platform

## Architecture

```mermaid
flowchart TB
    subgraph clients [Clients]
        Web[React Web App]
        Android[Android App]
        iOS[iOS App]
    end

    subgraph azure [Azure]
        AppService[Azure App Service<br/>SportsCommunity.API]
        KeyVault[Azure Key Vault]
        AppInsights[Application Insights]
        ACR[Azure Container Registry]
        Blob[Azure Blob Storage]
        PG[(Azure Database for PostgreSQL)]
    end

    Razorpay[Razorpay API]

    Web --> AppService
    Android --> AppService
    iOS --> AppService
    AppService --> KeyVault
    AppService --> AppInsights
    AppService --> PG
    AppService --> Blob
    AppService --> Razorpay
    ACR --> AppService
```

## 1. Azure App Service

- **Plan**: Premium v3 (P1v3+) for production
- **Runtime**: Linux container or .NET 8/10
- **Settings**:
  - `ASPNETCORE_ENVIRONMENT=Production`
  - `WEBSITES_PORT=8080`
  - Enable **HTTPS Only**
  - Enable **Always On**
  - Configure health check: `/health`

## 2. Azure PostgreSQL

```bash
az postgres flexible-server create \
  --resource-group sportscommunity-rg \
  --name sportscommunity-db \
  --location centralindia \
  --admin-user pgadmin \
  --sku-name Standard_B2s \
  --tier Burstable \
  --storage-size 32 \
  --version 16
```

Connection string (store in Key Vault):

```
Host=sportscommunity-db.postgres.database.azure.com;Database=sportscommunity;Username=pgadmin;Password=<secret>;SSL Mode=Require
```

**Indexes** are created via EF migrations on: `users.email`, `communities.city`, `games.game_date`, `bookings.user_id`, `waitlists.game_id`.

## 3. Azure Blob Storage

Use for community logos and media:

```json
"AzureStorage": {
  "ConnectionString": "@Microsoft.KeyVault(SecretUri=...)",
  "ContainerName": "community-assets"
}
```

## 4. Azure Key Vault Integration

Store secrets:
- `ConnectionStrings--DefaultConnection`
- `Jwt--Secret`
- `Razorpay--KeyId`
- `Razorpay--KeySecret`

Enable **Managed Identity** on App Service and grant Key Vault `Get` permission.

```bash
az webapp identity assign --name sportscommunity-api --resource-group sportscommunity-rg
az keyvault set-policy --name sportscommunity-kv --object-id <principal-id> --secret-permissions get list
```

## 5. Application Insights

```bash
az monitor app-insights component create \
  --app sportscommunity-insights \
  --location centralindia \
  --resource-group sportscommunity-rg
```

Add to App Service configuration:

```
APPLICATIONINSIGHTS_CONNECTION_STRING=<connection-string>
```

Serilog can forward to Application Insights via `Serilog.Sinks.ApplicationInsights` (add when deploying).

## 6. Local Docker

```bash
docker compose up --build
```

API: http://localhost:5000  
Swagger: http://localhost:5000/swagger  
Health: http://localhost:5000/health

## 7. GitHub Actions Secrets

| Secret | Description |
|--------|-------------|
| `AZURE_CREDENTIALS` | Service principal JSON |
| `ACR_NAME` | Container registry name |
| `AZURE_WEBAPP_NAME` | App Service name |

## 8. Scale Targets

Designed for:
- **100,000 users** — indexed queries, pagination, connection pooling
- **10,000 daily bookings** — transactional booking with slot decrement

Future additions (not in initial build): Redis cache, Hangfire jobs, push notifications.
