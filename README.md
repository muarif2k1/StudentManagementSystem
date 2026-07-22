# Student Management System

A production-style **Student Management System** built with **ASP.NET Core 8 Web API**, using clean layered
architecture, JWT authentication, global exception handling, Serilog logging, Swagger documentation, and a
basic **React** front-end. Includes unit tests and optional Docker support.

---

## 1. Architecture

The solution follows a **layered architecture** with clear separation of concerns:

```
StudentManagementSystem/
├── src/
│   ├── StudentManagementSystem.API             → Controllers, middleware, Program.cs (composition root)
│   ├── StudentManagementSystem.Core             → Entities, DTOs, interfaces, custom exceptions (no dependencies)
│   ├── StudentManagementSystem.Infrastructure   → EF Core DbContext, entity configurations, repositories
│   └── StudentManagementSystem.Service          → Business logic, validation, AutoMapper, JWT token generation
├── tests/
│   └── StudentManagementSystem.Tests            → xUnit unit tests (services, repository, validators)
├── client/                                      → React UI (login + student CRUD)
├── docker-compose.yml                           → SQL Server + API + React, one command spin-up
└── README.md
```

**Request flow:** `Controller → Service (business rules + validation) → Repository (EF Core) → SQL Server`

### Key design decisions

| Concern | Implementation |
|---|---|
| Authentication | JWT Bearer tokens (`/api/auth/login`), seeded admin user, BCrypt password hashing |
| Authorization | `[Authorize]` on all `StudentsController` endpoints |
| Validation | FluentValidation on all write DTOs, wired into the service layer |
| Error handling | Custom `ExceptionHandlingMiddleware` maps domain exceptions → consistent JSON + correct HTTP status |
| Logging | Serilog → console + rolling daily file (`Logs/log-.txt`), plus a request-timing middleware |
| API docs | Swagger / OpenAPI with a JWT "Authorize" button |
| Data access | Repository pattern + EF Core, soft-delete, unique email index, pagination/search/sort |
| Response shape | Every endpoint returns a uniform `ApiResponse<T>` envelope (`success`, `message`, `data`, `errors`) |

---

## 2. Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB, a full instance, or the Docker container below)
- [Node.js 18+](https://nodejs.org/) and npm (for the React client)
- Visual Studio 2022 (17.8+) or VS Code
- Docker Desktop (optional, only needed for the Docker workflow)

---

## 3. Running the API (Visual Studio)

1. Unzip the project and open **`StudentManagementSystem.sln`** in Visual Studio.
2. Let Visual Studio / NuGet restore all packages (or run `dotnet restore` from the root — see §4).
3. Update the connection string in `src/StudentManagementSystem.API/appsettings.json` if you're not using the
   default SQL Server credentials:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost,1433;Database=StudentManagementDb;User Id=sa;Password=Your_password123;TrustServerCertificate=True;"
   }
   ```
4. Set **StudentManagementSystem.API** as the startup project (right-click → *Set as Startup Project*).
5. Press **F5** / **Ctrl+F5**. The app creates the database and seeds a demo admin user automatically on
   first run (see §6), then opens Swagger at `https://localhost:5001/swagger`.

## 3b. Running the API (command line)

```bash
cd StudentManagementSystem
dotnet restore
dotnet build
dotnet run --project src/StudentManagementSystem.API
```

The API listens on `http://localhost:5000` (and `https://localhost:5001` if using the `https` launch profile).
Swagger UI opens automatically in Development at `/swagger`.

> **About the database schema:** this template creates the schema via `EnsureCreated()` on startup so it works
> out of the box without requiring the `dotnet-ef` tool. For a real project, switch to proper migrations:
> ```bash
> dotnet tool install --global dotnet-ef
> dotnet ef migrations add InitialCreate -p src/StudentManagementSystem.Infrastructure -s src/StudentManagementSystem.API
> dotnet ef database update -p src/StudentManagementSystem.Infrastructure -s src/StudentManagementSystem.API
> ```
> and change `db.Database.EnsureCreated()` to `db.Database.Migrate()` in `Program.cs`.

---

## 4. Authentication

A demo admin user is seeded automatically:

| Username | Password |
|---|---|
| `admin` | `Admin@123` |

**Login:**
```
POST /api/auth/login
{
  "username": "admin",
  "password": "Admin@123"
}
```

Response contains a `token` — pass it as `Authorization: Bearer <token>` on every `/api/students/*` request
(or click **Authorize** in Swagger and paste `Bearer <token>`).

