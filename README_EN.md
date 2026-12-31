# SkyRoute Logistics

[![CI](https://github.com/BilalVolkanTas/SkyRouteLogistics/actions/workflows/ci.yml/badge.svg)](https://github.com/BilalVolkanTas/SkyRouteLogistics/actions/workflows/ci.yml)

A web application for managing flights and the cargo containers assigned to them, built with ASP.NET Core MVC, Entity Framework Core and PostgreSQL. The interface is in Turkish. · [Türkçe](README.md)

![Flight board](docs/pano.png)

## Features

- Create, edit and delete flights and cargo containers
- Assign containers to flights and see the total load per flight
- REST API that serves flight data as JSON
- Form validation on the server and in the browser
- Automatic build and tests on every change (GitHub Actions)

![Cargo containers](docs/kargo.png)

## Technologies

C# · .NET 10 · ASP.NET Core MVC · Entity Framework Core · PostgreSQL · Bootstrap · xUnit

## Setup

Requires the .NET 10 SDK and PostgreSQL. The connection string is kept on your own machine with .NET User Secrets, not in `appsettings.json`.

```bash
git clone https://github.com/BilalVolkanTas/SkyRouteLogistics.git
cd SkyRouteLogistics

dotnet user-secrets init
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=skyroute;Username=postgres;Password=YOUR_PASSWORD;Port=5432"

dotnet tool install --global dotnet-ef
dotnet ef database update
dotnet run --launch-profile http
```

The application opens at `http://localhost:5089`.

## API

| Request | Description |
|---|---|
| `GET /api/flights` | All flights with container count and total load (kg) |
| `GET /api/flights/{id}` | One flight with its containers; `404` if it does not exist |

```json
[
  {
    "id": 1,
    "flightNumber": "TK1920",
    "departure": "İstanbul",
    "destination": "Londra",
    "containerCount": 2,
    "totalWeight": 2100
  }
]
```

## Tests

```bash
dotnet test tests/SkyRouteLogistics.Tests
```

## Project structure

```text
Controllers/   MVC and API controllers
Dtos/          API response models
Models/        Data models and DbContext
Migrations/    Database migrations
Views/         Razor views
tests/         xUnit tests
```

## Next steps

- User login and role-based authorization
- Filtering and pagination for flights
- Running with Docker

## License

All rights reserved. See [LICENSE](LICENSE).
