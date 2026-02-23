# BookStore API 📚

Production-ready REST API built with ASP.NET Core and Entity Framework Core.

---

## Overview

BookStore API is a clean, minimal, and extensible RESTful service designed to manage books and genres.
The project demonstrates modern backend development practices using ASP.NET Core, EF Core, and SQLite, with a clear architecture ready to evolve toward authentication, authorization, and production-grade deployment.

This repository represents a solid backend foundation, structured for scalability and maintainability.

---

## Tech Stack

- **.NET / ASP.NET Core**
- **Entity Framework Core**
- **SQLite (development)**
- **Minimal APIs**
- **EF Core Migrations**
- **Automatic Seeding**

---

## Key Features

- CRUD operations for Books
- One-to-Many relationship (Genre → Books)
- EF Core migrations included
- Automatic database migration at startup (development)
- Automatic seeding of:
    - Predefined Genres
    - Sample Books linked via foreign keys

- Clean separation between Entities and DTOs
- Production-ready project structure

---

## Getting Started

### Prerequisites

- .NET SDK (same major version as defined in the project)

Verify installation:

```bash
dotnet --info
```

### Run Locally

Restore dependencies:

```bash
dotnet restore
```

Apply migrations:

```bash
dotnet ef database update --project BookStore.Api
```

Run the application:

```bash
dotnet run --project BookStore.Api
```

The SQLite database will be created automatically if it does not exist.

---

## API Endpoints

Base URL:

```
http://localhost:<port>
```

### Books

- `GET /books` — Retrieve all books
- `GET /books/{id}` — Retrieve a book by ID
- `POST /books` — Create a new book
- `PUT /books/{id}` — Update an existing book
- `DELETE /books/{id}` — Delete a book

### Example Request Body

```json
{
	"name": "Dune",
	"author": "Frank Herbert",
	"genre": "ScienceFiction",
	"price": 14.99,
	"releaseDate": "1965-08-01"
}
```

---

## Database Design

### Entities

- **Book**
    - Id (PK)
    - Name
    - Author
    - GenreId (FK)
    - Price
    - ReleaseDate

- **Genre**
    - Id (PK)
    - Name

### Relationships

- One Genre → Many Books
- Foreign key managed automatically via EF Core conventions.

---

## Migrations

Create a migration:

```bash
dotnet ef migrations add <MigrationName> --project BookStore.Api
```

Apply migrations:

```bash
dotnet ef database update --project BookStore.Api
```

---

## Seeding Strategy

On first startup:

- If no Genres exist → predefined genres are inserted.
- If no Books exist → predefined books are inserted and correctly linked using GenreId.

This guarantees a usable development environment immediately after cloning the repository.

---

## Project Structure

```
BookStore.Api/
 ├── Dtos/
 ├── Entities/
 ├── Data/
 ├── Migrations/
 ├── Program.cs
```

The architecture is intentionally structured for:

- Clear domain modeling
- Future authentication integration (JWT)
- Validation layer integration
- Clean separation of concerns

---

## Production Considerations

For production environments:

- Replace SQLite with PostgreSQL or SQL Server
- Execute migrations via CI/CD pipeline
- Add JWT authentication and role-based authorization
- Implement input validation (FluentValidation / DataAnnotations)
- Add logging and centralized error handling
- Introduce API versioning
- Add integration tests

---

## Roadmap

- JWT Authentication
- Role-based Authorization
- Pagination & Filtering
- Standardized API responses
- Docker support
- CI/CD pipeline

---
