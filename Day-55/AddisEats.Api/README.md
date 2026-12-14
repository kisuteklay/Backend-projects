# Addis Eats API – Day 55, 56 and 57

ASP.NET Core Web API capstone project built with C# and .NET 10.

## Technology
- C# and ASP.NET Core Web API
- .NET 10
- In-memory data storage
- Dependency Injection
- Swagger / OpenAPI
- REST API

## Project Structure
- Controllers: HTTP endpoints
- Services: Business logic
- Models: Domain entities
- Models/Dtos: Request and response objects
- Data: Seed data
- Program.cs: Dependency injection and middleware

## Seed Data
12 restaurants across Bole, Piassa, Kazanchis and Megenagna.
Each restaurant has six menu items (72 total).

## 1. API Route Specification

| Method | Path | Purpose | Success | Failures |
|---|---|---|---|---|
| GET | /api/v1/restaurants | List, filter and paginate restaurants | 200 | 400 |
| GET | /api/v1/restaurants/{id} | Get one restaurant | 200 | 404 |
| GET | /api/v1/restaurants/{id}/menu | Get restaurant menu | 200 | 404 |
| GET | /api/v1/orders/{id} | Get one order | 200 | 404 |
| POST | /api/v1/orders | Create an order | 201 | 400, 404, 409, 422 |
| PATCH | /api/v1/orders/{id}/status | Update order status | 200 | 404, 409 |

The last two routes in the instructor's wider specification,
DELETE /api/v1/orders/{id} and POST /api/v1/auth/login, are not
implemented in this project yet. They are not claimed as working endpoints.

## 2. Route Naming Rules

- Use nouns, not action verbs.
- Use plural collection names: /restaurants and /orders.
- Use lowercase paths.
- Use hyphens for multiword resource names.
- Put resource identifiers in the path.
- Put optional filters in query parameters.
- Avoid deeply nested routes.
- Use the HTTP method to describe the operation.

Current paths follow these conventions.

## 3. Path Parameters and Query Parameters

Path parameters identify a specific resource:
- /restaurants/{id}
- /orders/{id}

Query parameters filter or control collections:
- area=Bole
- areas=Bole&areas=Piassa
- maxFeeEtb=100
- page=1
- limit=20

The restaurant endpoint supports pagination. Page defaults to 1.
Limit defaults to 20 and is restricted to a maximum of 100.

Unknown query parameters are ignored. This follows the current
ASP.NET Core model-binding behavior. Known parameters are bound
to the query model.

## 4. HTTP Method Properties

| Method | Safe? | Idempotent? | Typical purpose |
|---|---|---|---|
| GET | Yes | Yes | Read resources |
| POST | No | No | Create resources |
| PUT | No | Yes | Replace a resource |
| PATCH | No | Usually | Partially update a resource |
| DELETE | No | Yes | Remove a resource |

## 5. HTTP Status Code Decisions

| Status | Meaning | API use |
|---|---|---|
| 200 | OK | Successful read or update with response body |
| 201 | Created | Successful order creation |
| 204 | No Content | Successful deletion with no response body |
| 400 | Bad Request | Invalid request or query binding |
| 401 | Unauthorized | Missing or invalid authentication |
| 403 | Forbidden | Authenticated user lacks permission |
| 404 | Not Found | Requested resource does not exist |
| 409 | Conflict | Operation conflicts with current resource state |
| 422 | Unprocessable Content | Syntactically valid but semantically invalid data |
| 500 | Internal Server Error | Unexpected server failure |

An empty restaurant collection returns 200 with an empty collection,
not 404. Invalid client input should not produce 500.

## 6. Error Catalogue

| Error code | HTTP status | Meaning |
|---|---:|---|
| VALIDATION_FAILED | 400 | Request validation failed |
| INVALID_QUERY | 400 | Query parameter is invalid |
| AUTHENTICATION_REQUIRED | 401 | Authentication is required |
| ACCESS_FORBIDDEN | 403 | User is not allowed to perform this action |
| RESTAURANT_NOT_FOUND | 404 | Restaurant does not exist |
| ORDER_NOT_FOUND | 404 | Order does not exist |
| ORDER_STATUS_CONFLICT | 409 | Requested status change conflicts with current status |
| ORDER_ALREADY_DELIVERED | 409 | Delivered order cannot be changed |
| AMOUNT_INVALID | 422 | Amount is outside permitted business rules |
| INTERNAL_ERROR | 500 | Unexpected server error |

