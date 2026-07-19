# Unit Conversion API

A RESTful ASP.NET Core 10 Web API built using **Clean Architecture** principles to perform unit conversions for **Length**, **Weight**, and **Temperature**. This project demonstrates enterprise-level architecture, design patterns, dependency injection, validation, middleware, logging, and unit testing.

---

# Development Environment

This project was developed using:

- Visual Studio 2026
- .NET SDK 10.0.302
- ASP.NET Core 10

> **Note:** Visual Studio 2026 uses the new `.slnx` solution format by default. The application itself uses standard SDK-style `.csproj` files.
>  If using an older version of Visual Studio (such as Visual Studio 2022), a traditional `.sln` solution can be created by adding the existing projects.

---

# Project Overview

The Unit Conversion API allows users to convert values between different measurement units.

Supported conversion categories include:

- Length
- Weight
- Temperature

The application is designed following **Clean Architecture** and **SOLID Principles**, making it scalable, maintainable, and easy to extend.

---

# Features

- Clean Architecture
- SOLID Principles
- Strategy Design Pattern
- Dependency Injection
- Global Exception Handling Middleware
- FluentValidation
- Swagger / OpenAPI Documentation
- Configuration using appsettings.json
- Logging using ILogger
- XML Documentation
- Input Trimming
- Case-insensitive Unit Matching
- Unit Testing using xUnit (20+ Test Cases)

---

# Technologies Used

- .NET 10
- ASP.NET Core Web API
- C#
- xUnit
- FluentValidation
- Swagger / OpenAPI
- Microsoft Dependency Injection
- ILogger

---

# Architecture

```
                Client
                   │
                   ▼
        UnitConversion.API
   (Controllers, Middleware)
                   │
                   ▼
    UnitConversion.Application
 (Services, DTOs, Interfaces)
                   │
                   ▼
       UnitConversion.Domain
    (Enums, Exceptions)
                   ▲
                   │
 UnitConversion.Infrastructure
   (Conversion Strategies)
```

---

# Solution Structure

```
UnitConversionAPI
│
├── UnitConversion.API
│   ├── Controllers
│   ├── Middleware
│   └── Program.cs
│
├── UnitConversion.Application
│   ├── DTOs
│   ├── Interfaces
│   ├── Services
│   ├── Validators
│   └── Configuration
│
├── UnitConversion.Domain
│   ├── Enums
│   └── Exceptions
│
├── UnitConversion.Infrastructure
│   └── Strategies
│
├── UnitConversion.Tests
│   └── Unit Tests
│
└── README.md
```

---

# Design Patterns Used

## Strategy Pattern

Each conversion category is implemented as an independent strategy.

- LengthConversionStrategy
- WeightConversionStrategy
- TemperatureConversionStrategy

This makes it easy to add new conversion categories without modifying existing code.

---

## Dependency Injection

All conversion strategies are registered using the built-in Dependency Injection container.

Benefits:

- Loose coupling
- Easy testing
- Better maintainability

---

# Supported Conversions

## Length

- Meter
- Kilometer
- Feet
- Mile

## Weight

- Kilogram
- Pound

## Temperature

- Celsius
- Fahrenheit
- Kelvin

---

# API Endpoint

**Method**

```
POST
```

**Endpoint**

```
/api/conversion
```

---

# Sample Request

```json
{
  "value": 10,
  "fromUnit": "Meter",
  "toUnit": "Feet",
  "category": 1
}
```

---

# Sample Response

```json
{
  "convertedValue": 32.8084,
  "fromUnit": "Meter",
  "toUnit": "Feet",
  "category": "Length"
}
```

---

# Validation Rules

The API validates every request before processing.

- Value must be greater than zero.
- FromUnit is required.
- ToUnit is required.
- Category must be valid.

Invalid requests return a proper HTTP 400 response.

---

# Error Handling

A custom Global Exception Handling Middleware is implemented to handle application exceptions consistently.

Example response:

```json
{
  "statusCode": 400,
  "message": "Unsupported conversion.",
  "timestamp": "2026-07-19T10:30:00Z"
}
```

---

# Logging

Application logging is implemented using **ILogger** to record important application events and assist with debugging.

---

# Unit Testing

Unit tests are implemented using **xUnit**.

Test coverage includes:

- LengthConversionStrategy
- WeightConversionStrategy
- TemperatureConversionStrategy

Covered scenarios include:

- Valid conversions
- Invalid units
- Same unit conversion
- Case-insensitive input
- Trimmed input
- Exception handling
- Multiple test cases using Theory and InlineData

---

# Example Test Scenarios

✔ Meter → Feet

✔ Kilometer → Meter

✔ Kilogram → Pound

✔ Celsius → Fahrenheit

✔ Invalid Unit Exception

✔ Lowercase Input

✔ Trimmed Input

---

# Future Improvements

- JWT Authentication
- Role-Based Authorization
- Entity Framework Core
- SQL Server Integration
- Repository Pattern
- Generic Repository
- Unit of Work
- Docker Support
- Azure Deployment
- Redis Caching
- Serilog Logging
- CI/CD using GitHub Actions
- API Versioning
- Health Checks

---

# Author

**Vincent Robert Raj**

Software Developer

### Skills

- ASP.NET Core
- C#
- Azure
- REST APIs
- Clean Architecture
- SOLID Principles
- SQL Server

GitHub: https://github.com/RobertRaj13
