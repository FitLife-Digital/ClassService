# ClassService

Microservice for FitLife Digital responsible for the **Class Management** bounded context (supporting subdomain): creating, updating, deleting, and querying fitness classes, schedules, and maximum capacity.

Built with **.NET 10**, **MongoDB**, **HashiCorp Vault**, **JWT Bearer auth**, and **NLog + Loki**.

## Responsibilities & Domain Rules

* Manages `FitnessClass` aggregates and `TimeSlot` value objects (start/end times).
* Supports administrator and trainer class management (**BR08**) and supplies class metadata, start times (`HasStarted`), and capacity to `BookingService` and the frontend.
* Enforces domain invariants in `FitnessClass` and `TimeSlot`:
  * `Name`: required, non-whitespace, max 100 characters.
  * `Center`: required, non-whitespace.
  * `Capacity`: must be between `1` and `200` (inclusive).
  * `TimeSlot`: `End` must be strictly after `Start`.
* Returns `ProblemDetails` JSON error responses on `400 Bad Request` and `404 Not Found` (with custom error code `CLASS_NOT_FOUND`).

## Architecture & Dependencies

| Component | Details |
| :--- | :--- |
| **Runtime** | ASP.NET Core Web API (`net10.0`) |
| **Database** | MongoDB (collection: `classes`; database set via `MONGODB_DATABASE`, e.g., `ClassDb`) |
| **Secrets & Auth** | HashiCorp Vault KV v2 (`secret/jwt` -> `Issuer`, `Secret`), JWT Bearer (`fitlife-api` audience) |
| **Logging** | NLog to console, JSON file (`${basedir}/logs/ClassService-log.json`), and Loki (`http://loki:3100`, label `app=ClassService`) |
| **API Docs** | Built-in OpenAPI (`MapOpenApi()`), enabled in `Development` |

## API Endpoints

All `/api/classes` endpoints require a valid JWT bearer token (`[Authorize]` at controller level).

| Method | Route | Allowed Roles | Description | Responses |
| :--- | :--- | :--- | :--- | :--- |
| `GET` | `/api/classes` | Any authenticated | List classes sorted by `timeSlot.start`. Optional query filters: `center` (exact match), `from`, `to` (both filter on start time; `from` defaults to current UTC time if omitted) | `200`, `401` |
| `GET` | `/api/classes/{classId}` | Any authenticated | Get a single fitness class by ID | `200`, `401`, `404` |
| `POST` | `/api/classes` | `Admin`, `Trainer` | Create a new fitness class | `201`, `400`, `401`, `403` |
| `PUT` | `/api/classes/{classId}` | `Admin`, `Trainer` | Replace/update an existing fitness class | `200`, `400`, `401`, `403`, `404` |
| `DELETE` | `/api/classes/{classId}` | `Admin`, `Trainer` | Delete a fitness class | `204`, `401`, `403`, `404` |
| `GET` | `/health` | Anonymous | Health check (`{ "status": "Healthy" }`) | `200` |

### Request & Response Payloads

**Create / Update Class** (`POST /api/classes`, `PUT /api/classes/{classId}`):
```json
{
  "name": "Spinning",
  "description": "High intensity cycling",
  "center": "Aarhus C",
  "room": "Sal 1",
  "trainerName": "trainer@fitlife.dk",
  "timeSlot": {
    "start": "2026-12-20T17:00:00+01:00",
    "end": "2026-12-20T17:45:00+01:00"
  },
  "capacity": 20
}
```
`timeSlot.start` and `timeSlot.end` are converted to UTC before storage and returned as UTC `DateTimeOffset` values (`+00:00`).

**Response** (`FitnessClassResponse`):
```json
{
  "id": "507f1f77bcf86cd799439011",
  "name": "Spinning",
  "description": "High intensity cycling",
  "center": "Aarhus C",
  "room": "Sal 1",
  "trainerName": "trainer@fitlife.dk",
  "timeSlot": {
    "start": "2026-12-20T16:00:00+00:00",
    "end": "2026-12-20T16:45:00+00:00"
  },
  "capacity": 20,
  "hasStarted": false,
  "createdAt": "2026-12-17T10:00:00Z"
}
```