These codes document the intended error contract. Consistent
ProblemDetails responses and validation are part of Day 58.

## 7. HTTP Method and Resource Design

Prefer:
- POST /orders instead of POST /createOrder
- GET /restaurants/14 instead of GET /getRestaurantById?id=14
- PATCH /orders/91/status instead of POST /updateOrderStatus

The resource is expressed as a noun. The HTTP method expresses the action.

## 8. REST, GraphQL and gRPC

| Technology | Best use | Reason |
|---|---|---|
| REST | Public mobile API | Standard HTTP methods, simple URLs and broad client support |
| gRPC | Internal service-to-service communication | Contract-first communication and generated clients |
| GraphQL | Dashboard requiring six resources | Clients can request exactly the fields and resources they need |

REST is suitable for the public mobile API because it is widely supported.
gRPC is suitable for internal services because it provides strongly
defined contracts and efficient communication.
GraphQL is suitable for a dashboard that needs several related resources
because it can reduce over-fetching and multiple round trips.

## 9. Practice: Rewriting 12 Poorly Designed Routes

These are practice examples, not routes supplied by the instructor.

| Poor design | Improved REST design | Rule |
|---|---|---|
| GET /getRestaurants | GET /restaurants | No action verbs |
| POST /createRestaurant | POST /restaurants | POST creates a resource |
| GET /getRestaurantById?id=5 | GET /restaurants/5 | ID belongs in path |
| GET /listOrders | GET /orders | Use collection nouns |
| POST /createOrder | POST /orders | Avoid action in path |
| POST /updateOrderStatus/5 | PATCH /orders/5/status | Use PATCH for partial update |
| GET /getMenuItems/5 | GET /restaurants/5/menu-items | Use resource naming |
| GET /searchRestaurants/Bole | GET /restaurants?area=Bole | Filters belong in query |
| DELETE /removeOrder/9 | DELETE /orders/9 | DELETE expresses removal |
| GET /Restaurant/5 | GET /restaurants/5 | Lowercase plural collection |
| GET /restaurants/5/getMenu | GET /restaurants/5/menu | Avoid action verbs |
| POST /orders/5/cancelOrder | PATCH /orders/5/status | Update resource state |

## 10. Current Order Behavior

- POST /api/v1/orders creates an order.
- Successful creation returns 201 Created.
- CreatedAtAction provides a Location header.
- GET /api/v1/orders/{id} retrieves an order.
- PATCH /api/v1/orders/{id}/status updates order status.
- Orders are held in memory and reset when the application restarts.

## 11. JSON Settings

- camelCase property names.
- Null properties are omitted.
- Enums are serialized as strings.

## 12. Previous Routing Exercises

Route parameters must match action parameter names.
For example, {id} binds to an action parameter named id.

Ambiguous route examples:
- [HttpGet("{id}")]
- [HttpGet("{slug}")]

Possible fixes:
- [HttpGet("{id:int}")]
- [HttpGet("by-slug/{slug}")]

Literal routes such as "featured" take precedence over parameter routes.

## 13. CORS

The API permits the React development frontend at:
http://localhost:5173

## 14. Running the Project

```bash
dotnet restore
dotnet run --urls http://localhost:5217
```

Swagger:
http://localhost:5217/swagger

Use AddisEats.Api.http to execute saved HTTP requests.

## Day 57 Design Decisions

- Existing API paths use REST resource naming.
- Restaurant filtering and pagination use query parameters.
- Unknown query parameters are ignored.
- Collection page size is capped at 100.
- 201 is used for resource creation.
- 204 is the intended response for successful deletion with no body.
- The current project does not yet implement DELETE or authentication.
- Error catalogue documents the intended contract; Day 58 implements
  consistent validation and structured error responses.

---

# Day 59 - Middleware

## Custom middleware

Three custom middleware components are implemented:

1. **ExceptionHandlingMiddleware** - copied from the completed Day 58 implementation. It catches unhandled exceptions and returns ProblemDetails.
2. **CorrelationIdMiddleware** - accepts X-Correlation-Id or generates a GUID. It sets HttpContext.TraceIdentifier and returns the ID in the response header. A logging scope makes the ID available to downstream log events.
3. **RequestTimingMiddleware** - logs HTTP method, path, response status and elapsed milliseconds. Requests taking more than 1000 ms are logged as Warning.

