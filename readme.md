

# Boilerplate .NET Clean Architecture

This project is a starter template for .NET applications following Clean Architecture principles. It provides a robust and modular structure clearly separating the domain, application, infrastructure, and API layers.

## Project Structure
```bash
boilerplate_dotnet/ (Root directory)
│
├── boilerplate_dotnet.sln (Solution file)
│
├── boilerplate_dotnet.Domain/          <-- LAYER 1: THE CORE (Imports nothing)
│   ├── Entities/
│   │   └── User.cs
│   ├── Interfaces/
│   │   └── IUserRepository.cs
│   └── ValueObjects/
│
├── boilerplate_dotnet.Application/     <-- LAYER 2: THE RULES (Imports Domain)
│   ├── UseCases/
│   │   └── CreateUser/
│   │       ├── CreateUserRequest.cs
│   │       └── CreateUserHandler.cs
│   ├── DTOs/
│   │   └── UserResponse.cs
│   └── Mappers/
│       └── UserMapper.cs
│
├── boilerplate_dotnet.Infrastructure/  <-- LAYER 3: THE TECH (Imports Application)
│   ├── Persistence/
│   │   ├── AppDbContext.cs
│   │   └── Repositories/
│   │       └── SqlUserRepository.cs    (Implements IUserRepository)
│   └── ExternalServices/
│       └── EmailService.cs
│
└── boilerplate_dotnet.Api/             <-- LAYER 4: THE ENTRY (Imports Application & Infra)
    ├── Controllers/    
    │   └── UsersController.cs
    ├── Program.cs                      (Wiring / Dependency Injection)
    └── appsettings.json                (Config: DB connection string)
```

## Getting Started

### Prerequisites

- .NET 10.0 SDK

### Common Commands

**Build the project:**

```bash
dotnet build
```

**Run the API:**

```bash
dotnet run --project boilerplate_dotnet.Api
```

**Run Tests:**

```bash
dotnet test
```