# Clinic Space

Clinic Space is an internal NHS web application that allows authorized staff to request
clinical areas and enables authorised admin staff to review and manage those
requests.

The repository contains two applications:

- `clinic-space-client`: a React and TypeScript frontend
- `ClinicSpaceService`: an ASP.NET Core backend API

The frontend sends authenticated HTTP requests to the backend. The backend
stores application data in PostgreSQL, issues JWT bearer tokens, applies
business rules, and sends status notifications by email.

## Backend service

The backend is built with .NET 9 and follows a layered architecture:

| Project | Responsibility |
| --- | --- |
| `ClinicSpace.API` | HTTP controllers, authentication, middleware, and API startup |
| `ClinicSpace.Application` | Business services, DTOs, interfaces, and notifications |
| `ClinicSpace.Domain` | Domain entities and enums |
| `ClinicSpace.Infrastructure` | EF Core persistence, PostgreSQL repositories, migrations, and SMTP |

### Backend features

- JWT login and bearer-token authentication
- User, region, site, building, and budget management
- Clinical space request creation and retrieval
- Admin request approval and rejection
- Status notes and action history
- Email notifications when a request status changes
- Scalar and Swagger/OpenAPI documentation in Development
- Centralised API exception handling

## Frontend integration

The React client runs at `http://localhost:3000` and proxies `/api` requests to
`http://localhost:5190`. The frontend sends the JWT in the `Authorization` header
and receives JSON responses from the API.

Main backend areas used by the frontend:

| API area | Purpose |
| --- | --- |
| `/api/v1/user/login` | Authenticate and receive a JWT |
| `/api/v1/space-request` | Create and retrieve requests |
| `/api/v1/space-request/all` | Retrieve all requests for admin users |
| `/api/v1/location` | Load regions and location data |
| `/api/v1/budget` | Load available budgets |

## Prerequisites

- .NET 9 SDK
- Node.js and npm
- PostgreSQL
- Docker, if using smtp4dev for local email

## Running locally

### 1. Configure the backend

The API reads its database connection and JWT settings from configuration.
Create appropriate Development settings for:

- `ConnectionStrings:ClinicSpaceDB`
- `Jwt:Issuer`
- `Jwt:Audience`
- `Jwt:SigningKey`
- `Jwt:TokenLifetimeMinutes`

The JWT signing key must contain at least 32 UTF-8 bytes.

The backend project is available at:

```text
ClinicSpaceService/src/ClinicSpace.API
```

### 2. Apply database migrations

From the repository root:

```bash
cd ClinicSpaceService
dotnet ef database update --project src/ClinicSpace.Infrastructure --startup-project src/ClinicSpace.API
```

### 3. Start the backend

```bash
cd ClinicSpaceService
dotnet run --project src/ClinicSpace.API
```

The API listens on `http://localhost:5190` by default.

In Development, API documentation is available from:

- Scalar: `http://localhost:5190/scalar/v1`
- Swagger UI: `http://localhost:5190/swagger`

### 4. Start the frontend

In a second terminal:

```bash
cd clinic-space-client
npm install
npm start
```

Open `http://localhost:3000`.

### 5. Optional local email server

```bash
docker compose up -d smtp4dev
```

The smtp4dev web interface runs at `http://localhost:5000`, and SMTP is exposed
on port `2525`.

## Build and test

Build the backend solution:

```bash
dotnet build ClinicSpaceService/ClinicSpaceService.sln
```

Create a frontend production build:

```bash
cd clinic-space-client
npm run build
```
### 6. Database

Clinic Space uses PostgreSQL through Entity Framework Core and the Npgsql provider. The `ClinicSpaceDbContext` manages users, budgets, regions, sites, buildings, clinical-space requests, and request statuses. 

Requests reference a requester, 
building, and budget; status records link decisions to requests and acting users. EF Core migrations define and update the database schema.