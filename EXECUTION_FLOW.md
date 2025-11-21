# API Execution Flow - Complete Request Pipeline

## Example: Creating a Ticket via `POST /api/tickets`

This document explains the complete execution flow from when you call the API to when you receive a response.

---

## 📋 Complete Flow Diagram

```
HTTP Request
    ↓
[1] ASP.NET Core Middleware Pipeline
    ↓
[2] Routing → TicketsController.CreateTicket()
    ↓
[3] Model Binding (JSON → CreateTicketCommand)
    ↓
[4] MediatR.Send(CreateTicketCommand)
    ↓
[5] ValidationBehavior (FluentValidation)
    ↓
[6] CreateTicketHandler.Handle()
    ↓
[7] Domain Layer (TicketAggregate.Create())
    ↓
[8] Infrastructure Layer (TicketRepository.AddAsync())
    ↓
[9] UnitOfWork.SaveChangesAsync()
    ↓
[10] SupportDbContext.SaveChangesAsync()
    ↓
[11] Database Transaction Commit
    ↓
[12] Domain Events Dispatch (if configured)
    ↓
[13] Response flows back through layers
    ↓
HTTP Response (201 Created)
```

---

## 🔍 Detailed Step-by-Step Execution

### **STEP 1: HTTP Request Arrives**
```
POST https://localhost:7170/api/tickets
Content-Type: application/json

{
  "title": "Cannot login to system",
  "description": "I'm unable to login with my credentials",
  "priority": "High",
  "category": "Technical",
  "createdBy": "123e4567-e89b-12d3-a456-426614174000"
}
```

**Location**: Network → ASP.NET Core Kestrel Server

---

### **STEP 2: ASP.NET Core Middleware Pipeline**

**File**: `Program.cs`

The request flows through middleware in this order:

1. **ExceptionHandlingMiddleware** (Custom)
   - Catches any unhandled exceptions
   - Converts to appropriate HTTP status codes

2. **HttpsRedirection**
   - Redirects HTTP to HTTPS (if needed)

3. **CORS** ("AllowAll" policy)
   - Checks CORS headers

4. **Authorization**
   - Checks authentication/authorization (if configured)

5. **Routing**
   - Matches route: `api/tickets` → `TicketsController`

**Code Location**: 
```12:13:SupportTicketSystem.WebApi/Program.cs
app.UseMiddleware<ExceptionHandlingMiddleware>();
app.UseHttpsRedirection();
```

---

### **STEP 3: Controller Action - Model Binding**

**File**: `SupportTicketSystem.WebApi/Controllers/TicketsController.cs`

```csharp
[HttpPost]
public async Task<ActionResult<CreateTicketResponse>> CreateTicket(
    [FromBody] CreateTicketCommand command)
{
    var result = await _mediator.Send(command);
    return CreatedAtAction(...);
}
```

**What happens**:
1. ASP.NET Core deserializes JSON body → `CreateTicketCommand` object
2. Controller receives the command
3. Controller calls `_mediator.Send(command)` - **does NOT call repository directly!**

**Key Point**: Controller only knows about MediatR, not repositories or domain logic.

---

### **STEP 4: MediatR Pipeline - Validation Behavior**

**File**: `SupportTicketSystem.Application/Behaviors/ValidationBehavior.cs`

**Before the handler runs**, MediatR executes pipeline behaviors:

```csharp
public async Task<TResponse> Handle(TRequest request, ...)
{
    // 1. Get all validators for CreateTicketCommand
    var validators = _validators; // FluentValidation validators
    
    // 2. Run validation
    var results = await Task.WhenAll(
        validators.Select(v => v.ValidateAsync(request))
    );
    
    // 3. If validation fails → throw ValidationException
    if (failures.Any())
        throw new ValidationException(failures);
    
    // 4. If validation passes → continue to handler
    return await next();
}
```

**Validation Rules** (from `CreateTicketValidator.cs`):
- Title: Required, 3-200 characters
- Description: Optional, max 2000 characters
- Priority: Must be "Low", "Medium", "High", or "Critical"
- CreatedBy: Must not be empty Guid
- Category: Required, max 50 characters

**If validation fails**: Returns `400 Bad Request` with error details

**If validation passes**: Continues to handler

---

### **STEP 5: Command Handler Execution**

