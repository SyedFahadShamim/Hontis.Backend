# Backend Build Instructions

## Architecture Overview

The backend follows a clean architecture pattern with the following layers:

### Project Structure
```
HontisHSAC.sln (Solution File)
├── HontisHSAC.Core (Domain Layer)
│   ├── Entities/ (Domain models inheriting from TEntity base class)
│   ├── Data/ (ApplicationDbContext and DatabaseSeeder)
│   └── Interfaces/ (Core interfaces)
├── HontisHSAC.Application (Application Layer)
│   ├── DTOs/ (Data Transfer Objects)
│   ├── Interfaces/ (Service interfaces)
│   └── Services/ (Business logic implementation)
├── HontisHSAC.Infrastructure (Infrastructure Layer)
│   └── Services/ (External service implementations: JWT, Password Hashing)
└── HontisHSAC.API (Presentation Layer)
    └── Controllers/ (REST API endpoints)
```

### Dependency Flow (No Circular Dependencies)
- **Core**: No dependencies (contains entities, DbContext, interfaces)
- **Application**: References Core only
- **Infrastructure**: References Core and Application
- **API**: References Core, Application, and Infrastructure

## Key Changes Applied

### 1. Base Entity Pattern
All entities now inherit from `TEntity` base class which provides:
- `IsActive` (bool) - Default: true
- `CreatedOn` (DateTime) - Default: UTC now

### 2. Database Context Location
- **Moved**: `ApplicationDbContext` from Infrastructure to Core
- **Reason**: Entities and DbContext must live in the same project
- **Namespace**: `HontisHSAC.Core.Data`

### 3. Permission Codes
Updated all permission codes to match the database schema:

**User Management:**
- USER_CREATE, USER_READ, USER_UPDATE, USER_DELETE
- USER_ACTIVATE, USER_RESET_PASSWORD, USER_ASSIGN_ROLES

**Role Management:**
- ROLE_CREATE, ROLE_READ, ROLE_UPDATE, ROLE_DELETE
- ROLE_ASSIGN_PERMISSIONS

**Permission Management:**
- PERMISSION_READ, PERMISSION_ASSIGN

### 4. Global Usings
Each project now has a `GlobalUsings.cs` file to eliminate redundant using statements.

## Database Schema

### Connection String
Update `appsettings.json` with your SQL Server connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=HontisHSAC;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True"
  }
}
```

### Initial Setup
The application will automatically:
1. Create database tables on first run
2. Seed initial data including:
   - 14 permissions (granular permission system)
   - 4 roles (ADMIN, USER_MANAGER, ROLE_MANAGER, READ_ONLY)
   - Default admin user (Username: admin, Password: Admin@123)

### Migration for Existing Databases
If you have an existing database, run the migration script:
```bash
DatabaseMigration_AddMissingColumns.sql
```

This adds missing `IsActive` and `CreatedOn` columns to tables.

## Build Instructions

### Prerequisites
- .NET 8.0 SDK
- SQL Server (local or remote)

### Option 1: Using .NET CLI (Recommended)

#### Restore Dependencies
```bash
cd backend
dotnet restore HontisHSAC.sln
```

#### Build Solution
```bash
dotnet build HontisHSAC.sln --configuration Release
```

#### Run API
```bash
cd HontisHSAC.API
dotnet run
```

The API will be available at:
- HTTPS: https://localhost:5001
- HTTP: http://localhost:5000
- Swagger UI: https://localhost:5001/swagger

### Option 2: Using Visual Studio
1. Open `HontisHSAC.sln` in Visual Studio 2022
2. Set `HontisHSAC.API` as startup project
3. Press F5 or click Run

### Option 3: Using Visual Studio Code
1. Open the `backend` folder in VS Code
2. Install C# Dev Kit extension
3. Press F5 to build and run

## NuGet Packages

### HontisHSAC.Core
- Microsoft.EntityFrameworkCore (8.0.23)
- Microsoft.EntityFrameworkCore.Relational (8.0.23)
- Microsoft.EntityFrameworkCore.SqlServer (8.0.23)

### HontisHSAC.Application
- No additional packages (references Core)

### HontisHSAC.Infrastructure
- BCrypt.Net-Next (4.0.3)
- System.IdentityModel.Tokens.Jwt (7.1.2)
- Microsoft.IdentityModel.Tokens (7.1.2)

### HontisHSAC.API
- Microsoft.AspNetCore.Authentication.JwtBearer (8.0.0)
- Microsoft.EntityFrameworkCore.Design (8.0.0)
- Swashbuckle.AspNetCore (6.5.0)

## Configuration

### JWT Settings
Update `appsettings.json`:
```json
{
  "Jwt": {
    "SecretKey": "YOUR_SECRET_KEY_MINIMUM_32_CHARACTERS",
    "Issuer": "HontisHSAC",
    "Audience": "HontisHSAC-Users",
    "ExpiryInMinutes": 60
  }
}
```

### CORS Settings
```json
{
  "Cors": {
    "AllowedOrigins": ["http://localhost:5173", "http://localhost:3000"]
  }
}
```

## Testing the API

### Using Swagger
1. Navigate to https://localhost:5001/swagger
2. Use the `/api/Auth/login` endpoint with default credentials:
   ```json
   {
     "usernameOrEmail": "admin",
     "password": "Admin@123"
   }
   ```
3. Copy the JWT token from response
4. Click "Authorize" button in Swagger UI
5. Enter: `Bearer YOUR_TOKEN_HERE`
6. Test other endpoints

### Using curl
```bash
# Login
curl -X POST https://localhost:5001/api/Auth/login \
  -H "Content-Type: application/json" \
  -d '{"usernameOrEmail":"admin","password":"Admin@123"}'

# Get Users (with token)
curl -X GET https://localhost:5001/api/Users \
  -H "Authorization: Bearer YOUR_TOKEN_HERE"
```

## Troubleshooting

### Build Errors
If you encounter build errors:
1. Clean the solution: `dotnet clean`
2. Delete all `bin` and `obj` folders
3. Restore packages: `dotnet restore`
4. Rebuild: `dotnet build`

### Database Connection Issues
- Verify SQL Server is running
- Check connection string format
- Ensure user has CREATE DATABASE permission
- Use `TrustServerCertificate=True` for local development

### Migration Issues
- Ensure `Microsoft.EntityFrameworkCore.Design` is installed in API project
- Use: `dotnet ef database update` from API project folder

## Security Notes

⚠️ **Important**: Before deploying to production:
1. Change the default admin password
2. Use a strong JWT secret key (minimum 32 characters)
3. Enable HTTPS only
4. Update CORS allowed origins
5. Use environment variables for sensitive configuration
6. Enable SQL Server authentication with strong passwords

## License
Copyright © 2024 Hontis HSAC. All rights reserved.
