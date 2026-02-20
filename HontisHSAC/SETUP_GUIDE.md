# Hontis HSAC - Complete Setup Guide

## Overview
This is a comprehensive guide for setting up the Hontis HSAC (Hierarchical Security and Access Control) project with ASP.NET Core Web API backend and React TypeScript frontend connected to Azure SQL Server.

---

## Prerequisites

### Required Software
1. **Visual Studio 2022** (Community, Professional, or Enterprise)
   - Download: https://visualstudio.microsoft.com/downloads/
   - Workloads to install:
     - ASP.NET and web development
     - .NET desktop development

2. **SQL Server 2019+** or **Azure SQL Database**
   - Local: SQL Server Developer Edition (free) - https://www.microsoft.com/sql-server/sql-server-downloads
   - Or use Azure SQL Database - https://azure.microsoft.com/services/sql-database/

3. **SQL Server Management Studio (SSMS)** - Optional but recommended
   - Download: https://aka.ms/ssmsfullsetup

4. **Node.js 18+** (for frontend development)
   - Download: https://nodejs.org/

5. **.NET 8 SDK**
   - Download: https://dotnet.microsoft.com/download/dotnet/8.0

---

## Part 1: Database Setup

### Option A: Local SQL Server Setup

#### Step 1: Install SQL Server
1. Download SQL Server Developer Edition (free)
2. Run the installer and select "Basic" installation
3. Note down the server name (usually `localhost` or `(localdb)\MSSQLLocalDB`)
4. Windows Authentication is enabled by default

#### Step 2: Create Database
1. Open **SQL Server Management Studio (SSMS)**
2. Connect to your local SQL Server instance
3. Click "New Query"
4. Run the following script:

```sql
-- Create the database
CREATE DATABASE HontisHSAC;
GO

-- Verify database was created
USE HontisHSAC;
GO
```

#### Step 3: Configure Connection String
The project is pre-configured for local SQL Server in `appsettings.Development.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost;Database=HontisHSAC;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
}
```

If your SQL Server instance name is different, update `Server=localhost` to match your instance (e.g., `Server=(localdb)\\MSSQLLocalDB`).

### Option B: Azure SQL Database Setup

#### Step 1: Create Azure SQL Database
1. Log in to Azure Portal: https://portal.azure.com
2. Click "Create a resource" > "SQL Database"
3. Fill in the details:
   - **Database name**: HontisHSAC
   - **Server**: Create new or use existing
   - **Pricing tier**: Choose based on your needs (Basic for development)
4. Note down:
   - Server name: `yourserver.database.windows.net`
   - Admin username
   - Admin password

#### Step 2: Configure Firewall
1. In Azure Portal, navigate to your SQL Server
2. Select "Networking" under Security
3. Add your client IP address
4. Enable "Allow Azure services and resources to access this server"

#### Step 3: Update Connection String
Edit `backend/HontisHSAC.API/appsettings.json`:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=yourserver.database.windows.net;Database=HontisHSAC;User Id=yourusername;Password=yourpassword;Encrypt=True;TrustServerCertificate=False;Connection Timeout=30;"
}
```

---

## Part 2: Backend Setup (ASP.NET Core)

### Step 1: Open Project in Visual Studio
1. Launch **Visual Studio 2022**
2. Click "Open a project or solution"
3. Navigate to the backend folder
4. Open `HontisHSAC.API.sln` (if it doesn't exist, follow "Create Solution" section below)

### Create Solution (If Not Exists)
If no `.sln` file exists, create one:
1. Open Visual Studio 2022
2. File > New > Project
3. Search for "Blank Solution"
4. Name it: `HontisHSAC.API`
5. Save location: `backend` folder
6. Right-click solution > Add > Existing Project
7. Add all 4 projects:
   - `HontisHSAC.API/HontisHSAC.API.csproj`
   - `HontisHSAC.Application/HontisHSAC.Application.csproj`
   - `HontisHSAC.Core/HontisHSAC.Core.csproj`
   - `HontisHSAC.Infrastructure/HontisHSAC.Infrastructure.csproj`

### Step 2: Restore NuGet Packages
1. Right-click the solution in Solution Explorer
2. Select "Restore NuGet Packages"
3. Wait for all packages to download

### Step 3: Update Database Connection
1. Open `appsettings.Development.json` (for local) or `appsettings.json` (for Azure)
2. Update the connection string with your SQL Server details
3. Save the file

### Step 4: Apply Database Migrations
Open **Package Manager Console** in Visual Studio:
- View > Other Windows > Package Manager Console

Run these commands:
```powershell
# Set the startup project
Set-StartupProject HontisHSAC.API

# Set the default project
Default-Project HontisHSAC.Infrastructure

