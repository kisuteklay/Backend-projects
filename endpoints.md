
# Addis Eats API – Endpoint Design

**API Version:** v1  
**Base URL:** https://api.addiseats.et

## 1. Restaurants and Menus

| No. | Method | Endpoint | Purpose | Success Code | Failure Code |
|---|---|---|---|---|---|
| 1 | GET | /api/v1/restaurants?area=Bole&page=1 | Get restaurants filtered by area | 200 | 400 |
| 2 | GET | /api/v1/restaurants/14 | Get details of a restaurant | 200 | 404 |
| 3 | GET | /api/v1/restaurants/14/menu | Get all menu items of a restaurant | 200 | 404 |
| 4 | GET | /api/v1/restaurants/14/menu/7 | Get details of a menu item | 200 | 404 |
| 5 | POST | /api/v1/restaurants/14/menu | Add a new menu item | 201 | 400 |

## 2. Orders

| No. | Method | Endpoint | Purpose | Success Code | Failure Code |
|---|---|---|---|---|---|
| 6 | POST | /api/v1/orders | Create a new customer order | 201 | 400 |
| 7 | GET | /api/v1/orders/91 | Get details of an order | 200 | 404 |
| 8 | GET | /api/v1/orders?status=Placed&page=1 | Get and filter customer orders | 200 | 400 |
| 9 | PATCH | /api/v1/orders/91/status | Update an order status | 200 | 409 |
| 10 | DELETE | /api/v1/orders/91 | Cancel an order | 204 | 409 |

## 3. Payments

| No. | Method | Endpoint | Purpose | Success Code | Failure Code |
|---|---|---|---|---|---|
| 11 | POST | /api/v1/payments/telebirr | Initiate a TeleBirr payment | 201 | 503 |
| 12 | GET | /api/v1/payments/91 | Check payment status | 200 | 404 |

## 4. Authentication

| No. | Method | Endpoint | Purpose | Success Code | Failure Code |
|---|---|---|---|---|---|
| 13 | POST | /api/v1/auth/register | Register a new customer account | 201 | 409 |
| 14 | POST | /api/v1/auth/login | Log in and receive an access token | 200 | 401 |
| 15 | POST | /api/v1/auth/refresh | Refresh an access token | 200 | 401 |

## 5. Notes

- GET retrieves information.
- POST creates a new resource or initiates an action.
- PATCH updates part of an existing resource.
- DELETE removes or cancels a resource.
- 200 OK means the request succeeded.
- 201 Created means a new resource was created.
- 204 No Content means the request succeeded without a response body.
- 400 Bad Request means the request contains invalid input.
- 401 Unauthorized means authentication is missing or invalid.
- 404 Not Found means the requested resource does not exist.
- 409 Conflict means the request conflicts with the current resource state.
- 503 Service Unavailable means a required external service is unavailable.
