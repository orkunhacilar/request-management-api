# Request Management API

A RESTful API for managing requests, built with **.NET 8**, **EF Core**, and **SQLite**. Supports creating, listing, filtering, updating status, and deleting requests — with business rule enforcement and full Swagger UI.

---

## Tech Stack

| Layer | Technology |
|---|---|
| Framework | ASP.NET Core 8 Web API |
| ORM | Entity Framework Core 8 |
| Database | SQLite (file-based, zero setup) |
| API Docs | Swagger / OpenAPI (Swashbuckle) |
| Testing | xUnit + Moq + EF Core InMemory |

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)

### Run the API

```bash
git clone https://github.com/your-username/request-management-api.git
cd request-management-api

dotnet run --project RequestManagement.API
```

On first run, the SQLite database (`requests.db`) is created automatically and seeded with **30 sample records**. No migration commands needed.

### Open Swagger UI

```
http://localhost:5000
```

> The Swagger UI is served at the root URL (`/`).

### Run Tests

```bash
dotnet test --verbosity normal
```

Expected output: **26 tests passing**.

---

## Project Structure

```
request-management-api/
├── RequestManagement.API/
│   ├── Controllers/
│   │   └── RequestsController.cs       # 5 endpoints
│   ├── Data/
│   │   ├── AppDbContext.cs             # EF Core DbContext
│   │   └── SeedData.cs                # 30 sample records
│   ├── DTOs/
│   │   ├── CreateRequestDto.cs         # Input + validation
│   │   ├── UpdateStatusDto.cs          # Status update input
│   │   ├── RequestResponseDto.cs       # Output shape
│   │   └── PagedResult.cs             # Pagination wrapper
│   ├── Entities/
│   │   └── Request.cs
│   ├── Enums/
│   │   ├── Priority.cs                 # Low, Medium, High
│   │   └── RequestStatus.cs           # Open, InProgress, Completed, Cancelled
│   ├── Exceptions/
│   │   └── BusinessRuleException.cs
│   ├── Filters/
│   │   └── RequestFilterDto.cs         # Filter + pagination params
│   ├── Middleware/
│   │   └── ExceptionHandlingMiddleware.cs
│   ├── Services/
│   │   ├── IRequestService.cs
│   │   └── RequestService.cs           # Business logic lives here
│   ├── appsettings.json
│   └── Program.cs
└── RequestManagement.Tests/
    ├── RequestServiceTests.cs          # 14 unit tests (InMemory DB)
    └── RequestsControllerTests.cs      # 12 controller tests (Moq)
```

---

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/requests` | Create a new request |
| `GET` | `/api/requests` | List requests (filtered + paginated) |
| `GET` | `/api/requests/{id}` | Get a single request |
| `PUT` | `/api/requests/{id}/status` | Update request status |
| `DELETE` | `/api/requests/{id}` | Delete a request |

---

## Request Model

```json
{
  "id": 1,
  "title": "New Laptop Request",
  "description": "Requesting a new laptop for development.",
  "requesterName": "John Smith",
  "priority": "High",
  "status": "Open",
  "createdAt": "2025-12-01T09:00:00Z",
  "updatedAt": "2025-12-01T09:00:00Z"
}
```

---

## Filtering & Pagination

`GET /api/requests` accepts the following query parameters:

| Parameter | Type | Description |
|---|---|---|
| `status` | string | `Open` \| `InProgress` \| `Completed` \| `Cancelled` |
| `priority` | string | `Low` \| `Medium` \| `High` |
| `requesterName` | string | Partial match on requester name |
| `pageNumber` | int | Page number (default: `1`) |
| `pageSize` | int | Records per page (default: `10`, max: `100`) |

**Example:**
```
GET /api/requests?status=Open&priority=High&pageNumber=1&pageSize=5
```

**Response:**
```json
{
  "items": [...],
  "totalCount": 8,
  "pageNumber": 1,
  "pageSize": 5,
  "totalPages": 2,
  "hasNext": true,
  "hasPrev": false
}
```

---

## Create Request

`POST /api/requests`

```json
{
  "title": "New Monitor",
  "description": "Requesting a 27-inch 4K monitor.",
  "requesterName": "Alice",
  "priority": "Medium"
}
```

- `title` — required, max 200 characters
- `description` — optional, max 500 characters
- `requesterName` — required
- `priority` — required: `Low`, `Medium`, or `High`
- `status` is always set to `Open` on creation

---

## Update Status

`PUT /api/requests/{id}/status`

```json
{
  "status": "InProgress"
}
```

---

## Business Rules

| Rule | HTTP Response |
|---|---|
| `Completed` → `Open` transition is not allowed | `422 Unprocessable Entity` |
| `Cancelled` → `Completed` transition is not allowed | `422 Unprocessable Entity` |
| Request not found | `404 Not Found` |
| Validation failure (empty title, invalid enum, etc.) | `400 Bad Request` |

---

## Error Response Format

All errors return a consistent JSON body:

```json
{
  "error": "A completed request cannot be moved back to Open status."
}
```

---

## Database

- SQLite file is created at `RequestManagement.API/requests.db` on first run
- No migration commands needed — `EnsureCreated()` handles schema creation
- To reset to seed data, delete `requests.db` and restart the application

---

## Running Tests

```bash
dotnet test --verbosity normal
```

| Test Class | Count | Approach |
|---|---|---|
| `RequestServiceTests` | 14 | EF Core InMemory — tests real business logic |
| `RequestsControllerTests` | 12 | Moq — tests HTTP status codes and response shapes |

Key scenarios covered:
- New requests always start as `Open`
- `Completed → Open` throws `BusinessRuleException`
- `Cancelled → Completed` throws `BusinessRuleException`
- `GET /api/requests` filters by status, priority, requesterName
- Pagination returns correct page, total count, and `hasNext`/`hasPrev`
- `404` on non-existent ID for all endpoints
- `204 No Content` on successful delete

