# Portfolio API

A RESTful backend API for managing and serving a developer portfolio, built with ASP.NET Core (.NET 9) and SQL Server. It provides endpoints for projects, skills, tech stacks, technologies, certificates, profile/CV management, GitHub integration, website/project analytics, JWT-authenticated admin operations, and contact form email delivery.

## Technologies Used

- **ASP.NET Core Web API (.NET 9)** (`net9.0`)
- **Entity Framework Core 9** & **SQL Server** (`Microsoft.EntityFrameworkCore.SqlServer`)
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

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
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

On startup, the application automatically applies pending Entity Framework Core migrations and seeds the default admin user. Once running, Swagger UI is served at the root URL (`https://localhost:5001/`).