**File**: `SupportTicketSystem.Application/Commands/CreateTicket/CreateTicketHandler.cs`

```csharp
public async Task<CreateTicketResponse> Handle(
    CreateTicketCommand request, 
    CancellationToken cancellationToken)
{
    // Step 5.1: Create Value Objects (Domain layer)
    var title = Title.Create(request.Title);        // Validates & creates
    var description = Description.Create(request.Description);
    var priority = Priority.Create(request.Priority);
    var category = Category.Create(request.Category);
    var createdBy = UserId.Create(request.CreatedBy);
    
    // Step 5.2: Create Domain Aggregate
    var ticketAggregate = TicketAggregate.Create(
        title, description, priority, category, createdBy
    );
    
    // Step 5.3: Save via Repository (Infrastructure)
    await _ticketRepository.AddAsync(ticketAggregate, cancellationToken);
    
    // Step 5.4: Commit transaction
    await _unitOfWork.SaveChangesAsync(cancellationToken);
    
    // Step 5.5: Return response
    return new CreateTicketResponse { TicketId = ticketAggregate.Ticket.Id.Value };
}
```

---

### **STEP 6: Domain Layer - Aggregate Creation**

**File**: `SupportTicketSystem.Domain/Aggregates/TicketAggregate.cs`

```csharp
public static TicketAggregate Create(...)
{
    // 6.1: Create Ticket entity using domain factory
    var ticket = Ticket.Create(title, description, priority, category, createdBy);
    
    // 6.2: Create aggregate wrapper
    var aggregate = new TicketAggregate(ticket);
    
    // 6.3: Raise domain event
    aggregate.AddDomainEvent(new TicketCreatedEvent(
        ticket.Id.Value,
        title.Value,
        createdBy.Value,
        ticket.CreatedAt
    ));
    
    return aggregate;
}
```

**What happens**:
- Domain creates `Ticket` entity with business rules
- Generates unique `TicketId` (Guid)
- Sets initial status to "Open"
- Sets `CreatedAt` to current UTC time
- Raises `TicketCreatedEvent` (stored in aggregate for later dispatch)

**Key Point**: Domain layer has NO knowledge of database or EF Core!

---

### **STEP 7: Infrastructure Layer - Repository**

**File**: `SupportTicketSystem.Infrastructure/Repositories/TicketRepository.cs`

```csharp
public async Task<TicketAggregate> AddAsync(
    TicketAggregate aggregate, 
    CancellationToken cancellationToken)
{
    // 7.1: Map Domain Aggregate → Persistence Entity
    var ticketEntity = MapToEntity(aggregate);
    // Converts Value Objects to primitives:
    // - Title.Value → string
    // - Priority.Value → string
    // - TicketId.Value → Guid
    // etc.
    
    // 7.2: Add to EF Core DbContext (NOT saved yet!)
    _context.Tickets.Add(ticketEntity);
    
    return aggregate;
}
```

**What happens**:
- Converts Domain aggregate to database entity (`TicketEntity`)
- Adds entity to EF Core change tracker
- **Database is NOT updated yet** - just tracked in memory

---

### **STEP 8: Unit of Work - Transaction Commit**

**File**: `SupportTicketSystem.Infrastructure/UnitOfWork/EfUnitOfWork.cs`

```csharp
public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
{
    // Calls DbContext.SaveChangesAsync()
    return await _context.SaveChangesAsync(cancellationToken);
}
```

---

### **STEP 9: DbContext - Database Transaction**

**File**: `SupportTicketSystem.Infrastructure/Persistence/SupportDbContext.cs`

```csharp
public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
{
    // 9.1: EF Core generates SQL INSERT statements
    // INSERT INTO Tickets (Id, Title, Description, ...) VALUES (...)
    
    // 9.2: Execute SQL transaction
    var result = await base.SaveChangesAsync(cancellationToken);
    
    // 9.3: Dispatch domain events (if configured)
    await DispatchDomainEventsAsync(cancellationToken);
    
    return result; // Returns number of affected rows
}
```

**What happens**:
1. EF Core tracks all changes (new entities, modified entities)
2. Generates SQL statements
3. Opens database connection
4. Begins transaction
5. Executes INSERT statements
6. Commits transaction
7. Closes connection

