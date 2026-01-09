# Rate Limiter Service — README

## 📝 Overview

The **Rate Limiter Service** is a lightweight microservice built using **.NET 8**. It determines whether a request from a user should be **allowed** or **blocked** based on configurable rate limit rules.

The service implements the **Sliding Window Log** algorithm and uses **in-memory storage**, with clean architecture design to easily swap storage implementations (e.g., Redis) in the future.

---

## 🏛 Architecture

```
RateLimiter.Api            → API Layer (Controllers, Program.cs)
RateLimiter.Core           → Business Logic (Algorithms, Interfaces)
RateLimiter.Infrastructure → Storage and DI setup
RateLimiter.Tests          → xUnit Test Project
```

### Why this architecture?

* Clear separation of concerns
* Easily testable
* Storage and algorithms are replaceable
* Designed for scaling and maintainability

---

## ⚙️ Setup & Run Instructions

### 1. Clone the Repository

```
git clone https://github.com/taradeajay/RateLimiterService.git
cd RateLimiterService
```

### 2. Build the Project

```
dotnet build
```

### 3. Run the API

```
cd src/RateLimiter.Api
dotnet run
```

The API will run at:

```
https://localhost:64749  
```

---

## 🔌 API Documentation

### POST /RateLimit/check

#### Request Body

```json
{
  "userId": "user1"
}
```

#### Success Response (200 OK)

```json
{
  "allowed": true,
  "message": "OK"
}
```

#### Failure Response (429 Too Many Requests)

```json
{
  "allowed": false,
  "message": "Too Many Requests"
}
```

---

## 🧠 Rate Limiting Algorithm: Sliding Window Log

The Sliding Window Log algorithm works by:

1. Storing timestamps for every request by a user
2. Removing timestamps older than the configured window
3. Counting remaining timestamps
4. Allowing or blocking based on the configured limits

### Benefits

* Accurate and fair
* Avoids burst problem
* Works well in distributed environments
* Easy to implement and test

---

## 🧰 Configuration

Located in `appsettings.json`:

```json
"RateLimit": {
  "AllowedRequests": 100,
  "WindowInSeconds": 60
}
```

Configuration is injected using `IOptionsMonitor`, enabling real-time updates without restarts.

---

## 🗄 Storage Layer

Current implementation uses:

```
Dictionary<string, List<DateTime>>
```

### Pros

* Fast
* Simple
* No external dependencies

### Cons

* Does not work in multi-instance deployments
* Memory usage increases with traffic

---

## 🧪 Testing

Run tests:

```
dotnet test
```

The test project contains:

* Unit tests for algorithm
* Fake `IOptionsMonitor`
* In-memory store
* Tests for first request, limit reached, cleanup behavior

---

## 🌍 Distributed System Considerations

For scaling across multiple servers or containers, replace in-memory storage with **Redis** using Sorted Sets.

### Redis Approach Example

* Key: `rate:user:<id>`
* Store timestamps as scores
* Remove old timestamps with `ZREMRANGEBYSCORE`
* Count requests with `ZCOUNT`

This makes the service horizontally scalable and production-ready.

---

## 🚀 Future Improvements

* Add Redis implementation
* Add Swagger/OpenAPI documentation
* Add Dockerfile
* Add metrics (Prometheus)
* Add authentication or API keys
* Add per-user or per-role rate limits
* Add rate-limit response headers (`X-RateLimit-Remaining`)

---

## 🎉 Conclusion

This service demonstrates:

* Clean architecture
* Proper separation of concerns
* Sliding Window Log algorithm
* Configurable and testable design
* Extendable for distributed systems

The project is scalable, testable, and follows modern .NET best practices.
