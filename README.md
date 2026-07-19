# Unit Conversion API

## Overview

The Unit Conversion API is a RESTful ASP.NET Core Web API built using Clean Architecture principles.

It allows users to convert values between different measurement units such as:

- Length
- Weight
- Temperature

The project demonstrates enterprise-level architecture, design patterns, dependency injection, validation, middleware, logging, and unit testing.

---

## Features

- Clean Architecture
- Strategy Pattern
- Dependency Injection
- Custom Exception Handling Middleware
- FluentValidation
- Swagger/OpenAPI
- Configuration using appsettings.json
- Logging using ILogger
- Unit Testing with xUnit
- Case-insensitive Unit Conversion
- XML Documentation

---

## Technologies Used

- .NET 10
- ASP.NET Core Web API
- C#
- xUnit
- FluentValidation
- Swagger/OpenAPI

---

## Solution Structure

UnitConversion.API

- Controllers
- Middleware

UnitConversion.Application

- DTOs
- Interfaces
- Services
- Validators
- Configuration

UnitConversion.Domain

- Enums
- Exceptions

UnitConversion.Infrastructure

- Conversion Strategies

UnitConversion.Tests

- Unit Tests

---

## Supported Conversions

### Length

- Meter
- Kilometer
- Feet
- Mile

### Weight

- Kilogram
- Pound

### Temperature

- Celsius
- Fahrenheit
- Kelvin

---

## API Endpoint

POST

```
/api/conversion
```

---

## Sample Request

```json
{
    "value": 10,
    "fromUnit": "Meter",
    "toUnit": "Feet",
    "category": 1
}
```

---

## Sample Response

```json
{
    "convertedValue": 32.8084,
    "fromUnit": "Meter",
    "toUnit": "Feet",
    "category": "Length"
}
```

---

## Validation Rules

- Value must be greater than zero.
- FromUnit is required.
- ToUnit is required.
- Category must be valid.

---

## Unit Tests

The project contains unit tests for:

- LengthConversionStrategy
- WeightConversionStrategy
- TemperatureConversionStrategy

---

## Future Improvements

- JWT Authentication
- Entity Framework Core
- SQL Server Integration
- Docker Support
- CI/CD Pipeline
- Serilog Logging
- Global Exception Handling using ProblemDetails
- API Versioning

---

## Author

Vincent Robert Raj

Software Developer | ASP.NET Core | C# | Azure
