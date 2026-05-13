# CarRentalMicroservices

Production-ready prototype for an ASP.NET Core microservices exam assignment.

## Domain
Car Rental System with three interacting services:

- **CarService** — manages cars, LINQ filtering, Redis cache, consumes booking events and updates availability.
- **BookingService** — creates bookings, validates business rules, publishes events to RabbitMQ via MassTransit.
- **IdentityService** — register/login with JWT and role-based access control.
- **ApiGateway** — single entry point via Ocelot.

## Stack

- ASP.NET Core 8
- EF Core Code First
- PostgreSQL
- RabbitMQ + MassTransit
- Redis
- Ocelot API Gateway
- Swagger/OpenAPI
- xUnit + Moq
- Docker Compose

## Run

```bash
docker-compose up --build
```

Swagger endpoints after launch:

- CarService: `http://localhost:5001/swagger`
- BookingService: `http://localhost:5002/swagger`
- IdentityService: `http://localhost:5003/swagger`
- Gateway: `http://localhost:5000`

## Demo flow

1. Register user through IdentityService.
2. Login and copy JWT token.
3. Create a car as Admin.
4. Create a booking as User.
5. BookingService publishes `BookingCreatedEvent`.
6. CarService consumes event and sets selected car as unavailable.

## Default Admin

Create admin via register endpoint with role `Admin`.

## Tests

```bash
dotnet test
```
