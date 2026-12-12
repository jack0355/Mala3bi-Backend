# Mala3bi-Backend

Backend API for **Mala3bi** — a football pitch discovery and booking platform built with **.NET 8**, **PostgreSQL**, and **Clean Architecture**.

## Architecture

The solution is split into four projects with dependencies pointing inward toward `Mala3bi.Core`:

```text
Mala3bi.Api            ──▶  Mala3bi.Infrastructure  ──▶  Mala3bi.Core
(Controllers, DI, JWT)      (EF Core, Auth, Services)    (Entities, Rules, DTOs, Result<T>)
                                                               ▲
Mala3bi.Tests          ────────────────────────────────────────┘
(xUnit unit + PostgreSQL concurrency tests)
```

- **`Mala3bi.Core`**: Domain entities (`User`, `Field`, `FieldPhoto`, `Booking`), enums (`UserRole`, `FieldSurface`, `BookingStatus`), `BookingRules`, `SlotCalculator`, `BookingPolicy`, DTOs, interfaces, and `Result<T>` / `ErrorCode`. Zero dependencies on EF Core or Google SDKs.
- **`Mala3bi.Infrastructure`**: `AppDbContext`, EF Core entity configurations, migrations (including PostgreSQL `CHECK` and `EXCLUDE USING gist` overlap constraints), `DbSeeder`, `GoogleTokenVerifier`, `AuthService`, `FieldService`, and `BookingService`.
- **`Mala3bi.Api`**: Versioned REST controllers (`/api/v1/...`), `Program.cs` DI/JWT/Swagger setup, `ApiError` responses, and `DevGoogleTokenVerifier` for local development.
- **`Mala3bi.Tests`**: Deterministic xUnit unit tests (`SlotCalculatorTests`, `BookingPolicy`) and real PostgreSQL integration/concurrency tests (`DbFixture`, `BookingConcurrency`).

---

## Tech Stack

- **Runtime:** .NET 8.0 (`net8.0`, nullable enabled)
- **Database:** PostgreSQL 16 + `Npgsql.EntityFrameworkCore.PostgreSQL` (`8.0.0`)
- **Auth:** `Google.Apis.Auth` (`1.79.0`) + `Microsoft.AspNetCore.Authentication.JwtBearer` (`8.0.0`)
- **API Docs:** `Swashbuckle.AspNetCore` (`6.6.2`, enabled in Development)
- **Testing:** xUnit (`2.5.3`) + `coverlet.collector`
- **CI:** GitHub Actions (`.github/workflows/ci.yml`) with a `postgres:16` service container

---

## Local Setup (Backend)