**SQL Generated** (example):
```sql
BEGIN TRANSACTION;

INSERT INTO Tickets (Id, Title, Description, Priority, Status, Category, CreatedAt, CreatedBy)
VALUES ('abc-123-def', 'Cannot login', 'I''m unable to login', 'High', 'Open', 'Technical', GETUTCDATE(), '123e4567-...');

COMMIT TRANSACTION;
```

---

### **STEP 10: Domain Events Dispatch** (Optional)

**File**: `SupportTicketSystem.Infrastructure/Events/DomainEventDispatcher.cs`

After successful save, domain events are dispatched:

```csharp
// Collect events from aggregates
var events = aggregate.DomainEvents;

// Dispatch via MediatR or event bus
await _domainEventDispatcher.DispatchAsync(events);
```

**Current Implementation**: Logs events (can be extended to publish via MediatR)

---

### **STEP 11: Response Flows Back**

The response flows back through the layers:

```
CreateTicketResponse { TicketId = "abc-123-def" }
    ↓
CreateTicketHandler returns response
    ↓
MediatR returns to controller
    ↓
Controller returns CreatedAtAction(201, response)
    ↓
ASP.NET Core serializes to JSON
    ↓
HTTP Response sent to client
```

**HTTP Response**:
```http
HTTP/1.1 201 Created
Content-Type: application/json
Location: /api/tickets/abc-123-def

{
  "ticketId": "abc-123-def"
}
```

---

## 🔄 Alternative Flow: GET Request

**Example**: `GET /api/tickets/{id}`

```
1. HTTP GET Request
   ↓
2. Middleware Pipeline
   ↓
3. TicketsController.GetTicketById(id)
   ↓
4. MediatR.Send(GetTicketByIdQuery)
   ↓
5. GetTicketByIdHandler.Handle()
   ↓
6. TicketRepository.GetByIdAsync()
   ↓
7. EF Core: SELECT * FROM Tickets WHERE Id = @id
   ↓
8. MapToAggregate() - Rehydrate Domain from DB
   ↓
9. AutoMapper: TicketAggregate → TicketDto
   ↓
10. Return TicketDto
   ↓
11. Controller returns 200 OK with TicketDto
```

---

## 🛡️ Exception Handling Flow

If an error occurs at any step:

```
Exception thrown
    ↓
Caught by ExceptionHandlingMiddleware
    ↓
Or caught by GlobalExceptionFilter
    ↓
Converted to appropriate HTTP status:
- ValidationException → 400 Bad Request
- NotFoundException → 404 Not Found
- DomainException → 400 Bad Request
- ApplicationException → 500 Internal Server Error
    ↓
JSON error response sent to client
```

**Example Error Response**:
```json
{
  "error": "Title cannot be null or empty"
}
```

---

## 📊 Layer Responsibilities Summary

| Layer | Responsibility | Example |
|-------|---------------|---------|
| **WebApi** | HTTP handling, routing, serialization | `TicketsController` |
| **Application** | Orchestration, validation, mapping | `CreateTicketHandler` |
| **Domain** | Business logic, rules, events | `TicketAggregate.Create()` |
| **Infrastructure** | Persistence, external services | `TicketRepository`, `SupportDbContext` |

---

## 🎯 Key Design Principles

1. **Separation of Concerns**: Each layer has a single responsibility
2. **Dependency Inversion**: Controllers depend on abstractions (IMediator), not concrete implementations
3. **CQRS**: Commands (write) and Queries (read) are separated
4. **Domain-Driven Design**: Business logic lives in Domain layer
5. **Clean Architecture**: Dependencies point inward (Domain has no dependencies)

---

## 🔍 Code References

- **Controller**: `SupportTicketSystem.WebApi/Controllers/TicketsController.cs:46-53`
- **Handler**: `SupportTicketSystem.Application/Commands/CreateTicket/CreateTicketHandler.cs:24-68`
- **Validation**: `SupportTicketSystem.Application/Behaviors/ValidationBehavior.cs:19-43`
- **Domain**: `SupportTicketSystem.Domain/Aggregates/TicketAggregate.cs:33-52`
- **Repository**: `SupportTicketSystem.Infrastructure/Repositories/TicketRepository.cs:43-48`
- **DbContext**: `SupportTicketSystem.Infrastructure/Persistence/SupportDbContext.cs:35-45`

