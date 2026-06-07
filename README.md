# GameStoreFullstack

GameStoreFullstack is a full stack application built with React as frontend and ASP.NET Core Web API as backend. The project is built as a monorepo with both frontend and backend in the same GitHub repository.

## Technologies

* React
* Vite
* ASP.NET Core Web API
* .NET 9
* Entity Framework Core
* SQL Server / SQL Express LocalDB
* xUnit
* NSubstitute

## Project structure

* `frontend` contains the React frontend.
* `backend/GameStore.Api` contains the ASP.NET Core Web API.
* `backend/GameStore.Tests` contains the xUnit test project.

## Features

The application is a simple GameStore system with two entities:

* Category
* Product

A Category can have many Products, which creates a one-to-many relationship.

The frontend supports CRUD functionality:

* Show products and categories
* Create products and categories
* Update products and categories
* Delete products and categories
* Basic navigation between Products and Categories
* Basic error handling if the API is not available

## Backend architecture

The backend uses a layered structure:

* Domain layer for entities
* Application layer for DTOs and services
* Infrastructure layer for database context and repositories
* API layer for controllers

The backend includes:

* Controllers
* Services
* DTOs for requests and responses
* Interfaces for services and repositories
* Dependency Injection
* Repository Pattern
* Generic Repository
* Entity Framework Core
* SQL Server / SQL Express connection string
* Async/await

CQRS and MediatR are not used.

## Running the backend

Navigate to the backend API project:

cd backend/GameStore.Api

Run the API:

dotnet run --launch-profile https

Swagger should be available at:

https://localhost:7019/swagger

## Running the frontend

Navigate to the frontend project:

cd frontend

Install dependencies:

npm.cmd install

Run the frontend:

npm.cmd run dev

The frontend should be available at:

http://localhost:5173

## Running tests

Run the tests from the root folder:

dotnet test backend/GameStore.Tests/GameStore.Tests.csproj

The test project uses xUnit and NSubstitute. Services are tested by mocking repository interfaces.

## GitHub and commits

The project is submitted as a public GitHub repository. The repository contains both frontend and backend in the same monorepo and has more than five commits with clear commit messages.