**Error Example (`404 Not Found`):**
```json
{
  "type": "[https://fitlife.dk/errors/class-not-found](https://fitlife.dk/errors/class-not-found)",
  "title": "Holdet findes ikke",
  "status": 404,
  "detail": "Der findes intet hold med id 507f1f77bcf86cd799439011.",
  "code": "CLASS_NOT_FOUND"
}
```

## Configuration

All required settings are read from environment variables / `IConfiguration` (`appsettings.json` does not define MongoDB or Vault defaults):

| Environment Variable | Required | Purpose |
| :--- | :--- | :--- |
| `VAULT_ADDR` | Yes | HashiCorp Vault address (checked at startup) |
| `VAULT_TOKEN` | Yes | Vault token used to read `secret/jwt` (checked at startup) |
| `MONGODB_CONNECTION_STRING` | Yes | MongoDB connection URI |
| `MONGODB_DATABASE` | Yes | MongoDB database name (e.g., `ClassDb`) |

Vault must contain a KV v2 secret at mount `secret`, path `jwt` with keys `Issuer` and `Secret`.

## Local Development

**Prerequisites:** .NET 10 SDK, MongoDB, and HashiCorp Vault (with `secret/jwt`).

```bash
# Restore and build
dotnet restore
dotnet build --no-restore

# Run unit tests
dotnet test --no-build --verbosity normal

# Run locally (HTTP: http://localhost:5062, HTTPS: https://localhost:7021)
dotnet run --project src/ClassService
```

### Docker

The `Dockerfile` uses a multi-stage `.NET 10` build and exposes port `8080`.

```bash
docker build -t class-service .
docker run -p 5062:8080 \
  -e VAULT_ADDR="https://vault:8200" \
  -e VAULT_TOKEN="<token>" \
  -e MONGODB_CONNECTION_STRING="mongodb://mongodb:27017" \
  -e MONGODB_DATABASE="ClassDb" \
  class-service
```

When orchestrated via `FitlifeInfrastruktur`, the service is reachable directly at `http://localhost:5062` and through Nginx at `http://localhost:8080/api/classes`.

## Tests

The test suite (`tests/ClassService.Tests`) uses **MSTest 4.5** and `coverlet.collector`.

* **14 unit test methods (17 test cases)** covering domain invariants:
  * `FitnessClassTests` (10 methods / 13 cases): ObjectId and `CreatedAt` initialization, `Capacity` boundaries (`1`, `200`, `0`, `-5`, `201`), empty/overlong `Name`, empty `Center`, `Update`, and `HasStarted`.
  * `TimeSlotTests` (4 methods): end before/equal to start rejection, valid start/end assignment, and value equality.

> All tests currently focus on domain models; controller, repository, and JWT middleware integration are verified separately.

## CI/CD

GitHub Actions (`.github/workflows/ci.yml`) runs on pushes and pull requests to `develop` and `main`:

1. **`build-and-test`:** Installs .NET `10.0.x`, restores, builds, and runs `dotnet test`.
2. **`docker` (on `push` only):** Builds and pushes `ghcr.io/<repo-lowercase>:<branch-name>` to GitHub Container Registry.

## Project Structure

```text
ClassService/
├── .github/workflows/ci.yml
├── src/ClassService/
│   ├── Controllers/         # ClassesController
│   ├── Domain/              # FitnessClass, TimeSlot
│   ├── Dtos/                # TimeSlotDto, CreateClassRequest, FitnessClassResponse
│   ├── Repositories/        # IFitnessClassRepository, FitnessClassRepository (MongoDB)
│   ├── NLog.config
│   └── Program.cs
├── tests/ClassService.Tests/
├── Dockerfile
└── ClassService.slnx
```

## Known Limitations / Notes

* **Vault TLS validation:** `Program.cs` unconditionally sets `ServerCertificateCustomValidationCallback = ... => true` to accept Vault's self-signed development certificate. Replace with a trusted CA certificate in production.
* **No capacity/deletion coordination events:** Updating capacity or deleting a class does not publish events to `BookingService` or check existing active bookings (see DDD decision `DD04`).
* **No per-trainer ownership check:** Any authenticated `Trainer` (not just the assigned trainer) can update or delete any class.
* **Default `from` filter:** Omitting `from` on `GET /api/classes` restricts results to classes starting at or after `DateTimeOffset.UtcNow`.
* **No controller/repository tests yet:** `ClassService.Tests` covers domain logic only.
* **Template leftover:** `src/ClassService/ClassService.http` still targets `/weatherforecast/`.
