# Event-Driven Audit System

## 1. Overview
`Event-Driven Audit System` is an ASP.NET Core Web API built using Clean Architecture and CQRS.  
The system manages `Users`, `Courses`, `Enrollments`, and `AuditLogs`, and includes asynchronous background audit processing for enrollment events.

---

## 2. Project Structure
The solution follows a layered architecture:

```text
Event-Driven_Audit_System/
├─ src/
│  ├─ EventDrivenAuditSystem.Domain/
│  │  ├─ Common/                 # Base entities and shared domain types
│  │  ├─ Entities/               # User, Course, Enrollment, AuditLog
│  │  ├─ Enums/                  # EnrollmentStatus
│  │  ├─ Constants/              # Audit action constants
│  │  └─ Interfaces/             # Repository and UnitOfWork contracts
│  │
│  ├─ EventDrivenAuditSystem.Application/
│  │  ├─ Common/
│  │  │  ├─ Behaviors/           # MediatR pipeline behaviors
│  │  │  ├─ Results/             # Result / Result<T> pattern
│  │  │  └─ Auditing/            # Audit event contracts
│  │  └─ Features/
│  │     ├─ Users/               # Commands, queries, validators, DTOs
│  │     ├─ Courses/             # Commands, queries, validators, DTOs
│  │     ├─ Enrollments/         # Commands, queries, validators, DTOs
│  │     └─ AuditLogs/           # Read-only queries and DTOs
│  │
│  ├─ EventDrivenAuditSystem.Infrastructure/
│  │  └─ Persistence/
│  │     ├─ ApplicationDbContext.cs
│  │     ├─ Repositories/        # EF Core repository implementations
│  │     ├─ UoW/                 # UnitOfWork implementation
│  │     ├─ Auditing/            # In-memory queue + background worker
│  │     └─ Migrations/          # EF Core migrations
│  │
│  └─ EventDrivenAuditSystem.WebApi/
│     ├─ Controllers/            # API endpoints
│     ├─ Contracts/              # Request contracts
│     ├─ Common/Results/         # Result to HTTP mapping helpers
│     └─ Program.cs              # Startup and middleware pipeline
│
└─ tests/
   └─ EventDrivenAuditSystem.Application.UnitTests/
```

---

## 3. How the Audit System Works
Audit logging for enrollment is asynchronous and non-blocking.

### 3.1 Enrollment workflow
1. Client calls `POST /api/enrollments`.
2. `CreateEnrollmentCommand` validates input and business rules.
3. Enrollment is saved to the database.
4. An `AuditLogEvent` is created with:
   - `UserId`
   - `Action` (`EnrollCourse`)
   - `EntityName`
   - `EntityId`
   - `CreatedAt`
   - `Metadata` (JSON payload)
5. The event is enqueued into `IAuditLogEventQueue`.
6. API response is returned immediately.

### 3.2 Background processing workflow
1. `AuditLogBackgroundService` continuously reads from the queue.
2. Each dequeued event is persisted into the `AuditLogs` table.
3. Any persistence failure is logged via `ILogger` without blocking the API request pipeline.

> Note: the current queue is in-memory. Non-persisted queued events are not durable across application restarts.

---

## 4. Technologies and Design Patterns

### 4.1 Technologies
- `.NET 10`
- `ASP.NET Core Web API`
- `Entity Framework Core 10` + `SQL Server`
- `MediatR` (CQRS dispatching)
- `FluentValidation`
- `Swagger / Swashbuckle`

### 4.2 Design patterns and architecture
- **Clean Architecture**
- **CQRS** (separate Commands and Queries)
- **Repository Pattern**
- **Unit of Work Pattern**
- **Result Pattern** (`Result` and `Result<T>`)
- **Background Worker Pattern** (`BackgroundService`)

---

## 5. Steps to Run the Project Locally

### 5.1 Prerequisites
- .NET 10 SDK
- SQL Server instance (local or remote)

### 5.2 Configure database connection
Update `src/EventDrivenAuditSystem.WebApi/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<your-sql-server-connection-string>"
  }
}
```

### 5.3 Restore, build, and run
From repository root:

```powershell
dotnet restore
dotnet build
dotnet run --project .\src\EventDrivenAuditSystem.WebApi\EventDrivenAuditSystem.WebApi.csproj
```

### 5.4 Database migrations
- Migration files are under:  
  `src/EventDrivenAuditSystem.Infrastructure/Persistence/Migrations`
- The API applies pending migrations automatically at startup via `Database.Migrate()`.

Optional manual migration commands:

```powershell
dotnet ef migrations add <MigrationName> --project .\src\EventDrivenAuditSystem.Infrastructure\EventDrivenAuditSystem.Infrastructure.csproj --startup-project .\src\EventDrivenAuditSystem.WebApi\EventDrivenAuditSystem.WebApi.csproj --output-dir Persistence\Migrations
dotnet ef database update --project .\src\EventDrivenAuditSystem.Infrastructure\EventDrivenAuditSystem.Infrastructure.csproj --startup-project .\src\EventDrivenAuditSystem.WebApi\EventDrivenAuditSystem.WebApi.csproj
```

### 5.5 Open Swagger
After startup, open:
- `http://localhost:5126/swagger`
- or `https://localhost:7223/swagger`

---

## 6. Current API Summary
- `Users`: CRUD endpoints
- `Courses`: CRUD endpoints
- `Enrollments`: CRUD endpoints (with asynchronous audit event publishing on create)
- `AuditLogs`: read-only endpoints (`list`, `by id`, `by user`, `by entity`)