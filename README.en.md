# BookingHub

[Русский](README.md) · **English**

A booking service for a barbershop and a private clinic. Blazor WebAssembly site, ASP.NET Core REST API, PostgreSQL. .NET 10.

## About

A customer chooses an organization, a service and a specialist, sees the free time and books a visit. A booking can be moved or cancelled. An administrator manages the catalog and the schedules and completes visits.

| Category | Specialists | Example services |
|---|---|---|
| Barbershop | barber, colorist | haircut, beard, shave, grey blending |
| Private clinic | general practitioner, cardiologist, neurologist, dermatologist, ophthalmologist, dentist, pediatrician | consultation, echocardiography, cavity treatment |

The organizations and specialists in the initial catalog are fictional.

## Getting started

Docker is required:

```bash
docker compose up --build
```

Site: <http://localhost:8080>. Swagger UI: <http://localhost:8080/swagger>. Administrator for local use: `admin@bookinghub.local` / `Admin12345!`.

To run the API without a container (.NET 10 SDK is required):

```bash
docker compose up -d db
dotnet run --project src/BookingHub.Api
```

Migrations and the initial catalog are applied at startup when `Seed:Enabled` is on. By default it is on only in development. Outside development, set `ConnectionStrings__BookingDb` and `Jwt__SigningKey` (at least 32 bytes).

## Architecture

```
src/
  BookingHub.Web             Blazor WebAssembly site
  BookingHub.Contracts       requests and responses shared by the API and the site
  BookingHub.Domain          entities, booking rules, slot calculation
  BookingHub.Application     use cases and validation
  BookingHub.Infrastructure  EF Core, PostgreSQL, JWT, initial catalog
  BookingHub.Api             controllers, error handling, OpenAPI
tests/
  BookingHub.UnitTests         domain and validation
  BookingHub.IntegrationTests  the whole API on a real PostgreSQL (Testcontainers)
```

Dependencies point to the domain: `Api → Infrastructure → Application → Contracts → Domain`. The site depends only on `Contracts` and `Domain`.

### Key decisions

- **The database rules out double booking.** A check in code does not protect from two simultaneous requests, so the `Bookings` table has an `EXCLUDE USING gist` constraint on the specialist and the time range. The losing request gets `409 Conflict`. A test with ten parallel requests covers this.
- **A new line of business is data.** A category stores its own rules: slot step, minimal lead time, cancellation deadline and booking horizon. A car service or a beauty salon can be added through the administrator API without code changes.
- **Time zones.** Schedules are kept in the local time of the organization, bookings are stored in UTC. Slot calculation handles daylight saving time.
- **Two languages.** Names, descriptions, addresses and errors are returned in Russian or English. Catalog texts are stored in pairs of columns (`Name_Ru`, `Name_En`), messages are in resource files. Russian is returned when there is no translation.
- **Concurrent changes of a booking** are detected with the `xmin` system column.
- **Someone else's booking returns `404`**, so its existence is not disclosed. This matters most for the clinic.
- **The price is fixed in the booking** and does not change with the price list.

### Category rules

| | Barbershop | Private clinic |
|---|---|---|
| Slot step | 30 minutes | 15 minutes |
| Book at least | 1 hour ahead | 2 hours ahead |
| Move or cancel at least | 2 hours ahead | 24 hours ahead |
| Booking horizon | 30 days | 60 days |

## Site

The first screen is sign-in and registration. The interface then depends on the role, while the API always checks the rights.

- **A customer** chooses a category, an organization, a service, a specialist and a time, sees their own bookings, moves and cancels them.
- **An administrator** sees all bookings with filters, completes visits, adds categories, organizations, services and specialists, and edits schedules.

New users are registered as customers. The site is served from the same address as the API and has Russian and English, a dark theme and a phone layout.

## Languages

The `Accept-Language` header or the `culture` parameter selects the response language, the parameter takes priority. Russian is the default.

```bash
curl -H "Accept-Language: en" http://localhost:8080/api/categories
curl "http://localhost:8080/api/categories?culture=en"
```

In Swagger UI, choose the language in the `Accept-Language` field of each request. An administrator sends catalog texts in two languages, English is optional:

```json
{ "code": "massage", "name": { "ru": "Массаж", "en": "Massage" } }
```

If the database was created before English was added, the migration keeps the data, but it has no translations. To get the initial catalog in both languages, recreate the demo database: `docker compose down -v` deletes it together with the bookings, and the next start creates it again.

## API

| Method | Path | Access |
|---|---|---|
| POST | `/api/auth/register`, `/api/auth/login` | everyone |
| GET | `/api/categories` | everyone |
| GET | `/api/organizations?category=private-clinic` | everyone |
| GET | `/api/organizations/{id}/services?specialization=dentist` | everyone |
| GET | `/api/organizations/{id}/specialists?specialization=dentist` | everyone |
| GET | `/api/specialists/{id}/slots?serviceId=...&date=2027-01-18` | everyone |
| POST, GET | `/api/bookings` | customer, administrator |
| GET | `/api/bookings/{id}` | owner, administrator |
| POST | `/api/bookings/{id}/reschedule`, `/api/bookings/{id}/cancel` | owner, administrator |
| POST | `/api/bookings/{id}/complete` | administrator |
| GET, POST, PUT | `/api/admin/...` | administrator |

Errors use the Problem Details format: `400` invalid request, `404` not found, `409` the time is taken, `422` a booking rule is violated. The `code` field of `401` at login, `404`, `409` and `422` errors does not depend on the language, for example `TimeAlreadyTaken`. Technical JSON parsing errors are always in English.

## Tests and code style

```bash
dotnet test
dotnet format --verify-no-changes
```

Integration tests need a running Docker.

The code style rules are described in `.editorconfig`. Most of them are checked during the build, and a violation fails it.
