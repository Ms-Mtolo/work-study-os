# WorkStudy OS — Architecture Guide

> **BM DIGITALS · WorkStudy OS**  
> *"Study around your work shifts, not instead of it."*

This document explains how the solution is organised, **why** each project exists, and how the 10 architectural rules in the handover plan are enforced in C#.

---

## 1. Solution Map & Dependency Flow

```text
WorkStudyOS.sln
│
├── src/
│   ├── WorkStudyOS.Core/              (Pure C# domain + scheduling engine — zero dependencies)
│   ├── WorkStudyOS.Infrastructure/    (EF Core + MySQL + ASP.NET Core Identity)
│   ├── WorkStudyOS.API/               (ASP.NET Core Web API — JWT auth + REST endpoints)
│   │
│   ├── WorkStudyOS.Shared/            (Razor Class Library — shared UI, pages, layouts, ApiClient)
│   ├── WorkStudyOS.Web/               (Blazor Web App host — serves Interactive WebAssembly)
│   ├── WorkStudyOS.Web.Client/        (Blazor WebAssembly client — runs in the browser)
│   └── WorkStudyOS.Maui/              (.NET MAUI Blazor Hybrid — Android & iOS shell)
│
└── tests/
    ├── WorkStudyOS.UnitTests/         (xUnit tests for the Core scheduling engine)
    └── WorkStudyOS.IntegrationTests/  (xUnit WebApplicationFactory tests for the API)
```

### How Project References Point (Clean Architecture)

In C#, a `<ProjectReference>` in a `.csproj` file controls what code is allowed to see what. The golden rule of Clean Architecture is that **dependencies point inward toward `Core`**:

```text
   [ Maui ] ──┐
              ├──► [ Shared ] ──────────────────┐
[ Web / WASM ]┘                                 ▼
                                            [ Core ] ◄── [ UnitTests ]
   [ API ] ───────► [ Infrastructure ] ─────────┘
```

Notice two things enforced by the compiler:
1. **`WorkStudyOS.Core` references nothing.** It cannot accidentally touch MySQL, HTTP, or UI code. That guarantees Rule 6 (*Core must not depend on Infrastructure*) and Rule 9 (*Scheduling engine is testable independently of UI and DB*).
2. **Frontend projects (`Shared`, `Web`, `Web.Client`, `Maui`) never reference `Infrastructure`.** It is physically impossible for a Razor component to query MySQL directly (Rule 1, Rule 2, Rule 5). Every frontend talks to `WorkStudyOS.API` over HTTPS using `ApiClient`.

---

## 2. Inside Each Project (C# Concepts Explained)

### `WorkStudyOS.Core` — The Brain
- **`Entities/`**: Plain C# classes (`Subject`, `Topic`, `Assessment`, `AvailabilityBlock`, `WorkSchedule`, `StudySession`, `StudyProgress`). Notice `Topic.RemainingMinutes` is a computed property (`EstimatedMinutes - CompletedMinutes`) rather than a stored column, so it can never drift out of sync.
- **`Scheduling/StudyScheduler.cs`**: Implements the three product differentiators:
  1. **Availability-first**: Only places sessions inside `FreeSlots` (after subtracting work shifts, classes, personal commitments, and rest).
  2. **Progress & deadline prioritisation**: Scores every incomplete topic by deadline proximity first, then difficulty (`Easy`/`Medium`/`Hard`), then remaining volume.
  3. **Intelligent schedule recovery**: Splits sessions into 45-minute chunks with 15-minute breaks, enforces `MaxMinutesPerDay` (default 180 mins) so students aren't overwhelmed, and recalculates remaining sessions when one is marked `Missed`.
- **`Interfaces/`**: Contracts (`ISubjectRepository`, `IStudyScheduler`, etc.). `Core` defines *what* data operations it needs; `Infrastructure` provides *how* MySQL executes them.
- **`Dtos/`**: Data Transfer Objects (`record` types) shared between `API` and `Shared` so JSON request/response shapes stay type-safe on both sides.

### `WorkStudyOS.Infrastructure` — Database & Identity
- **`Data/ApplicationUser.cs`**: Extends ASP.NET Core `IdentityUser` (lives here so `Core` stays dependency-free).
- **`Data/AppDbContext.cs`**: Entity Framework Core `IdentityDbContext<ApplicationUser>` configured with `Pomelo.EntityFrameworkCore.MySql`. Defines indexes on `(UserId, ...)` for fast, private per-user queries.
- **`Repositories/Repositories.cs`**: Every repository method requires `string userId` and filters `.Where(x => x.UserId == userId)`. Even if a user guesses another user's `Guid`, the query returns `null` (Rule 8: privacy).

### `WorkStudyOS.API` — Secure Backend
- **`Program.cs`**: Registers EF Core, ASP.NET Core Identity (password hashing), JWT Bearer authentication, CORS, Swagger, and `/health`.
- **`Controllers/`**:
  - `AuthController` (`/api/auth/register`, `/api/auth/login`, `/api/auth/me`)
  - `AvailabilityController` (`/api/availability/blocks`, `/api/availability/work-schedules`)
  - `SubjectsController` (`/api/subjects`, `/api/subjects/{id}/topics`)
  - `AssessmentsController` (`/api/assessments`)
  - `ScheduleController` (`/api/schedule/week`, `/api/schedule/generate`, `/api/schedule/{id}/mark`)
  - `ProgressController` (`/api/progress/dashboard`)
- **`ClaimsPrincipalExtensions.cs`**: Reads the signed-in user's ID exclusively from the verified JWT token — never from a query parameter or request body.

### `WorkStudyOS.Shared` — Write Your UI Once
- **`Layout/` & `Pages/` & `Components/`**: All Razor layouts, pages, and reusable components live here, along with `wwwroot/workstudyos.css`.
- **`Services/ApiClient.cs`**: Typed `HttpClient` wrapper that attaches the `Authorization: Bearer <jwt>` header automatically.
- **Where your custom UI goes**: When you paste your designed UI, we place the shared layouts, components, and CSS right inside `WorkStudyOS.Shared` so **both** the Blazor Web App and the .NET MAUI Android/iOS app render your exact design.

### `WorkStudyOS.Web` + `WorkStudyOS.Web.Client` — Browser App
- Uses .NET 8 **Blazor Web App with Interactive WebAssembly** rendering (`@rendermode="InteractiveWebAssembly"`), ready to deploy to Azure App Service.

### `WorkStudyOS.Maui` — Android & iOS App
- Hosts the exact same `WorkStudyOS.Shared.Routes` component inside a native `BlazorWebView`, targeting `net8.0-android` and `net8.0-ios`.