> ⚠️ Before deploying anywhere real, change `Jwt:Key` in `appsettings.json` to a long random secret (32+
> characters) and never commit real secrets — use `dotnet user-secrets` or environment variables instead.

---

## 5. API Endpoints

| Method | Route | Description | Auth |
|---|---|---|---|
| POST | `/api/auth/login` | Authenticate and receive a JWT | Anonymous |
| GET | `/api/students` | List students (supports `pageNumber`, `pageSize`, `searchTerm`, `course`, `sortBy`, `sortDescending`) | Bearer |
| GET | `/api/students/{id}` | Get a single student | Bearer |
| POST | `/api/students` | Create a student | Bearer |
| PUT | `/api/students/{id}` | Update a student | Bearer |
| DELETE | `/api/students/{id}` | Soft-delete a student | Bearer |
| GET | `/health` | Health check | Anonymous |

Every response is wrapped as:
```json
{
  "success": true,
  "message": "Request successful",
  "data": { },
  "errors": null
}
```

---

## 6. Running the React client

```bash
cd client
npm install
cp .env.example .env       # adjust REACT_APP_API_BASE_URL if needed
npm start
```

The app runs at `http://localhost:3000`, logs in against `/api/auth/login`, and provides a full CRUD UI
(search, pagination, add, edit, delete) for students.

> Make sure `AllowedOrigins` in `appsettings.json` includes `http://localhost:3000` (it does by default) so
> CORS allows the React app to call the API.

---

## 7. Running tests

```bash
dotnet test
```

Covers:
- `StudentService` business logic (create/update/delete/get, validation, conflict, not-found)
- `StudentRepository` against an EF Core in-memory database (filtering, pagination, soft delete)
- FluentValidation rules for `CreateStudentDto`

---

## 8. Running everything with Docker (optional)

```bash
docker compose up --build
```

This starts three containers:
- `sqlserver` — SQL Server 2022
- `api` — the ASP.NET Core Web API on `http://localhost:5000`
- `client` — the React app served by nginx on `http://localhost:3000`

Stop with `docker compose down` (add `-v` to also remove the SQL Server data volume).

---

## 9. Project structure reference

```
src/StudentManagementSystem.Core
├── Entities/            Student, User
├── DTOs/                StudentDto, CreateStudentDto, UpdateStudentDto, Login*, ApiResponse<T>
├── Interfaces/          IStudentRepository, IStudentService, ITokenService, IAuthService
├── Exceptions/          NotFoundException, ValidationException, ConflictException, UnauthorizedAppException
└── Common/              PagedResult<T>, StudentQueryParameters

src/StudentManagementSystem.Infrastructure
├── Data/                AppDbContext, entity configurations (Fluent API, seed data)
└── Repositories/        StudentRepository (pagination, search, sort, soft delete)

src/StudentManagementSystem.Service
├── Services/            StudentService, AuthService, TokenService
├── Validators/          FluentValidation rules
└── Mapping/              AutoMapper profile

src/StudentManagementSystem.API
├── Controllers/         AuthController, StudentsController
├── Middleware/           ExceptionHandlingMiddleware, RequestLoggingMiddleware
└── Program.cs            DI, JWT, Swagger, Serilog, CORS, health checks
```

---

## 10. Security notes

- Passwords are hashed with BCrypt — never stored or logged in plain text.
- JWT tokens are signed with HMAC-SHA256 and validated for issuer, audience, lifetime, and signature.
- The exception middleware never leaks stack traces or internal details outside of Development.
- All `/api/students/*` endpoints require a valid bearer token.
- CORS is locked down to an explicit allow-list of origins (configurable via `AllowedOrigins`).
- Emails are unique (enforced both by a DB index and a service-layer check) to prevent duplicate records.


## Screenshots

### API (Swagger)
| Endpoint | Screenshot |
|---|---|
| Login API | ![Login API](screenshots/api/login.jpg) |
| GET API | ![GET API](screenshots/api/get_all_students.jpg) |
| GET Students by ID | ![GET STUDENT BY ID](screenshots/api/get_student_by_id.jpg) |
| POST API | ![POST API](screenshots/api/add_student.jpg) |
| PUT API | ![PUT API](screenshots/api/update_student.jpg) |
| DELETE API | ![DELETE API](screenshots/api/delete_student.jpg) |

### UI
| Page | Screenshot |
|---|---|
| Login | ![Login Page](screenshots/ui/login.jpg) |
| Dashboard | ![Students Page](screenshots/ui/dashboard.jpg) |