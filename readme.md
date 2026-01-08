

# Boilerplate .NET Clean Architecture

This project is a starter template for .NET applications following Clean Architecture principles. It provides a robust and modular structure clearly separating the domain, application, infrastructure, and API layers.

## Project Structure

boilerplate_dotnet/ (Dossier racine)
│
├── boilerplate_dotnet.sln (Fichier solution qui lie tout)
│
├── boilerplate_dotnet.Domain/          <-- COUCHE 1 : LE CŒUR (N'importe rien)
│   ├── Entities/
│   │   └── User.cs
│   ├── Interfaces/
│   │   └── IUserRepository.cs
│   └── ValueObjects/
│
├── boilerplate_dotnet.Application/     <-- COUCHE 2 : LES RÈGLES (Importe Domain)
│   ├── UseCases/
│   │   └── CreateUser/
│   │       ├── CreateUserRequest.cs
│   │       └── CreateUserHandler.cs
│   ├── DTOs/
│   │   └── UserResponse.cs
│   └── Mappers/
│       └── UserMapper.cs
│
├── boilerplate_dotnet.Infrastructure/  <-- COUCHE 3 : LA TECHNIQUE (Importe Application)
│   ├── Persistence/
│   │   ├── AppDbContext.cs
│   │   └── Repositories/
│   │       └── SqlUserRepository.cs    (Implémente IUserRepository)
│   └── ExternalServices/
│       └── EmailService.cs
│
└── boilerplate_dotnet.Api/             <-- COUCHE 4 : L'ENTRÉE (Importe Application & Infra)
    ├── Controllers/
    │   └── UsersController.cs
    ├── Program.cs                      (Le câblage / Injection de dépendances)
    └── appsettings.json                (Ta config : chaine de connexion BDD)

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