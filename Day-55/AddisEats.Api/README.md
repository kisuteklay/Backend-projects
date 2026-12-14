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
