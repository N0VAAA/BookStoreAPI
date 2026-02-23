# BookStore API 📚

Production-ready REST API built with ASP.NET Core and Entity Framework Core.

---

## Overview

BookStore API is a clean, minimal, and extensible RESTful service designed to manage books and genres.
The project demonstrates modern backend development practices using ASP.NET Core, EF Core, and SQLite, with integrated JWT authentication and role-based authorization.

This repository represents a solid backend foundation, structured for scalability, security, and maintainability.

---

## Tech Stack

- **.NET / ASP.NET Core**
- **Entity Framework Core**
- **SQLite (development)**
- **Minimal APIs**
- **JWT Authentication**
- **Role-Based Authorization**
- **EF Core Migrations**
- **Automatic Seeding**

---

## Key Features

- CRUD operations for Books
- One-to-Many relationship (Genre → Books)
- JWT-based authentication
- Role-based authorization (Admin required for write operations)
- EF Core migrations included
- Automatic database migration at startup (development)
- Automatic seeding of:
    - Predefined Genres
    - Sample Books linked via foreign keys

- Clean separation between Entities and DTOs
- Production-ready project structure

---

## Authentication & Authorization

The API uses JWT authentication.

### Access Rules

- Public endpoints:
    - `GET /books`
    - `GET /books/{id}`
    - `GET /genres`

- Admin-only endpoints:
    - `POST /books`
    - `PUT /books/{id}`
    - `DELETE /books/{id}`

Write operations require a valid JWT containing the `admin` role.

---

### Generate an Admin Token (Development)

To test secured endpoints locally, generate a JWT using:

```bash
dotnet user-jwts create --role "admin"
```

The command will output a JWT token.

Use this token in your HTTP client:

```
Authorization: Bearer <YOUR_TOKEN>
```

This mechanism is intended for development purposes only.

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
- `POST /books` — Create a new book (Admin)
- `PUT /books/{id}` — Update an existing book (Admin)
- `DELETE /books/{id}` — Delete a book (Admin)

### Example Request Body

```json
{
	"name": "Dune",
	"author": "Frank Herbert",
	"genreId": 1,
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
- Foreign key managed automatically via EF Core conventions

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

- If no Genres exist → predefined genres are inserted
- If no Books exist → predefined books are inserted and correctly linked using GenreId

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

The architecture is structured for:

- Clean domain modeling
- Secure endpoint configuration
- Separation of concerns
- Easy extension toward production environments

---

## Production Considerations

For production environments:

- Replace SQLite with PostgreSQL or SQL Server
- Execute migrations via CI/CD pipeline
- Use a secure signing key stored in environment variables
- Implement centralized logging
- Add global exception handling middleware
- Introduce API versioning
- Add integration tests

---

## Roadmap

- Token refresh mechanism
- Claims-based authorization policies
- Pagination & filtering
- Standardized API response wrapper
- Docker support
- CI/CD pipeline
