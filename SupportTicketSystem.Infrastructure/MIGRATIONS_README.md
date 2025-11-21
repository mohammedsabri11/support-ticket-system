# EF Core Migrations Guide

## Prerequisites

Ensure you have the following NuGet packages installed in the Infrastructure project:

- Microsoft.EntityFrameworkCore (8.0.0)
- Microsoft.EntityFrameworkCore.Design (8.0.0)
- Microsoft.EntityFrameworkCore.Tools (8.0.0)
- Microsoft.EntityFrameworkCore.SqlServer (8.0.0) - for SQL Server
- OR Microsoft.EntityFrameworkCore.PostgreSQL (8.0.0) - for PostgreSQL

## Connection String

Update `appsettings.json` in the WebApi project with your connection string:

```json
{
  "ConnectionStrings": {
    "SupportDatabase": "Server=(localdb)\\mssqllocaldb;Database=SupportTicketSystemDb;Trusted_Connection=true;MultipleActiveResultSets=true;TrustServerCertificate=true"
  }
}
```

For PostgreSQL:
```json
{
  "ConnectionStrings": {
    "SupportDatabase": "Host=localhost;Database=SupportTicketSystemDb;Username=postgres;Password=yourpassword"
  }
}
```

## Creating Migrations

From the solution root directory, run:

```bash
dotnet ef migrations add InitialCreate -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

To add subsequent migrations:

```bash
dotnet ef migrations add MigrationName -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

## Applying Migrations

To update the database:

```bash
dotnet ef database update -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

To apply a specific migration:

```bash
dotnet ef database update MigrationName -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

## Rolling Back Migrations

To remove the last migration:

```bash
dotnet ef migrations remove -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

## Expected Database Schema

After running migrations, you should have the following tables:

### Tickets Table
- Id (Guid, PK)
- Title (nvarchar(200))
- Description (nvarchar(2000))
- Priority (nvarchar(20))
- Status (nvarchar(20))
- Category (nvarchar(50))
- CreatedAt (datetime2)
- UpdatedAt (datetime2, nullable)
- CreatedBy (uniqueidentifier)
- AssignedTo (uniqueidentifier, nullable)

### TicketComments Table
- CommentId (Guid, PK)
- TicketId (Guid, FK to Tickets.Id)
- Message (nvarchar(1000))
- CreatedAt (datetime2)
- CreatedBy (uniqueidentifier)
- Index on TicketId (IX_TicketComments_TicketId)

## SQL DDL Example

```sql
CREATE TABLE [dbo].[Tickets] (
    [Id] uniqueidentifier NOT NULL PRIMARY KEY,
    [Title] nvarchar(200) NOT NULL,
    [Description] nvarchar(2000) NOT NULL,
    [Priority] nvarchar(20) NOT NULL,
    [Status] nvarchar(20) NOT NULL,
    [Category] nvarchar(50) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [UpdatedAt] datetime2 NULL,
    [CreatedBy] uniqueidentifier NOT NULL,
    [AssignedTo] uniqueidentifier NULL
);

CREATE TABLE [dbo].[TicketComments] (
    [CommentId] uniqueidentifier NOT NULL PRIMARY KEY,
    [TicketId] uniqueidentifier NOT NULL,
    [Message] nvarchar(1000) NOT NULL,
    [CreatedAt] datetime2 NOT NULL,
    [CreatedBy] uniqueidentifier NOT NULL,
    CONSTRAINT [FK_TicketComments_Tickets_TicketId] 
        FOREIGN KEY ([TicketId]) 
        REFERENCES [Tickets] ([Id]) 
        ON DELETE CASCADE
);

CREATE INDEX [IX_TicketComments_TicketId] 
    ON [dbo].[TicketComments] ([TicketId]);
```

