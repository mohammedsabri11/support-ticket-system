# Support Ticket System

A professional Technical Support Ticketing System built with .NET 8, following **Domain-Driven Design (DDD)** and **Clean Architecture** principles.

## 🏗️ Architecture

This project implements a layered architecture with strict separation of concerns:

```
┌─────────────────────────────────────┐
│         WebApi (Presentation)      │  ← Controllers, Middleware, Filters
├─────────────────────────────────────┤
│      Application (Use Cases)        │  ← Commands, Queries, DTOs, Validation
├─────────────────────────────────────┤
│         Domain (Business Logic)     │  ← Entities, Aggregates, Value Objects, Events
├─────────────────────────────────────┤
│      Infrastructure (Persistence)   │  ← EF Core, Repositories, DbContext
├─────────────────────────────────────┤
│         Shared (Common)             │  ← Base Classes, Exceptions, Helpers
└─────────────────────────────────────┘
```

## 📁 Project Structure

```
SupportTicketSystem/
├── SupportTicketSystem.WebApi/          # Presentation Layer (REST API)
│   ├── Controllers/                     # API Controllers
│   ├── Filters/                        # Exception Filters
│   └── Middleware/                     # Custom Middleware
│
├── SupportTicketSystem.Application/     # Application Layer (CQRS)
│   ├── Commands/                       # Write operations (Create, Update)
│   ├── Queries/                        # Read operations (Get, List)
│   ├── DTOs/                          # Data Transfer Objects
│   ├── Validators/                    # FluentValidation rules
│   ├── Mapping/                       # AutoMapper profiles
│   └── Behaviors/                     # MediatR pipeline behaviors
│
├── SupportTicketSystem.Domain/          # Domain Layer (Pure Business Logic)
│   ├── Entities/                      # Domain entities
│   ├── Aggregates/                    # Aggregate roots
│   ├── ValueObjects/                  # Immutable value objects
│   ├── Events/                        # Domain events
│   └── Interfaces/                    # Repository interfaces
│
├── SupportTicketSystem.Infrastructure/  # Infrastructure Layer (Persistence)
│   ├── Persistence/                   # EF Core DbContext, Entities
│   ├── Repositories/                  # Repository implementations
│   ├── UnitOfWork/                    # Transaction management
│   ├── Events/                        # Domain event dispatcher
│   └── Seed/                          # Database seeding
│
└── SupportTicketSystem.Shared/          # Shared Kernel
    ├── Base/                          # Base classes
    ├── Exceptions/                    # Custom exceptions
    └── Helpers/                       # Utility classes
```

## 🚀 Getting Started

### Prerequisites

- .NET 8.0 SDK or later
- SQL Server (LocalDB, SQL Server Express, or SQL Server)
- Visual Studio 2022 or VS Code (optional)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd WebApplication3
   ```

2. **Install EF Core Tools** (if not already installed)
   ```bash
   dotnet tool install --global dotnet-ef
   ```

3. **Update connection string** in `SupportTicketSystem.WebApi/appsettings.json`:
   ```json
   {
     "ConnectionStrings": {
       "SupportDatabase": "Server=(localdb)\\mssqllocaldb;Database=SupportTicketSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
     }
   }
   ```

4. **Create the database**
   ```bash
   # Create migration
   dotnet ef migrations add InitialCreate -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
   
   # Apply migration to database
   dotnet ef database update -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
   ```

5. **Run the application**
   ```bash
   cd SupportTicketSystem.WebApi
   dotnet run
   ```

   Or in Visual Studio:
   - Set `SupportTicketSystem.WebApi` as startup project
   - Press F5 to run

6. **Access Swagger UI**
   - Navigate to: `https://localhost:7170/swagger` (or the port shown in console)

## 📚 API Endpoints

### Create Ticket
```http
POST /api/tickets
Content-Type: application/json

{
  "title": "Cannot login to system",
  "description": "I'm unable to login with my credentials",
  "priority": "High",
  "category": "Technical",
  "createdBy": "123e4567-e89b-12d3-a456-426614174000"
}
```

**Response**: `201 Created`
```json
{
  "ticketId": "abc-123-def-456"
}
```

### Get Ticket by ID
```http
GET /api/tickets/{id}
```

**Response**: `200 OK`
```json
{
  "ticket": {
    "ticketId": "abc-123-def-456",
    "title": "Cannot login to system",
    "description": "I'm unable to login with my credentials",
    "priority": "High",
    "status": "Open",
    "category": "Technical",
    "createdAt": "2024-01-15T10:30:00Z",
    "createdBy": "123e4567-e89b-12d3-a456-426614174000",
    "assignedTo": null,
    "comments": []
  }
}
```

