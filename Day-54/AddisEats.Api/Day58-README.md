Day 58 - Validation and Error Handling
Implemented
- Data annotations for order input validation.
- Ethiopian mobile number validation: 09, 07, +2519, and +2517 formats.
- ETB amount validation: positive values with at most two decimal places.
- IValidatableObject cross-field validation for scheduled orders.
- Result<T> and Error types for expected business-rule failures.
- Order service computes subtotal, delivery fee, and total on the server.
- Global exception middleware returns ProblemDetails with a trace ID.
- Validation errors use HTTP 400 and VALIDATION_FAILED.
Business-rule response codes
- RESTAURANT_NOT_FOUND: 404
- RESTAURANT_CLOSED: 409
- CUSTOMER_ORDER_LIMIT: 409
- MENU_ITEM_NOT_IN_RESTAURANT: 422
Testing
Use Day58-tests.http with the REST Client extension in Visual Studio Code.
The sample project has one in-memory restaurant (ID 1), four in-memory menu items,
and a delivery fee of 50 ETB.
Important
This is a learning implementation using in-memory data. Orders are not persisted
after the application stops. The restaurant-closed branch is included as an
example business rule and is currently set to open.
