# Unit Conversion API

A RESTful ASP.NET Core 10 Web API built using **Clean Architecture** principles to perform unit conversions for **Length**, **Weight**, and **Temperature**. The project demonstrates enterprise-level architecture, SOLID principles, design patterns, dependency injection, validation, middleware, logging, and unit testing.

---

# Development Environment

This project was developed using:

- Visual Studio 2026

- .NET SDK 10.0.302

- ASP.NET Core 10
> **Note:** Visual Studio 2026 uses the newer `.slnx` solution format by default. The application itself is built using standard SDK-style `.csproj` files. If using Visual Studio 2022 or an older version, a traditional solution can be created by adding the existing projects to a new solution.

---

# Project Overview

The Unit Conversion API allows users to convert values between different measurement units.

Supported conversion categories include:

- Length

- Weight

- Temperature

The project follows **Clean Architecture** and **SOLID Principles**, making it easy to maintain, extend, and test.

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

- Case-insensitive Unit Conversion

- Input Trimming

- Unit Testing using xUnit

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

# Running the Project Locally

## Prerequisites

Install the following:

- .NET 10 SDK

- Visual Studio 2026 (Recommended)

Clone the repository:

```bash

git clone https://github.com/RobertRaj13/UnitConversionAPI.git

```

Navigate to the project folder:

```bash

cd UnitConversionAPI

```

### Option 1 - Visual Studio 2026 (Recommended)

1. Open **UnitConversion.slnx**

2. Restore NuGet packages (if prompted)

3. Set **UnitConversion.API** as the Startup Project

4. Press **F5** or click **Run**

Swagger will open at:

```
https://localhost:7090/swagger

```

or

```
http://localhost:5025/swagger

```

depending on the selected launch profile.

---

### Option 2 - Visual Studio 2022 or Older

Visual Studio 2022 does not natively support the newer `.slnx` solution format.

To run the project:

1. Create a new **Blank Solution**.

2. Add the existing projects:

   - UnitConversion.API

   - UnitConversion.Application

   - UnitConversion.Domain

   - UnitConversion.Infrastructure

   - UnitConversion.Tests

3. Set **UnitConversion.API** as the Startup Project.

4. Restore NuGet packages.

5. Build and Run.

The application code is fully compatible because it uses standard SDK-style `.csproj` files. Only the solution container format differs.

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

│   ├── appsettings.json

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

This follows the **Open/Closed Principle**, allowing new conversion types to be added without modifying existing code.

---

## Dependency Injection

The application uses the built-in Dependency Injection container to register all conversion strategies and services.

Benefits include:

- Loose coupling

- Better maintainability

- Improved testability

- Easier future extension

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

Every request is validated before processing.

Validation includes:

- Value must be greater than zero.

- FromUnit is required.

- ToUnit is required.

- Category must be valid.

Invalid requests return an HTTP **400 Bad Request** response.

---

# Error Handling

A custom **Global Exception Handling Middleware** is implemented to provide consistent API error responses.

Example:

```json

{

  "statusCode": 400,

  "message": "Unsupported conversion.",

  "timestamp": "2026-07-20T10:30:00Z"

}

```

---

# Logging

Application logging is implemented using **ILogger** to capture application events and assist with debugging.

---

# Unit Testing

Unit tests are implemented using **xUnit**.

Test coverage includes:

- LengthConversionStrategy

- WeightConversionStrategy

- TemperatureConversionStrategy

Scenarios tested:

- Valid conversions

- Invalid units

- Same-unit conversions

- Case-insensitive unit names

- Leading and trailing spaces

- Exception handling

---

# Design Decisions & Trade-offs

## Why Clean Architecture?

The application is divided into API, Application, Domain, and Infrastructure layers to achieve separation of concerns, improve maintainability, and support future scalability.

## Why Strategy Pattern?

Each conversion type is implemented independently. Adding a new conversion category requires creating a new strategy without changing existing business logic.

## Why Dependency Injection?

Dependency Injection reduces coupling between components, simplifies testing, and makes the application easier to extend.

## Why Manual Mapping Instead of AutoMapper?

AutoMapper was evaluated during development. However, due to compatibility changes with newer package versions in .NET 10, manual mapping was chosen. Since the DTOs are simple, manual mapping keeps the implementation straightforward, explicit, and easy to maintain.

## Trade-offs

- Conversion factors are stored in memory for simplicity.

- No database is used because data persistence is not required.

- Authentication and authorization are intentionally excluded to keep the project focused on API architecture.

- Built-in `ILogger` is used instead of advanced logging frameworks such as Serilog.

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
ASP.NET Core, an open-source web development framework | .NET
Build web apps and services that run on Windows, Linux, and macOS using C#, HTML, CSS, and JavaScript. Get started for free on Windows, Linux, or macOS.
 