### Add Comment to Ticket
```http
POST /api/tickets/{id}/comments
Content-Type: application/json

{
  "message": "I've checked the logs and found the issue",
  "createdBy": "123e4567-e89b-12d3-a456-426614174000"
}
```

**Response**: `204 No Content`

## 🛠️ Technologies Used

- **.NET 8.0** - Framework
- **ASP.NET Core Web API** - REST API framework
- **Entity Framework Core 8.0** - ORM
- **MediatR** - CQRS pattern implementation
- **FluentValidation** - Input validation
- **AutoMapper** - Object mapping
- **Swagger/OpenAPI** - API documentation

## 🏛️ Design Patterns

- **Domain-Driven Design (DDD)** - Rich domain model with aggregates, entities, and value objects
- **Clean Architecture** - Dependency inversion, separation of concerns
- **CQRS** - Command Query Responsibility Segregation via MediatR
- **Repository Pattern** - Data access abstraction
- **Unit of Work** - Transaction management
- **Domain Events** - Event-driven architecture support

## 📖 Key Concepts

### Value Objects
Immutable objects that represent domain concepts:
- `Title`, `Description`, `Priority`, `TicketStatus`, `Category`, `UserId`, `TicketId`

### Aggregates
`TicketAggregate` is the aggregate root that:
- Contains `Ticket` entity and `TicketComment` entities
- Enforces business rules
- Manages domain events

### Domain Events
Events raised when important domain actions occur:
- `TicketCreatedEvent`
- `TicketAssignedEvent`
- `TicketStatusChangedEvent`
- `TicketCommentAddedEvent`

## 🧪 Testing

Run integration tests:
```bash
dotnet test SupportTicketSystem.Infrastructure.Tests
```

## 📝 Database Migrations

### Create a new migration
```bash
dotnet ef migrations add MigrationName -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

### Apply migrations
```bash
dotnet ef database update -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

### Rollback migration
```bash
dotnet ef migrations remove -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

## 🔧 Configuration

### Connection Strings

**SQL Server (LocalDB)**:
```json
"SupportDatabase": "Server=(localdb)\\mssqllocaldb;Database=SupportTicketSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
```

**SQL Server**:
```json
"SupportDatabase": "Server=localhost;Database=SupportTicketSystemDb;User Id=sa;Password=YourPassword;TrustServerCertificate=true"
```

**PostgreSQL** (alternative):
```json
"SupportDatabase": "Host=localhost;Database=SupportTicketSystemDb;Username=postgres;Password=YourPassword"
```

Update `InfrastructureServiceCollectionExtensions.cs` to use PostgreSQL provider if needed.

## 📋 Request/Response Flow

See [EXECUTION_FLOW.md](EXECUTION_FLOW.md) for detailed explanation of how requests flow through the system.

## 🐛 Troubleshooting

### Database Connection Issues

1. **Verify LocalDB is running**:
   ```bash
   sqllocaldb info mssqllocaldb
   sqllocaldb start mssqllocaldb
   ```

2. **Check connection string** in `appsettings.json`

3. **Ensure database exists** - Run migrations first

### Build Errors

- Ensure all NuGet packages are restored: `dotnet restore`
- Clean and rebuild: `dotnet clean && dotnet build`

## 📄 License

This project is part of a learning exercise for DDD and Clean Architecture.

## 👥 Contributing

This is a reference implementation. Feel free to use it as a template for your own projects.

## 📚 Additional Documentation

- [EXECUTION_FLOW.md](EXECUTION_FLOW.md) - Detailed request/response flow
- [SETUP_DATABASE.md](SETUP_DATABASE.md) - Database setup instructions
- [SupportTicketSystem.Infrastructure/MIGRATIONS_README.md](SupportTicketSystem.Infrastructure/MIGRATIONS_README.md) - Migration guide

## 🎯 Project Status

✅ **Phase 1**: Solution structure and scaffolding  
✅ **Phase 2**: Domain modeling (Entities, Aggregates, Value Objects, Events)  
✅ **Phase 3**: Application layer (CQRS, Commands, Queries, Validation)  
✅ **Phase 4**: Infrastructure layer (EF Core, Repositories, Migrations)  

## 🔮 Future Enhancements

- [ ] Authentication & Authorization
- [ ] Additional queries (GetAll, Search, Filter)
- [ ] Domain event handlers (email notifications, audit logging)
- [ ] Unit tests for domain logic
- [ ] Integration tests for API endpoints
- [ ] Logging and monitoring
- [ ] Caching layer
- [ ] API versioning

---

**Built with ❤️ using .NET 8 and DDD principles**

