# Addis Eats API - Day 55

ASP.NET Core Web API capstone project.

## Technology
- C#
- ASP.NET Core Web API
- .NET 10
- In-memory data storage
- Dependency Injection
- Swagger
- REST API

## Project Structure

- Controllers: HTTP endpoints
- Services: Business logic and interfaces
- Models: Domain entities and DTOs
- Models/Dtos: HTTP response objects
- Data: In-memory data and seed records
- Program.cs: Dependency injection and middleware configuration

## Seed Data

12 restaurants across four Addis Ababa areas:
- Bole
- Piassa
- Kazanchis
- Megenagna

Each restaurant has six menu items, giving 72 menu items.

## Endpoints

### 1. Get all restaurants

GET /api/v1/restaurants

Query parameters:
- area: Optional restaurant area
- page: Page number, default 1
- limit: Number of results, default 20, maximum 100

Success: 200 OK.

### 2. Get restaurant by ID

GET /api/v1/restaurants/{id}

Success: 200 OK.
Failure: 404 Not Found.

### 3. Get restaurant menu

GET /api/v1/restaurants/{id}/menu

Query parameter:
- category: Optional menu category.

Success: 200 OK, including an empty array when the restaurant exists but has no menu items.
Failure: 404 Not Found when the restaurant does not exist.

## Architecture

Controllers delegate to services.
Services work with entities.
Controllers map entities to DTOs before returning responses.

OwnerPhone and CommissionRate are private domain fields and are never returned by the API.

IRestaurantService is registered as scoped.
The in-memory data store is registered as singleton.

## CORS

The API permits the React development frontend at:

http://localhost:5173

## Running

From the project directory:

dotnet restore
dotnet run --urls http://localhost:5217

Swagger:

http://localhost:5217/swagger

## HTTP Requests

Use AddisEats.Api.http to execute the saved API requests.
