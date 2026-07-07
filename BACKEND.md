# Sports Community Backend

Production-ready ASP.NET Core Web API for the Sports Community Management Platform.

## Stack

| Layer | Technology |
|-------|------------|
| API | ASP.NET Core 10 (net8.0-compatible architecture) |
| Architecture | Clean Architecture, CQRS, MediatR, Repository via DbContext |
| Database | PostgreSQL + EF Core |
| Auth | JWT + Refresh Token Rotation |
| Validation | FluentValidation |
| Logging | Serilog |
| Payments | Razorpay |
| Docs | Swagger |

> **Note:** Projects target `net10.0` for local SDK compatibility. Change `TargetFramework` to `net8.0` for Azure App Service .NET 8 runtime.

## Solution Structure

```
SportsCommunity.slnx
src/
  SportsCommunity.API           # Controllers, middleware, Program.cs
  SportsCommunity.Application   # CQRS handlers, validators, DTOs
  SportsCommunity.Domain        # Entities, enums, domain events
  SportsCommunity.Infrastructure # EF Core, JWT, Razorpay, services
tests/
  SportsCommunity.UnitTests
  SportsCommunity.IntegrationTests
```

## Quick Start

### Prerequisites

- .NET 10 SDK (or .NET 8 for production)
- PostgreSQL 16+

### Run locally

```bash
# Start PostgreSQL (or use docker compose)
docker compose up postgres -d

# Apply migrations & run API
cd src/SportsCommunity.API
dotnet run
```

- Swagger: http://localhost:5000/swagger (or port in launchSettings)
- Health: http://localhost:5000/health

### Docker (full stack)

```bash
docker compose up --build
```

API: http://localhost:5000

## Seed Users

| Email | Password | Role |
|-------|----------|------|
| admin@sportscommunity.local | Admin@12345 | SuperAdmin |
| communityadmin@sportscommunity.local | Admin@12345 | CommunityAdmin |

## API Endpoints (v1)

### Auth
| Method | Endpoint | Auth |
|--------|----------|------|
| POST | `/api/v1/auth/register` | No |
| POST | `/api/v1/auth/login` | No |
| POST | `/api/v1/auth/refresh-token` | No |
| POST | `/api/v1/auth/logout` | Yes |
| POST | `/api/v1/auth/send-otp` | No |
| POST | `/api/v1/auth/verify-otp` | No |

### Communities
| Method | Endpoint |
|--------|----------|
| GET | `/api/v1/communities` |
| GET | `/api/v1/communities/{id}` |
| POST | `/api/v1/communities` |
| PUT | `/api/v1/communities/{id}` |
| DELETE | `/api/v1/communities/{id}` |
| POST | `/api/v1/communities/{id}/join` |
| POST | `/api/v1/communities/{id}/leave` |
| GET | `/api/v1/communities/{id}/members` |

### Games
| Method | Endpoint |
|--------|----------|
| GET | `/api/v1/games?sportType=&city=&date=&latitude=&longitude=&maxDistanceKm=` |
| GET | `/api/v1/games/{id}` |
| POST | `/api/v1/games` |
| PUT | `/api/v1/games/{id}` |
| DELETE | `/api/v1/games/{id}` |

### Bookings
| Method | Endpoint |
|--------|----------|
| POST | `/api/v1/bookings` |
| DELETE | `/api/v1/bookings/{id}` |
| GET | `/api/v1/bookings/my` |

### Waitlist
| Method | Endpoint |
|--------|----------|
| POST | `/api/v1/waitlist` |
| GET | `/api/v1/waitlist/{gameId}` |

### Payments (Razorpay)
| Method | Endpoint |
|--------|----------|
| POST | `/api/v1/payments/create-order` |
| POST | `/api/v1/payments/verify` |
| POST | `/api/v1/payments/refund` |
| POST | `/api/v1/payments/webhook` |

## Configuration

`appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=sportscommunity;Username=postgres;Password=postgres"
  },
  "Jwt": {
    "Secret": "min-32-characters-secret",
    "Issuer": "SportsCommunity",
    "Audience": "SportsCommunityClients"
  },
  "Razorpay": {
    "KeyId": "rzp_test_xxx",
    "KeySecret": "xxx"
  }
}
```

Without Razorpay credentials, payments run in **mock mode** for development.

## Business Rules

- **Overbooking prevention**: Bookings use DB transactions with slot decrement
- **Waitlist promotion**: On booking cancel, first waitlisted user is auto-promoted via domain event handler
- **Soft delete**: All entities support `IsDeleted` with global query filters
- **Audit fields**: `CreatedAt`, `UpdatedAt`, `CreatedBy`, `UpdatedBy`

## Deferred (per scope)

- Redis caching
- Hangfire background jobs
- Notifications (email/SMS/push)
- Attendance module
- Analytics module

See [docs/AZURE_DEPLOYMENT.md](docs/AZURE_DEPLOYMENT.md) for Azure deployment.
