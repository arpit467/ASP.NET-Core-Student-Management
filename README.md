# Student Management REST API

[![.NET 10](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![Entity Framework Core](https://img.shields.io/badge/EF%20Core-10.0-512BD4)](https://learn.microsoft.com/ef/core/)
[![Swagger / OpenAPI](https://img.shields.io/badge/OpenAPI-Swagger-85EA2D?logo=swagger&logoColor=black)](https://swagger.io/)
[![xUnit](https://img.shields.io/badge/Tested%20with-xUnit-blue)](https://xunit.net/)

A production-ready, clean-architecture RESTful Web API for managing student records, built with **ASP.NET Core (.NET 10)**, **Entity Framework Core 10**, and **PostgreSQL**.

Designed following industry best practices: Separation of Concerns, DTO mapping, asynchronous programming, unique constraints, indexed query optimization, global exception handling via RFC 7807 `ProblemDetails`, pagination, filtering, searching, sorting, and full xUnit automated test coverage.

---

## Table of Contents

- [Key Features](#key-features)
- [Technology Stack](#technology-stack)
- [Architecture & Design Principles](#architecture--design-principles)
- [Project Structure](#project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started & Installation](#getting-started--installation)
  - [1. Clone Repository](#1-clone-repository)
  - [2. Configure PostgreSQL Database](#2-configure-postgresql-database)
  - [3. Apply Migrations](#3-apply-migrations)
  - [4. Run the Application](#4-run-the-application)
- [API Documentation & Endpoints](#api-documentation--endpoints)
  - [Endpoints Overview](#endpoints-overview)
  - [Query Parameters (GET /api/students)](#query-parameters-get-apistudents)
  - [Sample Requests & Responses](#sample-requests--responses)
- [Swagger UI](#swagger-ui)
- [Running Automated Tests](#running-automated-tests)
- [Environment Configuration & Security](#environment-configuration--security)
- [License](#license)

---

## Key Features

- **Full Student CRUD Lifecycle:** Complete endpoints to create, read, update, and delete student entities.
- **Data Transfer Objects (DTOs):** Strict separation between domain entities and API contracts.
- **Model Validation:** Input validation using Data Annotations (`[Required]`, `[EmailAddress]`, `[StringLength]`, `[Range]`).
- **Duplicate Email Prevention:** Business logic and database unique constraints prevent duplicate email registrations with case-insensitive checks.
- **Pagination, Search, Filtering & Sorting:**
  - Paged responses (`PageNumber`, `PageSize`, `TotalCount`, `TotalPages`, `HasPreviousPage`, `HasNextPage`).
  - Search across student names and emails.
  - Case-insensitive filtering by enrolled course.
  - Multi-column sorting (`id`, `name`, `email`, `course`) in ascending or descending order.
- **Read-Only Performance Optimization:** Efficient read operations utilizing EF Core's `.AsNoTracking()`.
- **Database Indexing:** Indexed columns (`Email` unique index, `Course` index, `Name` index) for low-latency queries.
- **Global Exception Handling:** Custom middleware catching domain exceptions (`NotFoundException`, `ConflictException`) and returning standardized RFC 7807 `application/problem+json` responses without exposing internal stack traces.
- **Interactive Swagger / OpenAPI:** Interactive API documentation with XML descriptions, query parameter examples, and response schemas.
- **Comprehensive Test Suite:** 27 automated unit and service tests using **xUnit** and EF Core In-Memory provider.

---

## Technology Stack

| Layer | Technology |
| :--- | :--- |
| **Framework** | ASP.NET Core Web API (.NET 10) |
| **Language** | C# 14 / .NET 10 |
| **ORM** | Entity Framework Core 10 |
| **Database Driver** | Npgsql.EntityFrameworkCore.PostgreSQL |
| **Database** | PostgreSQL |
| **API Docs** | Swashbuckle / OpenAPI (Swagger UI) |
| **Testing** | xUnit, Microsoft.EntityFrameworkCore.InMemory |

---

## Architecture & Design Principles

The application adheres to clean separation of responsibilities:

```
┌──────────────────────────────────────────────┐
│            HTTP Clients / Swagger            │
└──────────────────────┬───────────────────────┘
                       │ HTTP Requests
┌──────────────────────▼───────────────────────┐
│     Middleware Pipeline (Global Errors)     │
└──────────────────────┬───────────────────────┘
                       │
┌──────────────────────▼───────────────────────┐
│           Controllers Layer                  │
│       (HTTP Routing, DTO Binding)            │
└──────────────────────┬───────────────────────┘
                       │ DTOs
┌──────────────────────▼───────────────────────┐
│             Services Layer                   │
│ (Business Rules, Conflict Validation, Logic) │
└──────────────────────┬───────────────────────┘
                       │ Entities
┌──────────────────────▼───────────────────────┐
│              Data Layer                      │
│     (AppDbContext, EF Core, Indexes)         │
└──────────────────────┬───────────────────────┘
                       │ SQL
┌──────────────────────▼───────────────────────┐
│          PostgreSQL Database                 │
└──────────────────────────────────────────────┘
```

- **Controllers:** Handle HTTP transport, route parameter binding, and return appropriate status codes (`200 OK`, `201 CreatedAtAction`, `204 NoContent`).
- **Services:** Encapsulate business logic, unique email verification, query building, and throw domain-specific exceptions.
- **DTOs:** Define strict request/response payloads to avoid exposing internal entity state or mass-assignment vulnerabilities.
- **Middleware:** Catches unhandled and domain exceptions uniformly, writing structured JSON responses.

---

## Project Structure

```text
StudentManagementApi/
│
├── Controllers/
│   └── StudentsController.cs            # RESTful API endpoints with Swagger docs
├── Data/
│   └── AppDbContext.cs                  # EF Core DbContext with entity configurations & indexes
├── DTOs/
│   ├── CreateStudentDto.cs              # Request payload for creating a student
│   ├── UpdateStudentDto.cs              # Request payload for updating a student
│   ├── StudentDto.cs                    # Response payload for student data
│   ├── StudentQueryParameters.cs        # Search, filter, sorting, and pagination parameters
│   └── PagedResponse.cs                 # Generic paginated wrapper
├── Exceptions/
│   ├── NotFoundException.cs             # 404 domain exception
│   └── ConflictException.cs             # 409 domain exception (duplicate records)
├── Middleware/
│   └── ExceptionHandlingMiddleware.cs   # Global RFC 7807 ProblemDetails error handler
├── Migrations/
│   ├── 20261024193226_InitialCreate.cs
│   └── 20261130125206_AddConstraintsAndIndexes.cs
├── Models/
│   └── Student.cs                       # Student entity model
├── Properties/
│   └── launchSettings.json              # Local development profiles & ports
├── tests/
│   └── StudentManagementApi.Tests/
│       ├── StudentServiceTests.cs       # Service layer & business logic test suite
│       ├── StudentsControllerTests.cs   # Controller unit test suite
│       └── DtoValidationTests.cs        # Model validation and parameter bound tests
├── appsettings.json                     # Application configuration
├── appsettings.Development.json         # Development configuration
├── Program.cs                           # Composition root & middleware pipeline
├── StudentManagementApi.csproj          # Project dependencies & build configuration
├── StudentManagementApi.http            # HTTP scratchpad for manual testing
├── StudentManagementApi.sln             # Solution linking API and Test projects
├── .gitignore                           # Git ignore rules
└── README.md                            # Documentation
```

---

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) or later
- [PostgreSQL](https://www.postgresql.org/download/) (v14 or later) installed and running locally or via Docker
- An IDE such as Visual Studio 2024+, Visual Studio Code (with C# Dev Kit), or JetBrains Rider

---

## Getting Started & Installation

### 1. Clone Repository

```bash
git clone https://github.com/arpit467/ASP.NET-Core-Student-Management.git
cd StudentManagementApi
```

### 2. Configure PostgreSQL Database

Update the connection string in `appsettings.json` or supply it via an environment variable:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=StudentManagementDb;Username=postgres;Password=your_password"
  }
}
```

> **Security Tip:** For production or local development, avoid committing real passwords. You can supply the connection string via environment variable:
> ```bash
> export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=StudentManagementDb;Username=postgres;Password=your_password"
> ```
> Or in PowerShell:
> ```powershell
> $env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=StudentManagementDb;Username=postgres;Password=your_password"
> ```

### 3. Apply Migrations

To apply EF Core migrations and automatically create the database and tables:

```bash
dotnet ef database update
```

*(If `dotnet-ef` CLI tool is not installed globally, install it using `dotnet tool install --global dotnet-ef`)*

### 4. Run the Application

```bash
dotnet run
```

The application will start on:
- HTTP: `http://localhost:5120`
- HTTPS: `https://localhost:7150`

---

## API Documentation & Endpoints

### Endpoints Overview

| Method | Endpoint | Description | Status Codes |
| :--- | :--- | :--- | :--- |
| `GET` | `/api/students` | Retrieve paginated, searchable, filtered, sorted students | `200 OK`, `400 Bad Request` |
| `GET` | `/api/students/{id}` | Retrieve a student by their unique ID | `200 OK`, `404 Not Found` |
| `POST` | `/api/students` | Register a new student | `201 Created`, `400 Bad Request`, `409 Conflict` |
| `PUT` | `/api/students/{id}` | Update student information | `200 OK`, `400 Bad Request`, `404 Not Found`, `409 Conflict` |
| `DELETE`| `/api/students/{id}` | Delete a student record | `204 NoContent`, `404 Not Found` |

### Query Parameters (GET /api/students)

| Parameter | Type | Default | Description |
| :--- | :--- | :--- | :--- |
| `pageNumber` | integer | `1` | Page number to retrieve (>= 1) |
| `pageSize` | integer | `10` | Records per page (1 to 100) |
| `search` | string | `null` | Case-insensitive substring search matching Name or Email |
| `course` | string | `null` | Exact course filter (case-insensitive) |
| `sortBy` | string | `id` | Column to sort by (`id`, `name`, `email`, `course`) |
| `sortDescending` | boolean | `false`| Sort in descending order (`true` or `false`) |

---

### Sample Requests & Responses

#### 1. Create a Student
**Request:**
```http
POST /api/students
Content-Type: application/json

{
  "name": "Jane Doe",
  "email": "jane.doe@example.com",
  "course": "Computer Science"
}
```

**Response (`201 Created`):**
```json
{
  "id": 1,
  "name": "Jane Doe",
  "email": "jane.doe@example.com",
  "course": "Computer Science"
}
```

#### 2. Get Students (Paginated)
**Request:**
```http
GET /api/students?pageNumber=1&pageSize=10&search=Jane&sortBy=name&sortDescending=false
Accept: application/json
```

**Response (`200 OK`):**
```json
{
  "items": [
    {
      "id": 1,
      "name": "Jane Doe",
      "email": "jane.doe@example.com",
      "course": "Computer Science"
    }
  ],
  "pageNumber": 1,
  "pageSize": 10,
  "totalCount": 1,
  "totalPages": 1,
  "hasPreviousPage": false,
  "hasNextPage": false
}
```

#### 3. Duplicate Email Error Response
**Response (`409 Conflict`):**
```json
{
  "type": null,
  "title": "Resource Conflict",
  "status": 409,
  "detail": "A student with email 'jane.doe@example.com' already exists.",
  "instance": "/api/students"
}
```

---

## Swagger UI

When running in `Development` mode, open your browser and navigate to:

👉 **[http://localhost:5120/swagger](http://localhost:5120/swagger)**

The interactive Swagger documentation allows exploring endpoint schemas, reviewing parameters, and executing sample requests directly.

---

## Running Automated Tests

The solution includes automated unit, validation, and database service tests covering all CRUD operations, constraints, error handling, filtering, sorting, and pagination.

To execute the test suite:

```bash
dotnet test
```

### Test Coverage Highlights:
- **`StudentServiceTests`:** Tests student creation, duplicate email validation, get by ID, update conflicts, soft/hard deletion, course filtering, search, sorting, and pagination logic against EF Core In-Memory database.
- **`StudentsControllerTests`:** Tests HTTP action results (`OkObjectResult`, `CreatedAtActionResult`, `NoContentResult`).
- **`DtoValidationTests`:** Validates data annotation rules (`[Required]`, `[EmailAddress]`, length boundaries, page size clamping).

---

## Environment Configuration & Security

- **Database Credentials:** Stored via `ConnectionStrings:DefaultConnection`. Never commit production passwords into version control.
- **Exception Sanitization:** In production environments, stack traces and low-level database details are concealed; generic messages conforming to RFC 7807 are returned to callers.
- **Input Sanitization:** All text inputs are trimmed and validated before persistence.

---

## License

This project is licensed under the [MIT License](LICENSE).
