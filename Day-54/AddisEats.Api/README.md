
# Addis Eats API – Day 54

## Project Overview

Addis Eats API is an ASP.NET Core Web API built with .NET 10. This project demonstrates API development, dependency injection, service lifetimes, configuration binding, middleware, and RESTful endpoints.

## Technologies
- C#
- .NET 10
- ASP.NET Core Web API
- Dependency Injection
- Swagger / OpenAPI

# Exercises

## Exercise 1 - API Setup

- Created the AddisEats.Api project using ASP.NET Core Web API.
- Configured controller-based API development.
- Removed the default WeatherForecast example.
- Configured and accessed Swagger UI.

## Exercise 2 - Health Endpoint

- Created HealthController.
- Implemented GET `/api/v1/Health`.
- Returned the current UTC time and application environment.

## Exercise 3 - Dependency Injection

- Created the IClock interface and SystemClock implementation.
- Registered IClock in the dependency injection container.
- Injected IClock into HealthController.

## Exercise 4 - Service Lifetimes

Transient and Scoped returned different timestamps across separate HTTP requests because a new instance is created for each request.

Singleton returned the same timestamp across requests because the same instance is reused throughout the application's lifetime.

## Exercise 5 - Payment Providers

Created IPaymentProvider with TeleBirrProvider and CbeBirrProvider implementations.

Switched from TeleBirr to CBE Birr by changing one DI registration line.

## Exercise 6 - Configuration and Options

The API successfully loaded DeliveryOptions from appsettings.json using IOptions.

It returned:
- FreeAboveEtb = 1000
- DefaultFeeEtb = 50

## Exercise 7 - Missing Dependency

The error message showed that ASP.NET Core could not resolve IPaymentProvider while creating HealthController because its service registration was missing.

The registration was restored after the test.

## Exercise 8 - Middleware Order

Authentication must run before authorization because the application needs to identify the user before checking whether they have permission to access a protected resource.

The correct middleware order is:
1. UseAuthentication()
2. UseAuthorization()

# Mini-Project - Addis Eats Menu API

Implemented a menu API using ASP.NET Core controllers, dependency injection, and configuration binding.

## Features

- Retrieve all menu items.
- Filter menu items by category.
- Retrieve a menu item by ID.
- Add a new menu item.
- Validate menu prices.
- Configure the default page size through appsettings.json.

## API Endpoints

| Method | Endpoint | Description | Response |
|---|---|---|---|
| GET | `/api/v1/Menu` | Get all menu items | 200 OK |
| GET | `/api/v1/Menu?category=Traditional` | Filter by category | 200 OK |
| GET | `/api/v1/Menu/{id}` | Get item by ID | 200 OK / 404 Not Found |
| POST | `/api/v1/Menu` | Create a menu item | 201 Created / 400 Bad Request |
| GET | `/api/v1/Health` | Health check | 200 OK |

## Sample Menu Items

| ID | Name | Category | Price |
|---|---|---|---|
| 1 | Doro Wot | Traditional | 450 ETB |
| 2 | Tibs | Traditional | 550 ETB |
| 3 | Cheese Burger | Fast Food | 350 ETB |
| 4 | Pizza | Fast Food | 600 ETB |

## Validation

- Menu prices must be greater than zero.
- Prices use the decimal data type.
- New menu items receive automatically assigned IDs.
- Successful creation returns a Location header.
- Nonexistent menu items return 404 Not Found.
- Invalid prices return 400 Bad Request.

## Testing

All menu endpoints were tested successfully using Swagger:

- GET all menu items – 200 OK.
- GET an existing menu item – 200 OK.
- GET a nonexistent item – 404 Not Found.
- POST a valid menu item – 201 Created.
- POST an item with an invalid price – 400 Bad Request.

## Running the Project

```bash
dotnet restore
dotnet build
dotnet run
```

Open Swagger:

`http://localhost:5093/swagger`

## Project Structure

```text
AddisEats.Api/
├── Controllers/
│   ├── HealthController.cs
│   └── MenuController.cs
├── Models/
│   ├── DeliveryOptions.cs
│   ├── MenuItem.cs
│   └── MenuOptions.cs
├── Services/
│   ├── IClock.cs
│   ├── SystemClock.cs
│   ├── IPaymentProvider.cs
│   ├── TeleBirrProvider.cs
│   ├── CbeBirrProvider.cs
│   ├── IMenuService.cs
│   └── MenuService.cs
├── Program.cs
├── appsettings.json
└── README.md
```

## Author

Kisanet Teklay
