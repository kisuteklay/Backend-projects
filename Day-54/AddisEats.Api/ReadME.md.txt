## Exercise 4 - Service Lifetimes

Transient and Scoped returned different timestamps across separate HTTP requests because a new instance is created for each request.

Singleton returned the same timestamp across requests because the same instance is reused throughout the application's lifetime.