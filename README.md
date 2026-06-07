# GameStore Fullstack

A full stack school project built with React frontend, ASP.NET Core Web API backend, Entity Framework Core, SQL Server/SQL Express and xUnit tests.

## Project structure

```text
GameStoreFullstack/
  backend/
    GameStore.Api/        # ASP.NET Core Web API
    GameStore.Tests/      # xUnit tests for services
  frontend/               # React frontend
```

## Requirements covered

- Public GitHub repository with README.
- Monorepo with frontend and backend in the same repository.
- React frontend with CRUD, navigation and basic error handling.
- .NET Web API with Controllers and Services.
- No CQRS and no MediatR.
- Two entities: Category and Product.
- One-to-many relation: one Category has many Products.
- Dependency Injection through interfaces.
- Repository pattern and generic repository.
- Entity Framework Core with SQL Server/SQL Express connection string.
- Async/await in API, services and repositories.
- DTOs for requests and responses.
- Separate xUnit test project with project reference to backend.
- Services tested by mocking repository interfaces with NSubstitute.
- At least 7 unit tests with Arrange-Act-Assert comments.

## Backend setup

Open a terminal in `backend/GameStore.Api` and run:

```bash
dotnet restore
dotnet run
```

Default API URL:

```text
https://localhost:7019
```

Swagger:

```text
https://localhost:7019/swagger
```

The database is created automatically with `EnsureCreatedAsync()` when the API starts.

Default connection string in `appsettings.json` uses SQL Server LocalDB:

```text
Server=(localdb)\\mssqllocaldb;Database=GameStoreDb;Trusted_Connection=True;TrustServerCertificate=True;
```

If you use SQL Express instead, change it to something like:

```text
Server=.\\SQLEXPRESS;Database=GameStoreDb;Trusted_Connection=True;TrustServerCertificate=True;
```

## Frontend setup

Open a terminal in `frontend` and run:

```bash
npm install
npm run dev
```

Default frontend URL:

```text
http://localhost:5173
```

## Tests

Open a terminal in `backend/GameStore.Tests` and run:

```bash
dotnet test
```

## Suggested commit messages

Use at least 5 commits, for example:

1. `Initial project structure`
2. `Add domain models and database context`
3. `Add repositories and services`
4. `Add controllers and DTOs`
5. `Add React CRUD frontend`
6. `Add xUnit tests with NSubstitute`
7. `Update README with setup instructions`
