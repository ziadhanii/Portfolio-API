# Portfolio API

**Live base URL:** https://portfolio-api-xi-five.vercel.app  
**Swagger UI:** https://portfolio-api-xi-five.vercel.app/swagger/index.html


A RESTful backend API for managing and serving a developer portfolio, built with ASP.NET Core (.NET 11) and SQL Server. It provides endpoints for projects, skills, tech stacks, technologies, certificates, profile/CV management, GitHub integration, website/project analytics, JWT-authenticated admin operations, and contact form email delivery.

## Technologies Used

- **ASP.NET Core Web API (.NET 11)** (`net11.0`)
- **Entity Framework Core 11** & **SQL Server** (`Microsoft.EntityFrameworkCore.SqlServer`)
- **ASP.NET Core Identity** & **JWT Bearer Authentication**
- **AutoMapper** for object-to-object mapping
- **FluentValidation** for request validation
- **Swashbuckle (Swagger / OpenAPI)** for interactive API documentation
- **MailKit / MimeKit** for SMTP email delivery
- **IMemoryCache** & **HttpClient** for caching and GitHub API integration

## Project Structure

```text
Portfolio-API/
├── Portfolio.sln
└── Portfolio/
    ├── Abstractions/       # Result & Error abstractions
    ├── Authentication/     # JWT provider and options
    ├── Contracts/          # Request/response contracts & validators
    ├── Controllers/        # API endpoints (Auth, Projects, Skills, Stacks, Technologies, Certificates, Profile, GitHub, Analytics, Contact)
    ├── DTOs/               # Data transfer objects
    ├── Entities/           # EF Core domain entities
    ├── Errors/             # Domain error definitions & global exception handling
    ├── Interfaces/         # Service & repository interfaces
    ├── Mapping/            # AutoMapper profiles
    ├── Models/             # Configuration models (e.g., EmailSettings)
    ├── Persistence/        # ApplicationDbContext, EF migrations, and admin seeder
    ├── Services/           # Business logic services
    ├── wwwroot/            # Uploaded images and PDFs
    ├── DependencyInjection.cs
    └── Program.cs
```

## Getting Started

### Prerequisites

- [.NET 11 SDK](https://dotnet.microsoft.com/download/dotnet/11.0)
- SQL Server instance

### Configuration

Configure the required settings in `Portfolio/appsettings.json` (or via User Secrets / environment variables):

- `ConnectionStrings:DefaultConnection` — SQL Server connection string
- `Jwt:Key` — Secret key used for signing JWT tokens
- `AllowedOrigins` — Array of allowed CORS origins
- `EmailSettings` — SMTP server configuration (`SmtpServer`, `SmtpPort`, `SmtpUsername`, `SmtpPassword`, `FromEmail`, `FromName`). Keep `SmtpPassword` out of the file: set `EmailSettings__SmtpPassword` (and `EmailSettings__SmtpUsername`) in the environment.
- `Seed:AdminPassword` — the password for the initial admin account. It is only used when the database has no users yet, and startup fails with a clear error if it is missing, so set `Seed__AdminPassword` in the environment of any deployment that points at an empty database.

### Run Locally

```bash
cd Portfolio
dotnet restore
dotnet run
```

On startup, the application automatically applies pending Entity Framework Core migrations and seeds the default admin user. Once running, Swagger UI is served at `/swagger` (`https://localhost:5001/swagger`).

## Run it with Docker

The API and its SQL Server come up together:

```bash
export SQL_PASSWORD='<sa password for the local container>'
export JWT_KEY='<signing key for the local container>'
export SEED_ADMIN_PASSWORD='<password for the seeded admin>'
docker compose up --build
```

The last two have no default on purpose: compose stops with an error if they are missing, so a stack never comes up on a password that is written in the repository.

- Swagger UI: http://localhost:8080/swagger
- SQL Server: localhost:1433 (`sa` password from `SQL_PASSWORD`, default `Portfolio!Pass123`)

The API waits for the database health check, then applies its EF Core migrations and seeds the admin user, so the first run against an empty database is all that is needed. Data lives in the `sqldata` volume.

`Portfolio/Dockerfile` is a two-stage .NET 11 build that listens on `$PORT` when the host provides one (that is how the live API runs) and on 8080 otherwise. `.github/workflows/docker.yml` builds the image, starts the stack, waits for Swagger and checks the public endpoints on every push.

## Screenshots

| API tags (1 of 2) | API tags (2 of 2) |
|:--:|:--:|
| <img src="docs/screenshots/api-tags-top.png" alt="Tag groups hold the operations: Analytics, Authentication, Certificates, Contact and more." width="420"> | <img src="docs/screenshots/api-tags-rest.png" alt="The rest of the catalogue: Profile, Projects, Skills, Stacks and Technologies." width="420"> |
