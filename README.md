# Hotel Booking API

A REST API for managing hotel rooms and bookings, built with **ASP.NET Core 8**, **Entity Framework Core** and **SQL Server**, structured with **Clean Architecture**.

## Features
- Create and list rooms, and search rooms that are free for given dates and guest count
- Create a booking with automatic price calculation (nights x price per night)
- Double-booking protection: overlapping stays on the same room are rejected (back-to-back stays are allowed)
- Cancel a booking, which frees the room again
- Consistent error responses (`ProblemDetails`): 400 business rule, 404 not found, 409 conflict
- Swagger UI, Docker support, unit tests, GitHub Actions CI

## Architecture
```
src/
  HotelBooking.Domain          Entities and business rules (no dependencies)
  HotelBooking.Application     Use cases, DTOs, repository interfaces
  HotelBooking.Infrastructure  EF Core DbContext and repository implementations
  HotelBooking.Api             Controllers, middleware, composition root
tests/
  HotelBooking.Tests           xUnit tests for the booking use cases
```
Dependencies point inward: Api -> Infrastructure -> Application -> Domain. Business rules live in the domain (`Booking.Create`, `Booking.Cancel`), and the database is hidden behind interfaces (SOLID: dependency inversion, with dependency injection).

## Run with Docker
```bash
docker compose up --build
```
Open http://localhost:8080/swagger

## Run locally
Requires the .NET 8 SDK and a SQL Server instance (adjust `ConnectionStrings:Default` in `appsettings.json`).
```bash
dotnet run --project src/HotelBooking.Api
dotnet test
```

## Example
```bash
# create a room
curl -X POST http://localhost:8080/api/rooms -H "Content-Type: application/json" \
  -d '{"number":"101","capacity":2,"pricePerNight":100}'

# find available rooms
curl "http://localhost:8080/api/rooms/available?checkIn=2027-01-10&checkOut=2027-01-13&guests=2"

# book a room
curl -X POST http://localhost:8080/api/bookings -H "Content-Type: application/json" \
  -d '{"roomId":"<ROOM_ID>","guestName":"Ali","guests":2,"checkIn":"2027-01-10","checkOut":"2027-01-13"}'
```

## Known limitations / next steps
- The overlap check and the insert are not in one atomic operation, so two simultaneous requests could both pass. A production version should use a serializable transaction or a database constraint.
- The schema is created with `EnsureCreated`; switch to EF Core migrations for real deployments.
- No authentication yet (JWT would be the next addition).
- Integration tests against a real SQL Server (e.g. Testcontainers) are not included.
