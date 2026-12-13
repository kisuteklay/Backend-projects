# Addis Eats API

## Exercise 4 - Service Lifetimes

Transient and Scoped returned different timestamps across separate HTTP requests because a new instance is created for each request.

Singleton returned the same timestamp across requests because the same instance is reused throughout the application's lifetime.

## Exercise 5 - Payment Providers
Switched from TeleBirr to CBE Birr by changing one DI registration line.

## Exercise 6 - Configuration and Options
The API successfully loaded DeliveryOptions from appsettings.json using IOptions.
It returned FreeAboveEtb = 1000 and DefaultFeeEtb = 50.

## Exercise 7 - Missing Dependency
The error message showed that ASP.NET Core could not resolve IPaymentProvider while creating HealthController because its service registration was missing.
## Exercise 8 - Middleware Order

Authentication must run before authorization because the application needs to identify the user before checking whether they have permission to access a protected resource.