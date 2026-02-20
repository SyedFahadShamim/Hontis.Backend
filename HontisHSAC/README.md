# Hontis HSAC - Backend API

ASP.NET Core Web API with PostgreSQL (Supabase) for the Hontis HSAC internal admin portal.

## Architecture

Clean Architecture with four layers:
- **HontisHSAC.API**: Web API controllers, middleware, authentication
- **HontisHSAC.Application**: Business logic, services, DTOs
- **HontisHSAC.Infrastructure**: Data access, EF Core, external services
- **HontisHSAC.Core**: Domain entities, interfaces

## Database

PostgreSQL database hosted on Supabase with the following tables:
- AppUsers
- AppRoles
- AppPermissions
- AppUserRoles
- AppRolePermissions
- SecurityAuditLogs

## Default Admin Credentials

```
Username: admin
Email: admin@hontis.com
Password: Admin@123
```

**IMPORTANT: Change the admin password after first login!**

## Default Roles

1. **ADMIN** - Full system access (all 12 permissions)
2. **OPS** - Operations user with edit access
3. **APPROVER** - Can approve rules and view data
4. **VIEWER** - Read-only access

## Permissions

The system includes 12 permissions across 6 modules:
- User Management: USER_ADMIN
- Role Management: ROLE_ADMIN
- Master Data: MASTER_PRODUCT_VIEW, MASTER_PRODUCT_EDIT, MASTER_DOCTOR_VIEW, MASTER_DOCTOR_EDIT
- Geography: GEO_VIEW, GEO_EDIT
- Rules: RULE_CREATE, RULE_EDIT, RULE_APPROVE
- Data Import: CSV_UPLOAD

## Configuration

Update `appsettings.json` with your Supabase database password:

```json
"ConnectionStrings": {
  "DefaultConnection": "Host=aws-0-us-east-1.pooler.supabase.com;Port=6543;Database=postgres;Username=postgres.reupqcswsszsrgnqmeey;Password=YOUR_PASSWORD_HERE;SSL Mode=Require;Trust Server Certificate=true;"
}
```

## API Endpoints

### Authentication
- POST `/api/auth/login` - User login
- GET `/api/auth/me` - Get current user profile
- POST `/api/auth/logout` - User logout

### Users (Requires USER_ADMIN permission)
- GET `/api/users` - Get all users (with search)
- GET `/api/users/{id}` - Get user by ID
- POST `/api/users` - Create new user
- PUT `/api/users/{id}` - Update user
- PATCH `/api/users/{id}/activate` - Toggle user active status
- POST `/api/users/{id}/reset-password` - Reset user password
- POST `/api/users/{id}/roles` - Assign roles to user

### Roles (Requires ROLE_ADMIN permission)
- GET `/api/roles` - Get all roles
- GET `/api/roles/{id}` - Get role by ID
- POST `/api/roles` - Create new role
- PUT `/api/roles/{id}` - Update role
- DELETE `/api/roles/{id}` - Delete role
- POST `/api/roles/{id}/permissions` - Assign permissions to role

### Permissions (Requires authentication)
- GET `/api/permissions` - Get all permissions

## Running the API

```bash
cd backend/HontisHSAC.API
dotnet restore
dotnet run
```

The API will be available at `https://localhost:5001` or `http://localhost:5000`.

Swagger documentation: `https://localhost:5001/swagger`