# Create initial migration
Add-Migration InitialCreate

# Update the database
Update-Database
```

If you encounter errors, try:
```powershell
# Remove migration
Remove-Migration

# Recreate migration
Add-Migration InitialCreate

# Apply to database
Update-Database
```

### Step 5: Verify Database Tables
Using SSMS, connect to your database and verify these tables exist:
- AppUsers
- AppRoles
- AppPermissions
- AppUserRoles
- AppRolePermissions
- SecurityAuditLogs

### Step 6: Run the Backend API
1. In Visual Studio, set `HontisHSAC.API` as the startup project (right-click project > Set as Startup Project)
2. Press **F5** or click the green "Start" button
3. The API should launch at `https://localhost:5001` or `http://localhost:5000`
4. Swagger UI should open automatically at `https://localhost:5001/swagger`

### Step 7: Test API Connection
1. In Swagger UI, expand the `/api/Auth/login` endpoint
2. Click "Try it out"
3. Use the default seeded credentials:
   ```json
   {
     "username": "admin",
     "password": "Admin@123"
   }
   ```
4. Click "Execute"
5. You should receive a JWT token in the response

---

## Part 3: Frontend Setup (React TypeScript)

### Step 1: Install Dependencies
Open a terminal/command prompt in the project root folder:

```bash
npm install
```

### Step 2: Configure Environment
1. Locate the `.env` file in the root folder
2. Update the API URL to match your backend:
   ```
   VITE_API_URL=http://localhost:5000
   ```
   Or for HTTPS:
   ```
   VITE_API_URL=https://localhost:5001
   ```

### Step 3: Run the Frontend
In the same terminal:

```bash
npm run dev
```

The frontend will start at `http://localhost:5173`

### Step 4: Test Full Stack Connection
1. Open browser to `http://localhost:5173`
2. You should see the login page
3. Log in with default credentials:
   - **Username**: admin
   - **Password**: Admin@123
4. You should be redirected to the dashboard

---

## Part 4: Project Structure

### Backend Architecture (Clean Architecture)

```
backend/
├── HontisHSAC.API/                 # Web API Layer
│   ├── Controllers/                 # API endpoints
│   ├── Authorization/               # Custom authorization attributes
│   ├── Program.cs                   # Application startup
│   └── appsettings.json            # Configuration
│
├── HontisHSAC.Application/         # Application Layer
│   ├── DTOs/                        # Data transfer objects
│   ├── Interfaces/                  # Service interfaces
│   └── Services/                    # Business logic
│
├── HontisHSAC.Core/                # Domain Layer
│   ├── Entities/                    # Domain models
│   └── Interfaces/                  # Core interfaces
│
└── HontisHSAC.Infrastructure/      # Infrastructure Layer
    ├── Data/                        # Database context
    └── Services/                    # Infrastructure services
```

### Frontend Structure

```
src/
├── components/           # Reusable UI components
├── contexts/            # React contexts (Auth, etc.)
├── lib/                 # Utilities (API client)
├── pages/               # Page components
└── types/               # TypeScript type definitions
```

---

## Part 5: Default Credentials & Seed Data

The application automatically seeds the database with:

### Default Admin User
- **Username**: `admin`
- **Password**: `Admin@123`
- **Email**: `admin@hontis.com`
- **Roles**: Administrator

### Default Roles
1. **Administrator** - Full system access
2. **User Manager** - Can manage users
3. **Role Manager** - Can manage roles
4. **Read Only** - View-only access

### Default Permissions
The system includes permissions for:
- User management (create, read, update, delete)
- Role management (create, read, update, delete)
- Permission management (read, assign)

---

## Part 6: API Endpoints

### Authentication
- `POST /api/Auth/login` - User login
- `GET /api/Auth/me` - Get current user profile
- `POST /api/Auth/logout` - User logout

### Users
- `GET /api/Users` - Get all users
- `GET /api/Users/{id}` - Get user by ID
- `POST /api/Users` - Create new user
- `PUT /api/Users/{id}` - Update user
- `PATCH /api/Users/{id}/activate` - Toggle user active status
- `POST /api/Users/{id}/reset-password` - Reset user password
- `POST /api/Users/{id}/roles` - Assign roles to user

### Roles
- `GET /api/Roles` - Get all roles
- `GET /api/Roles/{id}` - Get role by ID
- `POST /api/Roles` - Create new role
- `PUT /api/Roles/{id}` - Update role
- `DELETE /api/Roles/{id}` - Delete role
- `POST /api/Roles/{id}/permissions` - Assign permissions to role

### Permissions
- `GET /api/Permissions` - Get all permissions

---

## Part 7: Troubleshooting

### Backend Issues

