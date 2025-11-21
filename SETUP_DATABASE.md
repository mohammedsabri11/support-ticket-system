# Database Setup Instructions

## Issue
The database `SupportTicketSystemDb` doesn't exist yet. You need to create it using EF Core migrations.

## Steps to Fix

### 1. Stop the Running Application
- Stop debugging in Visual Studio (Shift+F5 or click Stop)
- Or close the running WebApi process

### 2. Create the Database

Run these commands in PowerShell from the solution root:

```powershell
# Navigate to solution root
cd C:\Users\abdul\source\repos\WebApplication3

# Create the initial migration
dotnet ef migrations add InitialCreate -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi

# Create and update the database
dotnet ef database update -p SupportTicketSystem.Infrastructure -s SupportTicketSystem.WebApi
```

### 3. Verify Database Creation

After running the commands, the database `SupportTicketSystemDb` should be created in your LocalDB instance.

### 4. Run the Application Again

Now you can run the application again. The seeder will automatically populate sample data on first run.

## Alternative: Manual Database Creation

If migrations fail, you can manually create the database:

1. Open SQL Server Management Studio (SSMS)
2. Connect to `(localdb)\mssqllocaldb`
3. Create a new database named `SupportTicketSystemDb`
4. Then run the migration command again

## Troubleshooting

If you get connection errors:
- Verify LocalDB is running: `sqllocaldb info mssqllocaldb`
- Start LocalDB if needed: `sqllocaldb start mssqllocaldb`
- Check the connection string in `appsettings.json`

