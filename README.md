# Portfolio API

**Live base URL:** https://portfolio-api-xi-five.vercel.app  
**Swagger UI:** https://portfolio-api-xi-five.vercel.app/swagger/index.html


A RESTful backend API for managing and serving a developer portfolio, built with ASP.NET Core (.NET 10) and SQL Server. It provides endpoints for projects, skills, tech stacks, technologies, certificates, profile/CV management, GitHub integration, website/project analytics, JWT-authenticated admin operations, and contact form email delivery.

## Technologies Used

- **ASP.NET Core Web API (.NET 10)** (`net10.0`)
- **Entity Framework Core 10** & **SQL Server** (`Microsoft.EntityFrameworkCore.SqlServer`)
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

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- SQL Server instance

### Configuration

Configure the required settings in `Portfolio/appsettings.json` (or via User Secrets / environment variables):

- `ConnectionStrings:DefaultConnection` — SQL Server connection string
- `Jwt:Key` — Secret key used for signing JWT tokens
- `AllowedOrigins` — Array of allowed CORS origins
- `EmailSettings` — SMTP server configuration (`SmtpServer`, `SmtpPort`, `SmtpUsername`, `SmtpPassword`, `FromEmail`, `FromName`)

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
docker compose up --build
```

- Swagger UI: http://localhost:8080/swagger
- SQL Server: localhost:1433 (`sa` password from `SQL_PASSWORD`, default `Portfolio!Pass123`)

The API waits for the database health check, then applies its EF Core migrations and seeds the admin user, so the first run against an empty database is all that is needed. Data lives in the `sqldata` volume.

`Portfolio/Dockerfile` is a two-stage .NET 10 build that listens on `$PORT` when the host provides one (that is how the live API runs) and on 8080 otherwise. `.github/workflows/docker.yml` builds the image, starts the stack, waits for Swagger and checks the public endpoints on every push.

## Screenshots

| API tags (1 of 2) | API tags (2 of 2) |
|:--:|:--:|
| <img src="docs/screenshots/api-tags-top.png" alt="Tag groups hold the operations: Analytics, Authentication, Certificates, Contact and more." width="420"> | <img src="docs/screenshots/api-tags-rest.png" alt="The rest of the catalogue: Profile, Projects, Skills, Stacks and Technologies." width="420"> |
