# ExpenseTracker API

Personal expense tracking REST API built with ASP.NET Core, Entity Framework Core, SQL Server and JWT Authentication.

## Application Overview

![Swagger UI](Screenshots/screenshot01.png)

## Features

- User registration
- User login with JWT authentication
- Password hashing
- Expense CRUD operations
- Category CRUD operations
- User-owned expenses
- API responses based on DTOs
- Swagger / OpenAPI documentation
- Demo data seeding

## Technologies

- ASP.NET Core 8
- Entity Framework Core
- SQL Server LocalDB
- JWT Authentication
- Swagger / OpenAPI

## Architecture

The project follows an architecture based on:

- Controllers
- Services
- DTOs
- Entities
- Entity Framework Core
- SQL Server

## Getting Started

### Required

Make sure the following components are installed:

- Visual Studio 2022
- .NET 8 SDK
- SQL Server LocalDB

### Setup

#### 1. Download or clone the repository

You can either download the project as a ZIP file from GitHub or clone the repository using Git.

#### 2. Create the database

Run the following command in Package Manager Console:

```powershell
Update-Database
```

This will create the database and apply all Entity Framework Core migrations.

#### 3. Run the application

Start the project from Visual Studio or run:

```bash
dotnet run
```

#### 4. Open Swagger

Open:

```text
https://localhost:<port>/swagger
```

#### 5. Log in using one of the demo accounts

| Email | Password |
|---------|---------|
| user1@example.com | password |
| user2@example.com | password |
| user3@example.com | password |

#### 6. Authorize requests

1. Log in using:

```http
POST /api/UserAuthentication/login
```

2. Copy the returned JWT token.
3. Click **Authorize** in Swagger.
4. Enter:

```text
Bearer YOUR_TOKEN
```

5. Confirm authorization.

You can now access protected endpoints.

## Data Ownership

Expenses are associated with authenticated users.

Each user can:

- View only their own expenses
- Create their own expenses
- Update only their own expenses
- Delete only their own expenses

## Learning Objectives

This project was created to practice:

- ASP.NET Core Web API
- SQL Server
- JWT Authentication and Authorization
- DTO Mapping
- REST API Design
- Entity Relationships
