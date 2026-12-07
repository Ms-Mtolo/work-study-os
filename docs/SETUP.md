# Local Development Setup (Visual Studio 2022 + .NET 8 + MySQL)

> **Transparency Note (Rule 10):** This cloud workspace does not have the `.NET 8 SDK`, `MAUI workloads`, or `MySQL` installed, so the skeleton has been authored cleanly by hand and has **not yet been compiled or executed here**. Follow the steps below on your local machine to verify the build, database migration, and unit tests.

---

## 1. Prerequisites on Your Machine

1. **Visual Studio 2022 (17.10 or newer)** with two workloads checked in the Visual Studio Installer:
   - **ASP.NET and web development**
   - **.NET Multi-platform App UI development** (installs Android & iOS MAUI workloads)
2. **.NET 8 SDK** (`dotnet --version` should report `8.0.x`).
3. **MySQL 8.0+** running locally (or Azure Database for MySQL). Create an empty database:
   ```sql
   CREATE DATABASE workstudyos CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci;
   ```

---

## 2. Configure Secrets Safely (Never Commit Passwords)

Instead of putting real credentials in `appsettings.json`, use **.NET User Secrets** inside `src/WorkStudyOS.API`:

```bash
cd src/WorkStudyOS.API
dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:Default" "Server=localhost;Port=3306;Database=workstudyos;User=root;Password=YOUR_MYSQL_PASSWORD;"
dotnet user-secrets set "Jwt:SigningKey" "REPLACE_WITH_AT_LEAST_32_RANDOM_CHARACTERS_SECRET_KEY"
```

---

## 3. Create & Apply the Initial MySQL Database Migration

Install the EF Core CLI tool once if you don't have it yet, then generate the initial schema (`AspNetUsers`, `Subjects`, `Topics`, `Assessments`, `AvailabilityBlocks`, `WorkSchedules`, `StudySessions`, `StudyProgress`):

```bash
dotnet tool install --global dotnet-ef --version 8.*

dotnet ef migrations add InitialCreate \
  --project src/WorkStudyOS.Infrastructure \
  --startup-project src/WorkStudyOS.API

dotnet ef database update \
  --project src/WorkStudyOS.Infrastructure \
  --startup-project src/WorkStudyOS.API
```

---

## 4. Build & Run the Tests

Run the unit tests (pure C# scheduling engine — no database required):

```bash
dotnet test tests/WorkStudyOS.UnitTests
```

Run the API health-check integration test:

```bash
dotnet test tests/WorkStudyOS.IntegrationTests
```

---

## 5. Run Web + API Together in Visual Studio

1. Open `WorkStudyOS.sln` in Visual Studio 2022.
2. Right-click the Solution in Solution Explorer → **Configure Startup Projects…** → select **Multiple startup projects**:
   - Set `WorkStudyOS.API` to **Start** (`http://localhost:5100/swagger`)
   - Set `WorkStudyOS.Web` to **Start** (`http://localhost:5200`)
3. Press **F5** to launch both!
4. To test mobile later, switch the startup project to `WorkStudyOS.Maui` and pick an Android Emulator or iOS Simulator.
