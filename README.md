# Projeto Microsservicos

A multi-project ASP.NET Core sample for product and category management, composed of an MVC web application, a REST API, and a Duende IdentityServer application.

[![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet)](https://dotnet.microsoft.com/)
[![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Database-4169E1?logo=postgresql&logoColor=white)](https://www.postgresql.org/)
[![License: MIT](https://img.shields.io/badge/License-MIT-yellow.svg)](LICENSE.txt)

## Overview

The solution demonstrates how separate ASP.NET Core applications can work together:

- **MVC Web**: Razor views for browsing and maintaining products and categories.
- **Product API**: REST endpoints backed by Entity Framework Core and PostgreSQL.
- **Identity Server**: ASP.NET Core Identity and Duende IdentityServer configuration for local users, roles, and OAuth/OpenID Connect clients.

> **Repository status:** This project is a development/learning sample. Authentication is configured in the identity project and `[Authorize]` attributes exist on API and MVC actions, but authentication middleware and token acquisition should be reviewed and completed before production use.

## Architecture

```mermaid
flowchart LR
	Browser[Browser] --> Web[ProjetoMicrosservicos.Web\nMVC application]
	Web -->|HTTP/JSON| API[ProjetoMicrosservicos.ProductApi\nREST API]
	Web -.->|OAuth/OpenID Connect| Identity[ProjetoMicrosservicos.IdentityServer\nDuende IdentityServer]
	API --> ProductDB[(ProjMicroDB\nPostgreSQL)]
	Identity --> IdentityDB[(ProjMicroIdentityServer\nPostgreSQL)]
```

## Technology Stack

- ASP.NET Core / C# / .NET 10
- ASP.NET Core MVC and Razor views
- RESTful ASP.NET Core Web API
- Entity Framework Core 10
- PostgreSQL / Npgsql
- Duende IdentityServer ASP.NET Identity
- ASP.NET Core Identity
- AutoMapper
- OpenAPI and Swagger UI
- Bootstrap

## Project Structure

```text
Projeto microsservicos/
|-- ProjetoMicrosservicos.Web/
|   |-- Controllers/             # MVC controllers
|   |-- Models/                  # View models
|   |-- Services/                # Product API HTTP clients
|   |-- Views/                   # Razor views
|   `-- wwwroot/                 # Static assets
|-- ProjetoMicrosservicos.ProductApi/
|   |-- Controllers/             # Products and categories endpoints
|   |-- Context/                 # EF Core DbContext
|   |-- DTOs/                    # API data contracts
|   |-- Migrations/              # Product database migrations
|   |-- Models/                  # Domain models and repositories
|   `-- Services/                # Application services
|-- ProjetoMicrosservicos.IdentityServer/
|   |-- Configuration/           # Identity resources, scopes, and clients
|   |-- Data/                    # Identity user and DbContext
|   |-- Migrations/              # Identity database migrations
|   |-- SeedDatabase/            # Roles and users seed data
|   `-- Views/                   # IdentityServer and account views
`-- Projeto microsservicos.slnx
```

## Features

- Product listing and CRUD operations
- Category listing and CRUD operations
- Products associated with categories
- MVC forms for creating, updating, and deleting products
- Repository and service layers in the API
- EF Core migrations and seed data
- OpenAPI documentation in the development environment
- Duende IdentityServer resources, scopes, clients, users, and roles

## API Endpoints

Base URL in development: `https://localhost:7076`

| Method | Route | Description |
| --- | --- | --- |
| `GET` | `/api/products` | Returns all products |
| `GET` | `/api/products/{id}` | Returns a product by ID |
| `POST` | `/api/products` | Creates a product |
| `PUT` | `/api/products` | Updates a product |
| `DELETE` | `/api/products/{id}` | Deletes a product; admin role required |
| `GET` | `/api/categories` | Returns all categories |
| `GET` | `/api/categories/products` | Returns categories with products |
| `GET` | `/api/categories/{id}` | Returns a category by ID |
| `POST` | `/api/categories` | Creates a category |
| `PUT` | `/api/categories/{id}` | Updates a category |
| `DELETE` | `/api/categories/{id}` | Deletes a category; admin role required |

## Prerequisites

- [.NET SDK 10.0](https://dotnet.microsoft.com/download)
- [PostgreSQL](https://www.postgresql.org/download/) 15 or later
- Visual Studio 2026 or another C#-compatible IDE
- `dotnet-ef` for applying migrations

Install the EF CLI if it is not already available:

```bash
dotnet tool install --global dotnet-ef
```

## Database Setup

Create two PostgreSQL databases:

- `ProjMicroDB` for products and categories
- `ProjMicroIdentityServer` for users, roles, and identity data

The default connection names are configured in `appsettings.json`. Replace the credentials with your local PostgreSQL credentials or use user secrets.

Example user-secret configuration:

```bash
dotnet user-secrets init --project ProjetoMicrosservicos.ProductApi
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ProjMicroDB;Username=postgres;Password=YOUR_PASSWORD" --project ProjetoMicrosservicos.ProductApi

dotnet user-secrets init --project ProjetoMicrosservicos.IdentityServer
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=ProjMicroIdentityServer;Username=postgres;Password=YOUR_PASSWORD" --project ProjetoMicrosservicos.IdentityServer
```

Apply the existing migrations:

```bash
dotnet ef database update --project ProjetoMicrosservicos.ProductApi --startup-project ProjetoMicrosservicos.ProductApi
dotnet ef database update --project ProjetoMicrosservicos.IdentityServer --startup-project ProjetoMicrosservicos.IdentityServer
```

## Running the Applications

Open three terminals from the repository root.

### 1. Identity Server

```bash
dotnet run --project ProjetoMicrosservicos.IdentityServer --launch-profile https
```

Default HTTPS URL: `https://localhost:7142`  
Default HTTP URL: `http://localhost:5263`

### 2. Product API

```bash
dotnet run --project ProjetoMicrosservicos.ProductApi --launch-profile https
```

Default HTTPS URL: `https://localhost:7076`  
Swagger UI: `https://localhost:7076/swagger`

### 3. MVC Web Application

```bash
dotnet run --project ProjetoMicrosservicos.Web --launch-profile https
```

Default HTTPS URL: `https://localhost:7093`  
Default HTTP URL: `http://localhost:5081`

The web application's API address is `https://localhost:7076/` in `ProjetoMicrosservicos.Web/appsettings.json`. Update `ServiceUri:ProductApi` if you use different launch ports.

## Development Seed Accounts

The identity server seeds these development users when it starts:

| Username | Email | Password | Role |
| --- | --- | --- | --- |
| `admin1` | `admin1@com.br` | `Numsey#2022` | `Admin` |
| `client1` | `client1@com.br` | `Numsey#2022` | `Client` |

These credentials are for local development only. Replace or remove them before deployment.

## Identity Configuration Notes

The identity project defines:

- OpenID, email, and profile identity resources
- `read`, `write`, and `delete` API scopes
- A client-credentials client
- An authorization-code web client

Several generated or example ports and redirect URIs are present in the source. Verify `RedirectUris`, `PostLogoutRedirectUris`, the MVC launch URL, and the API authority configuration so they match before testing a complete OpenID Connect flow.

## Build

Build the complete solution:

```bash
dotnet build "Projeto microsservicos.slnx"
```

## Security Before Deployment

Before deploying this project:

- Add and configure authentication middleware for the API and web client.
- Obtain and validate access tokens instead of exposing placeholder credentials.
- Move database passwords, client secrets, and AutoMapper keys to environment variables or a secret manager.
- Replace the developer signing credential with a managed certificate or signing key.
- Replace seed passwords and restrict seed logic to development environments.
- Align IdentityServer redirect URIs and HTTPS ports.
- Enable HTTPS certificates and CORS policies appropriate to the deployment environment.

## License

This project is licensed under the [MIT License](LICENSE.txt). Note that `LICENSE.txt` contains placeholder copyright fields and should be updated with the repository owner's name and year if required.
