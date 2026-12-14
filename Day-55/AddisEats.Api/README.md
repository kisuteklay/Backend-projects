# Addis Eats API - Day 55 and Day 56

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
- Models: Domain entities
- Models/Dtos: Request and response objects
- Data: In-memory restaurant and menu data
- Program.cs: Dependency injection and middleware configuration

## Seed Data
12 restaurants across Bole, Piassa, Kazanchis and Megenagna.
Each restaurant has six menu items, giving 72 menu items.

## Route Table

| Method | Route | Constraints | Success | Failure |
|---|---|---|---|---|
| GET | /api/v1/restaurants | None | 200 | 400 for invalid query binding |
| GET | /api/v1/restaurants/{id} | id:int:min(1) | 200 | 404 |
| GET | /api/v1/restaurants/{id}/menu | id:int:min(1) | 200 | 404 |
| GET | /api/v1/orders/{id} | id:int:min(1) | 200 | 404 |
| POST | /api/v1/orders | None | 201 | 400 for invalid binding |
| PATCH | /api/v1/orders/{id}/status | id:int:min(1) | 200 | 404 |

## Restaurant Query Parameters

- area: Optional single area.
- areas: Optional repeated area values, for example areas=Bole&areas=Piassa.
- maxFeeEtb: Optional maximum delivery fee.
- page: Page number, default 1.
- limit: Page size, default 20, maximum 100.

The restaurant collection returns a PagedResult containing data, page, pageSize and total.

## Orders

POST /api/v1/orders creates an order and returns 201 Created.
CreatedAtAction provides a Location header pointing to GET /api/v1/orders/{id}.

PATCH /api/v1/orders/{id}/status updates an order status.
Order statuses are serialized as strings.

Orders are stored in memory and reset when the application restarts.

## JSON Settings

- camelCase property names.
- Null properties are omitted.
- Enums are serialized as strings.

## Route Parameter Exercise

Route parameters must match action parameter names. For example, the route token {id} binds to a method parameter named id. If the method parameter is named restaurantId instead, it does not automatically receive the route value.

## Ambiguous Route Exercise

These two templates are ambiguous because both match one URL segment:

[HttpGet("{id}")]
[HttpGet("{slug}")]

Two ways to fix the conflict:

[HttpGet("{id:int}")]
[HttpGet("by-slug/{slug}")]

Literal routes such as "featured" are preferred over parameter routes by route precedence.

## CORS

The API permits the React development frontend at:
http://localhost:5173

## Running

dotnet restore
dotnet run --urls http://localhost:5217

Swagger:
http://localhost:5217/swagger

## HTTP Requests

Use AddisEats.Api.http to execute the saved requests.