#### Database Connection Errors
**Error**: "Cannot open database"
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure firewall allows SQL Server connection
- For Azure SQL, verify firewall rules include your IP

#### Migration Errors
**Error**: "Build failed"
- Clean and rebuild solution in Visual Studio
- Ensure all NuGet packages are restored
- Check for syntax errors in entity classes

#### Port Already in Use
**Error**: "Address already in use"
- Change port in `Properties/launchSettings.json`
- Or stop other application using port 5000/5001

### Frontend Issues

#### API Connection Fails
- Verify backend is running
- Check VITE_API_URL in .env matches backend URL
- Verify CORS is enabled in backend (already configured)
- Check browser console for errors

#### Login Fails
- Verify database is seeded with default user
- Check backend logs for authentication errors
- Ensure JWT settings are configured in appsettings.json

---

## Part 8: Development Workflow

### Making Database Changes
1. Update entity classes in `HontisHSAC.Core/Entities`
2. Update DbContext configuration if needed
3. Open Package Manager Console
4. Run: `Add-Migration YourMigrationName`
5. Run: `Update-Database`
6. Verify changes in SSMS

### Adding New API Endpoints
1. Create DTOs in `HontisHSAC.Application/DTOs`
2. Create/update service interface in `HontisHSAC.Application/Interfaces`
3. Implement service in `HontisHSAC.Application/Services`
4. Create controller in `HontisHSAC.API/Controllers`
5. Test in Swagger UI

### Adding Frontend Features
1. Create/update types in `src/types`
2. Add API methods in `src/lib/api.ts`
3. Create components in `src/components`
4. Create page in `src/pages`
5. Update routing in `src/App.tsx`

---

## Part 9: Deployment

### Backend Deployment to Azure

1. **Publish from Visual Studio**
   - Right-click `HontisHSAC.API` project
   - Select "Publish"
   - Choose "Azure" > "Azure App Service (Windows)"
   - Create new or select existing App Service
   - Update connection string in Azure App Service configuration

2. **Update CORS Settings**
   - In Azure App Service, add frontend URL to CORS allowed origins
   - Or update appsettings.json CORS settings

### Frontend Deployment

The frontend can be deployed to:
- Azure Static Web Apps
- Vercel
- Netlify
- Any static hosting service

Build command:
```bash
npm run build
```

Output directory: `dist/`

---

## Part 10: Security Considerations

### Important Security Settings

1. **JWT Secret Key**
   - Change the default JWT secret in production
   - Use a strong, random key (minimum 32 characters)
   - Store in Azure Key Vault or environment variables

2. **Connection Strings**
   - Never commit connection strings with passwords
   - Use Azure Key Vault for production
   - Use managed identities when possible

3. **CORS**
   - Update allowed origins for production domains
   - Never use "*" in production

4. **HTTPS**
   - Always use HTTPS in production
   - Configure SSL certificates properly

---

## Part 11: Support & Additional Resources

### Documentation
- ASP.NET Core: https://docs.microsoft.com/aspnet/core
- Entity Framework Core: https://docs.microsoft.com/ef/core
- React: https://react.dev
- TypeScript: https://www.typescriptlang.org/docs

### Common Commands

#### Backend (Package Manager Console)
```powershell
Add-Migration MigrationName    # Create new migration
Update-Database                # Apply migrations
Remove-Migration               # Remove last migration
Drop-Database                  # Drop database
```

#### Frontend (Terminal)
```bash
npm run dev                    # Start development server
npm run build                  # Build for production
npm run preview               # Preview production build
npm run lint                  # Run linter
```

---

## Success Checklist

- [ ] SQL Server installed and running
- [ ] Database created (HontisHSAC)
- [ ] Visual Studio 2022 installed
- [ ] Backend solution opens without errors
- [ ] NuGet packages restored
- [ ] Connection string configured
- [ ] Database migrations applied successfully
- [ ] All database tables exist
- [ ] Backend API runs and Swagger UI loads
- [ ] Can login with admin credentials in Swagger
- [ ] Node.js installed
- [ ] Frontend dependencies installed (npm install)
- [ ] Environment variables configured (.env)
- [ ] Frontend runs (npm run dev)
- [ ] Can access login page
- [ ] Can login and see dashboard
- [ ] All features working (Users, Roles, Permissions)

---

## Need Help?

If you encounter issues:
1. Check the troubleshooting section above
2. Review error messages carefully
3. Verify all prerequisites are installed
4. Check database connection first
5. Ensure both backend and frontend are running
6. Check browser console for frontend errors
7. Check Visual Studio output window for backend errors

---

**Version**: 1.0
**Last Updated**: January 2026
**Framework**: .NET 8.0, React 18, TypeScript 5