## API key branch

ApiKeyMiddleware protects the `/admin` branch only.

Header: `X-Admin-Api-Key`

Development default key: `dev-admin-key`

The middleware returns 401 and stops the branch when the key is missing or invalid. With a valid key, the request continues to the branch endpoint.

For production, configure a secure key outside source control.

## Audit action filter

AuditActionFilter implements IActionFilter and is registered globally for MVC actions.

It logs the selected action name, bound action arguments and result status. It is a filter because it needs MVC action metadata and bound arguments, which ordinary middleware does not have.

## Middleware lifetime

Convention-based middleware is constructed once when the application starts. Do not inject scoped services such as IOrderService into its constructor.

Safe pattern for a scoped dependency:

`public async Task InvokeAsync(HttpContext context, IOrderService orders)`

The service is resolved for the current request. The three middleware components in this project use only safe constructor dependencies.

## Final pipeline order

| Order | Component | Reason |
|---|---|---|
| 1 | Exception handling | Catches downstream failures |
| 2 | Correlation ID | Identifies the request before logging |
| 3 | Request timing | Measures downstream execution |
| 4 | HTTPS redirection | Redirects HTTP requests |
| 5 | Swagger | Development API documentation |
| 6 | CORS | Applies the frontend policy |
| 7 | Routing | Selects the matching endpoint |
| 8 | Rate limiting (commented) | Planned for Day 63 |
| 9 | Authentication (commented) | Planned for Day 61 |
| 10 | Authorization (commented) | Planned for Day 62 |
| 11 | MapControllers | Executes controller endpoints |

The admin branch is separately protected by ApiKeyMiddleware.

## Exercise observations and limitations

- Correlation IDs are accepted from the request header or generated when missing.
- The timing middleware logs status and elapsed time, and uses Warning above 1000 ms.
- The admin branch short-circuits with 401 when the API key is invalid.
- Scoped services must be injected into InvokeAsync, not a convention middleware constructor.
- The main project does not yet configure authentication or a protected endpoint. Therefore the deliberately reversed authentication/authorization experiment has not been executed. The correct order when those components are introduced is authentication before authorization.
- No scoped service is injected into a middleware constructor in this project.
- No exception filter is added; global exception handling remains centralized in middleware.

## Admin branch examples

Missing or invalid API key:

`GET /admin` -> 401 Unauthorized

Valid development API key:

`GET /admin` with `X-Admin-Api-Key: dev-admin-key` -> 200 OK

## Day 59 completion

Custom middleware, the audit action filter and the ordered pipeline are implemented. Authentication, authorization and rate limiting remain commented until their assigned course days.

---

# Day 60 - Logging and API Documentation

## Structured logging

The API uses ILogger<T> with structured logging and named placeholders.

Logging levels:
- Default: Information
- Microsoft.AspNetCore: Warning
- Microsoft.EntityFrameworkCore: Warning
- AddisEats: Debug

OrderService logs successful order placement using the order ID, restaurant ID, and area. Sensitive information is excluded.

## Request logging and correlation

- CorrelationIdMiddleware adds a correlation ID to the logging scope and response header.
- RequestTimingMiddleware logs request duration and warns when a request takes longer than one second.
- AuditActionFilter logs action execution and result status without recording sensitive request data.
- ExceptionHandlingMiddleware logs unhandled exceptions.

## Logging and privacy policy

Logs must not contain passwords, API keys, tokens, full phone numbers, connection strings, payment details, home addresses, or complete request bodies.

Expected logging levels:
- Successful requests and order placement: Information
- Validation or business-rule rejection: Information
- Slow requests and payment declines: Warning
- External dependency failures and unhandled exceptions: Error
- Database unavailability: Critical

## Swagger and OpenAPI

- Title: Addis Eats API
- Version: v1
- XML documentation comments enabled
- Endpoint tags and response type annotations configured

Swagger UI: /swagger

OpenAPI JSON: /swagger/v1/swagger.json

## Exporting the OpenAPI document

The generated specification is saved at docs/openapi.json.

To export it again while the API is running:

`powershell
Invoke-WebRequest -Uri "http://localhost:5217/swagger/v1/swagger.json" -OutFile "docs/openapi.json"