### 1. Prerequisites
- [.NET 8 SDK](https://www.google.com/search?q=https%3A%2F%2Fdotnet.microsoft.com%2Fdownload%2Fdotnet%2F8.0)
- [PostgreSQL 16](https://www.google.com/search?q=https%3A%2F%2Fwww.postgresql.org%2Fdownload%2F)

### 2. Configure Secrets (`Mala3bi.Api`)
`appsettings.json` intentionally omits secrets. Configure them via .NET User Secrets (or environment variables):

```bash
cd Mala3bi.Api
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=mala3bi;Username=postgres;Password=YOUR_PASSWORD"
dotnet user-secrets set "Jwt:Key" "YOUR_SECRET_KEY_AT_LEAST_32_CHARACTERS_LONG"
dotnet user-secrets set "Google:ClientId" "YOUR_GOOGLE_OAUTH_CLIENT_ID"
```

> **Note:** `Program.cs` enforces at startup that `Jwt:Key` is present and at least 32 characters long.

### 3. Apply Database Migrations
```bash
dotnet ef database update --project Mala3bi.Infrastructure --startup-project Mala3bi.Api
```
The initial migration applies PostgreSQL-level safety constraints on `"Bookings"`:
- `CHECK ("EndUtc" > "StartUtc")`
- `EXCLUDE USING gist` preventing overlapping `Confirmed` bookings on the same field (`SQLSTATE 23P01`)

### 4. Run the API
```bash
dotnet run --project Mala3bi.Api
```
In `Development`, Swagger UI is available with a Bearer JWT padlock, and `DbSeeder.SeedAsync` runs automatically at startup.

---

## Running Tests

### Unit + PostgreSQL Concurrency Tests
`BookingConcurrency.cs` tests real database race conditions (including 8 concurrent booking requests on the same slot) using `DbFixture.cs`. Set the test database connection string via User Secrets in `Mala3bi.Tests` or an environment variable:

```bash
# Option A: User Secrets in Mala3bi.Tests
dotnet user-secrets set --project Mala3bi.Tests "MALA3BI_TEST_DB" "Host=localhost;Port=5432;Database=mala3bi_test;Username=postgres;Password=YOUR_PASSWORD"

# Option B: Environment variable
export MALA3BI_TEST_DB="Host=localhost;Port=5432;Database=mala3bi_test;Username=postgres;Password=YOUR_PASSWORD"

dotnet test
```

---

## Flutter Frontend Integration Guide

### Local Login Without Google OAuth (`DevLogin`)
When running the API in `Development` with `DevLogin:Enabled = true`, `DevGoogleTokenVerifier` is registered automatically. You can log in from Flutter or Swagger without a real Google ID token by sending a `"dev:"` prefix:

```json
POST /api/v1/auth/google
{
  "idToken": "dev:player@mala3bi.test"
}
```
This returns a real 7-day JWT (`accessToken`, `expiresAtUtc`, `user`) that works with all `[Authorize]` endpoints.

### Authentication Header
Send the returned JWT on protected routes:
```http
Authorization: Bearer <accessToken>
```

### Key Endpoints (`/api/v1`)

| Method | Route | Auth | Notes |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/v1/auth/google` | Public | Exchanges Google `idToken` (or `dev:<email>` in Dev) for app JWT |
| `GET` | `/api/v1/me` | Bearer | Returns the signed-in user's profile from JWT `sub` |
| `GET` | `/api/v1/fields` | Public | Lists active fields; supports `?date=yyyy-MM-dd` (Damascus time) |
| `GET` | `/api/v1/fields/{id}` | Public | Field details + `maxSlotsPerBooking` |
| `GET` | `/api/v1/fields/{id}/slots` | Public | Free slots (`HH:mm` in `Asia/Damascus`) for `?date=yyyy-MM-dd` |
| `POST` | `/api/v1/bookings` | Bearer | Body: `{ fieldId, startUtc, slots }` (`startUtc` as ISO-8601 `DateTimeOffset`) |
| `GET` | `/api/v1/me/bookings` | Bearer | Query: `?scope=upcoming` (default) or `?scope=past` |
| `POST` | `/api/v1/bookings/{id}/cancel` | Bearer | Cancels a booking if `>= 2` hours before kickoff |

### Business Rules & Error Codes
- **Booking Limits (`BookingRules`):**
  - `1` to `2` slots per booking (`MaxSlotsPerBooking = 2`)
  - Up to `3` active upcoming bookings per user (`MaxActiveBookings = 3`)
  - Up to `14` days ahead in `Asia/Damascus` time (`MaxDaysAhead = 14`)
  - Free cancellation up to `2` hours before start (`CancelBeforeHours = 2`)
- **HTTP Status Mapping (`ApiError`):**
  - `400 Bad Request`: `MissingToken`, `InvalidSlot`, `TooManySlots`, `TooManyActiveBookings`, `BookingInPast`, `TooFarAhead`, `InvalidScope`
  - `401 Unauthorized`: `InvalidGoogleToken` or missing/expired JWT
  - `404 Not Found`: `FieldNotFound`, `BookingNotFound`
  - `409 Conflict`: `SlotAlreadyBooked` (GiST `23P01`), `AlreadyCancelled`, `CancellationTooLate`
