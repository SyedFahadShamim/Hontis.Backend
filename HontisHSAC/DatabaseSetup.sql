-- ============================================
-- Hontis HSAC Database Setup Script
-- Database: Azure SQL Server / SQL Server 2019+
-- ============================================
-- NOTE: This script is for reference only.
-- Entity Framework Core migrations will create these tables automatically.
-- Use this only if you need to create the database schema manually.
-- ============================================

-- Create Database (Run separately if needed)
-- CREATE DATABASE HontisHSAC;
-- GO

USE HontisHSAC;
GO

-- ============================================
-- Drop existing tables if they exist
-- ============================================
IF OBJECT_ID('dbo.ProductPriceHistory', 'U') IS NOT NULL DROP TABLE dbo.ProductPriceHistory;
IF OBJECT_ID('dbo.ProductMaster', 'U') IS NOT NULL DROP TABLE dbo.ProductMaster;
IF OBJECT_ID('dbo.SecurityAuditLogs', 'U') IS NOT NULL DROP TABLE dbo.SecurityAuditLogs;
IF OBJECT_ID('dbo.AppRolePermissions', 'U') IS NOT NULL DROP TABLE dbo.AppRolePermissions;
IF OBJECT_ID('dbo.AppUserRoles', 'U') IS NOT NULL DROP TABLE dbo.AppUserRoles;
IF OBJECT_ID('dbo.AppPermissions', 'U') IS NOT NULL DROP TABLE dbo.AppPermissions;
IF OBJECT_ID('dbo.AppRoles', 'U') IS NOT NULL DROP TABLE dbo.AppRoles;
IF OBJECT_ID('dbo.AppUsers', 'U') IS NOT NULL DROP TABLE dbo.AppUsers;
IF OBJECT_ID('dbo.ProductCategories', 'U') IS NOT NULL DROP TABLE dbo.ProductCategories;
IF OBJECT_ID('dbo.Manufacturers', 'U') IS NOT NULL DROP TABLE dbo.Manufacturers;
IF OBJECT_ID('dbo.Suppliers', 'U') IS NOT NULL DROP TABLE dbo.Suppliers;
IF OBJECT_ID('dbo.DosageForms', 'U') IS NOT NULL DROP TABLE dbo.DosageForms;
IF OBJECT_ID('dbo.Molecules', 'U') IS NOT NULL DROP TABLE dbo.Molecules;
IF OBJECT_ID('dbo.TaxTypes', 'U') IS NOT NULL DROP TABLE dbo.TaxTypes;
GO

-- ============================================
-- Create Tables
-- ============================================

-- Users Table
CREATE TABLE dbo.AppUsers (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL UNIQUE,
    Email NVARCHAR(255) NOT NULL UNIQUE,
    FullName NVARCHAR(255) NOT NULL,
    PasswordHash NVARCHAR(MAX) NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    LastLoginOn DATETIME2 NULL,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NOT NULL DEFAULT 'system',
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL
);
GO

-- Roles Table
CREATE TABLE dbo.AppRoles (
    RoleId INT IDENTITY(1,1) PRIMARY KEY,
    RoleCode NVARCHAR(50) NOT NULL UNIQUE,
    RoleName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NOT NULL DEFAULT 'system',
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL
);
GO

-- Permissions Table
CREATE TABLE dbo.AppPermissions (
    PermissionId INT IDENTITY(1,1) PRIMARY KEY,
    PermissionCode NVARCHAR(50) NOT NULL UNIQUE,
    PermissionName NVARCHAR(100) NOT NULL,
    ModuleName NVARCHAR(100) NOT NULL,
    Description NVARCHAR(500) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

-- User-Role Junction Table
CREATE TABLE dbo.AppUserRoles (
    UserRoleId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL,
    RoleId INT NOT NULL,
    AssignedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    AssignedBy NVARCHAR(100) NOT NULL DEFAULT 'system',
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_AppUserRoles_Users FOREIGN KEY (UserId) REFERENCES dbo.AppUsers(UserId) ON DELETE CASCADE,
    CONSTRAINT FK_AppUserRoles_Roles FOREIGN KEY (RoleId) REFERENCES dbo.AppRoles(RoleId) ON DELETE CASCADE,
    CONSTRAINT UQ_AppUserRoles_UserRole UNIQUE (UserId, RoleId)
);
GO

-- Role-Permission Junction Table
CREATE TABLE dbo.AppRolePermissions (
    RolePermissionId INT IDENTITY(1,1) PRIMARY KEY,
    RoleId INT NOT NULL,
    PermissionId INT NOT NULL,
    GrantedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    GrantedBy NVARCHAR(100) NOT NULL DEFAULT 'system',
    IsActive BIT NOT NULL DEFAULT 1,
    CONSTRAINT FK_AppRolePermissions_Roles FOREIGN KEY (RoleId) REFERENCES dbo.AppRoles(RoleId) ON DELETE CASCADE,
    CONSTRAINT FK_AppRolePermissions_Permissions FOREIGN KEY (PermissionId) REFERENCES dbo.AppPermissions(PermissionId) ON DELETE CASCADE,
    CONSTRAINT UQ_AppRolePermissions_RolePermission UNIQUE (RoleId, PermissionId)
);
GO

-- Security Audit Log Table
CREATE TABLE dbo.SecurityAuditLogs (
    AuditId INT IDENTITY(1,1) PRIMARY KEY,
    EventType NVARCHAR(100) NOT NULL,
    EventData NVARCHAR(MAX) NULL,
    ActorUserId INT NULL,
    TargetUserId INT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CONSTRAINT FK_SecurityAuditLogs_ActorUser FOREIGN KEY (ActorUserId) REFERENCES dbo.AppUsers(UserId) ON DELETE NO ACTION,
    CONSTRAINT FK_SecurityAuditLogs_TargetUser FOREIGN KEY (TargetUserId) REFERENCES dbo.AppUsers(UserId) ON DELETE NO ACTION
);
GO

-- Product Categories Table
CREATE TABLE dbo.ProductCategories (
    CategoryId BIGINT IDENTITY(1,1) PRIMARY KEY,
    CategoryCode NVARCHAR(50) NOT NULL UNIQUE,
    CategoryName NVARCHAR(200) NOT NULL,
    Description NVARCHAR(500) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    SortOrder INT NOT NULL DEFAULT 0,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NULL,
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL
);
GO

-- Manufacturers Table
CREATE TABLE dbo.Manufacturers (
    ManufacturerId BIGINT IDENTITY(1,1) PRIMARY KEY,
    ManufacturerCode NVARCHAR(50) NOT NULL UNIQUE,
    ManufacturerName NVARCHAR(200) NOT NULL,
    Country NVARCHAR(100) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NULL,
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL
);
GO

-- Suppliers Table
CREATE TABLE dbo.Suppliers (
    SupplierId BIGINT IDENTITY(1,1) PRIMARY KEY,
    SupplierCode NVARCHAR(50) NOT NULL UNIQUE,
    SupplierName NVARCHAR(200) NOT NULL,
    City NVARCHAR(120) NULL,
    Country NVARCHAR(100) NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NULL,
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL
);
GO

-- Dosage Forms Table
CREATE TABLE dbo.DosageForms (
    DosageFormId BIGINT IDENTITY(1,1) PRIMARY KEY,
    DosageFormCode NVARCHAR(50) NOT NULL UNIQUE,
    DosageFormName NVARCHAR(150) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NULL,
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL
);
GO

-- Molecules Table
CREATE TABLE dbo.Molecules (
    MoleculeId BIGINT IDENTITY(1,1) PRIMARY KEY,
    MoleculeCode NVARCHAR(50) NOT NULL UNIQUE,
    MoleculeName NVARCHAR(200) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NULL,
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL
);
GO

-- Tax Types Table
CREATE TABLE dbo.TaxTypes (
    TaxTypeId BIGINT IDENTITY(1,1) PRIMARY KEY,
    TaxTypeCode NVARCHAR(50) NOT NULL UNIQUE,
    TaxTypeName NVARCHAR(100) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NULL,
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL
);
GO

-- Product Master Table
CREATE TABLE dbo.ProductMaster (
    ProductId BIGINT IDENTITY(1,1) PRIMARY KEY,
    HontisProductCode NVARCHAR(50) NOT NULL UNIQUE,
    ProductName NVARCHAR(300) NOT NULL,
    BrandName NVARCHAR(200) NULL,
    DosageFormCode NVARCHAR(50) NULL,
    CategoryCode NVARCHAR(50) NULL,
    ManufacturerCode NVARCHAR(50) NULL,
    SupplierCode NVARCHAR(50) NULL,
    PrimaryMoleculeCode NVARCHAR(50) NULL,
    SalesTaxTypeCode NVARCHAR(50) NULL,
    SalesTaxValue DECIMAL(18,4) NOT NULL DEFAULT 0,
    AdvIncomeTaxTypeCode NVARCHAR(50) NULL,
    AdvIncomeTaxValue DECIMAL(18,4) NOT NULL DEFAULT 0,
    MrpCurrent DECIMAL(18,4) NOT NULL DEFAULT 0,
    TradePriceCurrent DECIMAL(18,4) NOT NULL DEFAULT 0,
    DistributionPriceCurrent DECIMAL(18,4) NOT NULL DEFAULT 0,
    ProductPriceCurrent DECIMAL(18,4) NOT NULL DEFAULT 0,
    PriceEffectiveFrom DATETIME2 NULL,
    LifecycleStatus NVARCHAR(30) NOT NULL DEFAULT 'Draft',
    CurrentSkuPriceCode NVARCHAR(60) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NULL,
    UpdatedOn DATETIME2 NULL,
    UpdatedBy NVARCHAR(100) NULL,
    CONSTRAINT FK_ProductMaster_DosageForm FOREIGN KEY (DosageFormCode) REFERENCES dbo.DosageForms(DosageFormCode),
    CONSTRAINT FK_ProductMaster_Category FOREIGN KEY (CategoryCode) REFERENCES dbo.ProductCategories(CategoryCode),
    CONSTRAINT FK_ProductMaster_Manufacturer FOREIGN KEY (ManufacturerCode) REFERENCES dbo.Manufacturers(ManufacturerCode),
    CONSTRAINT FK_ProductMaster_Supplier FOREIGN KEY (SupplierCode) REFERENCES dbo.Suppliers(SupplierCode),
    CONSTRAINT FK_ProductMaster_Molecule FOREIGN KEY (PrimaryMoleculeCode) REFERENCES dbo.Molecules(MoleculeCode),
    CONSTRAINT FK_ProductMaster_SalesTaxType FOREIGN KEY (SalesTaxTypeCode) REFERENCES dbo.TaxTypes(TaxTypeCode),
    CONSTRAINT FK_ProductMaster_AdvIncomeTaxType FOREIGN KEY (AdvIncomeTaxTypeCode) REFERENCES dbo.TaxTypes(TaxTypeCode)
);
GO

-- Product Price History Table
CREATE TABLE dbo.ProductPriceHistory (
    PriceHistoryId BIGINT IDENTITY(1,1) PRIMARY KEY,
    HontisProductCode NVARCHAR(50) NOT NULL,
    PriceTypeCode NVARCHAR(30) NOT NULL,
    PriceValue DECIMAL(18,4) NOT NULL DEFAULT 0,
    Currency NVARCHAR(10) NOT NULL DEFAULT 'PKR',
    EffectiveFrom DATETIME2 NOT NULL,
    EffectiveTo DATETIME2 NULL,
    SkuPriceCode NVARCHAR(60) NOT NULL,
    Source NVARCHAR(50) NULL,
    Notes NVARCHAR(500) NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedOn DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    CreatedBy NVARCHAR(100) NULL,
    CONSTRAINT FK_ProductPriceHistory_Product FOREIGN KEY (HontisProductCode) REFERENCES dbo.ProductMaster(HontisProductCode) ON DELETE CASCADE,
    CONSTRAINT UQ_ProductPriceHistory_Code_Sku_Type UNIQUE (HontisProductCode, SkuPriceCode, PriceTypeCode)
);
GO

-- ============================================
-- Create Indexes for Performance
-- ============================================

CREATE INDEX IX_AppUsers_Username ON dbo.AppUsers(Username);
CREATE INDEX IX_AppUsers_Email ON dbo.AppUsers(Email);
CREATE INDEX IX_AppUsers_IsActive ON dbo.AppUsers(IsActive);

CREATE INDEX IX_AppRoles_RoleCode ON dbo.AppRoles(RoleCode);
CREATE INDEX IX_AppRoles_IsActive ON dbo.AppRoles(IsActive);

CREATE INDEX IX_AppPermissions_PermissionCode ON dbo.AppPermissions(PermissionCode);
CREATE INDEX IX_AppPermissions_ModuleName ON dbo.AppPermissions(ModuleName);

CREATE INDEX IX_AppUserRoles_UserId ON dbo.AppUserRoles(UserId);
CREATE INDEX IX_AppUserRoles_RoleId ON dbo.AppUserRoles(RoleId);

CREATE INDEX IX_AppRolePermissions_RoleId ON dbo.AppRolePermissions(RoleId);
CREATE INDEX IX_AppRolePermissions_PermissionId ON dbo.AppRolePermissions(PermissionId);

CREATE INDEX IX_SecurityAuditLogs_EventType ON dbo.SecurityAuditLogs(EventType);
CREATE INDEX IX_SecurityAuditLogs_ActorUserId ON dbo.SecurityAuditLogs(ActorUserId);
CREATE INDEX IX_SecurityAuditLogs_Timestamp ON dbo.SecurityAuditLogs(Timestamp);

CREATE INDEX IX_ProductCategories_CategoryCode ON dbo.ProductCategories(CategoryCode);
CREATE INDEX IX_ProductCategories_Status ON dbo.ProductCategories(Status);

CREATE INDEX IX_Manufacturers_ManufacturerCode ON dbo.Manufacturers(ManufacturerCode);
CREATE INDEX IX_Manufacturers_Status ON dbo.Manufacturers(Status);

CREATE INDEX IX_Suppliers_SupplierCode ON dbo.Suppliers(SupplierCode);
CREATE INDEX IX_Suppliers_Status ON dbo.Suppliers(Status);

CREATE INDEX IX_DosageForms_DosageFormCode ON dbo.DosageForms(DosageFormCode);
CREATE INDEX IX_DosageForms_Status ON dbo.DosageForms(Status);

CREATE INDEX IX_Molecules_MoleculeCode ON dbo.Molecules(MoleculeCode);
CREATE INDEX IX_Molecules_Status ON dbo.Molecules(Status);

CREATE INDEX IX_TaxTypes_TaxTypeCode ON dbo.TaxTypes(TaxTypeCode);
CREATE INDEX IX_TaxTypes_Status ON dbo.TaxTypes(Status);

CREATE INDEX IX_ProductMaster_HontisProductCode ON dbo.ProductMaster(HontisProductCode);
CREATE INDEX IX_ProductMaster_ProductName ON dbo.ProductMaster(ProductName);
CREATE INDEX IX_ProductMaster_LifecycleStatus ON dbo.ProductMaster(LifecycleStatus);
CREATE INDEX IX_ProductMaster_CategoryCode ON dbo.ProductMaster(CategoryCode);
CREATE INDEX IX_ProductMaster_ManufacturerCode ON dbo.ProductMaster(ManufacturerCode);
CREATE INDEX IX_ProductMaster_SupplierCode ON dbo.ProductMaster(SupplierCode);
CREATE INDEX IX_ProductMaster_DosageFormCode ON dbo.ProductMaster(DosageFormCode);
CREATE INDEX IX_ProductMaster_PrimaryMoleculeCode ON dbo.ProductMaster(PrimaryMoleculeCode);

CREATE INDEX IX_ProductPriceHistory_ProductCode ON dbo.ProductPriceHistory(HontisProductCode);
CREATE INDEX IX_ProductPriceHistory_EffectiveFrom ON dbo.ProductPriceHistory(EffectiveFrom);
GO

-- ============================================
-- Seed Initial Data
-- ============================================

-- Insert Permissions
INSERT INTO dbo.AppPermissions (PermissionCode, PermissionName, ModuleName, Description) VALUES
('USER_CREATE', 'Create User', 'User Management', 'Create new users in the system'),
('USER_READ', 'Read User', 'User Management', 'View user details'),
('USER_UPDATE', 'Update User', 'User Management', 'Update user information'),
('USER_DELETE', 'Delete User', 'User Management', 'Delete users from the system'),
('USER_ACTIVATE', 'Activate/Deactivate User', 'User Management', 'Enable or disable user accounts'),
('USER_RESET_PASSWORD', 'Reset User Password', 'User Management', 'Reset user passwords'),
('USER_ASSIGN_ROLES', 'Assign Roles to User', 'User Management', 'Assign or remove roles from users'),

('ROLE_CREATE', 'Create Role', 'Role Management', 'Create new roles'),
('ROLE_READ', 'Read Role', 'Role Management', 'View role details'),
('ROLE_UPDATE', 'Update Role', 'Role Management', 'Update role information'),
('ROLE_DELETE', 'Delete Role', 'Role Management', 'Delete roles from the system'),
('ROLE_ASSIGN_PERMISSIONS', 'Assign Permissions to Role', 'Role Management', 'Assign or remove permissions from roles'),

('PERMISSION_READ', 'Read Permission', 'Permission Management', 'View permission details'),
('PERMISSION_ASSIGN', 'Assign Permission', 'Permission Management', 'Assign permissions to roles'),

('MASTER_PRODUCT_VIEW', 'View Product Categories', 'Master Data', 'View product category master data'),
('MASTER_PRODUCT_EDIT', 'Edit Product Categories', 'Master Data', 'Create, update, and manage product category master data'),

('MASTER_MANUFACTURER_VIEW', 'View Manufacturers', 'Master Data', 'View manufacturer master data'),
('MASTER_MANUFACTURER_EDIT', 'Edit Manufacturers', 'Master Data', 'Create, update, and manage manufacturer master data'),

('MASTER_SUPPLIER_VIEW', 'View Suppliers', 'Master Data', 'View supplier master data'),
('MASTER_SUPPLIER_EDIT', 'Edit Suppliers', 'Master Data', 'Create, update, and manage supplier master data'),

('MASTER_DOSAGEFORM_VIEW', 'View Dosage Forms', 'Master Data', 'View dosage form master data'),
('MASTER_DOSAGEFORM_EDIT', 'Edit Dosage Forms', 'Master Data', 'Create, update, and manage dosage form master data');
GO

-- Insert Roles
INSERT INTO dbo.AppRoles (RoleCode, RoleName, Description, IsActive) VALUES
('ADMIN', 'Administrator', 'Full system access with all permissions', 1),
('USER_MANAGER', 'User Manager', 'Can manage users and their roles', 1),
('ROLE_MANAGER', 'Role Manager', 'Can manage roles and permissions', 1),
('READ_ONLY', 'Read Only', 'View-only access to system resources', 1);
GO

-- Get Role IDs
DECLARE @AdminRoleId INT = (SELECT RoleId FROM dbo.AppRoles WHERE RoleCode = 'ADMIN');
DECLARE @UserManagerRoleId INT = (SELECT RoleId FROM dbo.AppRoles WHERE RoleCode = 'USER_MANAGER');
DECLARE @RoleManagerRoleId INT = (SELECT RoleId FROM dbo.AppRoles WHERE RoleCode = 'ROLE_MANAGER');
DECLARE @ReadOnlyRoleId INT = (SELECT RoleId FROM dbo.AppRoles WHERE RoleCode = 'READ_ONLY');

-- Assign ALL permissions to Administrator role
INSERT INTO dbo.AppRolePermissions (RoleId, PermissionId, GrantedBy)
SELECT @AdminRoleId, PermissionId, 'system'
FROM dbo.AppPermissions;

-- Assign User Management permissions to User Manager role
INSERT INTO dbo.AppRolePermissions (RoleId, PermissionId, GrantedBy)
SELECT @UserManagerRoleId, PermissionId, 'system'
FROM dbo.AppPermissions
WHERE PermissionCode IN ('USER_CREATE', 'USER_READ', 'USER_UPDATE', 'USER_DELETE', 'USER_ACTIVATE', 'USER_RESET_PASSWORD', 'USER_ASSIGN_ROLES');

-- Assign Role Management permissions to Role Manager role
INSERT INTO dbo.AppRolePermissions (RoleId, PermissionId, GrantedBy)
SELECT @RoleManagerRoleId, PermissionId, 'system'
FROM dbo.AppPermissions
WHERE PermissionCode IN ('ROLE_CREATE', 'ROLE_READ', 'ROLE_UPDATE', 'ROLE_DELETE', 'ROLE_ASSIGN_PERMISSIONS', 'PERMISSION_READ', 'PERMISSION_ASSIGN');

-- Assign Read permissions to Read Only role
INSERT INTO dbo.AppRolePermissions (RoleId, PermissionId, GrantedBy)
SELECT @ReadOnlyRoleId, PermissionId, 'system'
FROM dbo.AppPermissions
WHERE PermissionCode IN ('USER_READ', 'ROLE_READ', 'PERMISSION_READ');
GO

-- Insert Default Admin User
-- Password: Admin@123 (hashed with BCrypt)
INSERT INTO dbo.AppUsers (Username, Email, FullName, PasswordHash, IsActive, CreatedBy) VALUES
('admin', 'admin@hontis.com', 'System Administrator', '$2a$11$YourHashedPasswordHere', 1, 'system');
GO

-- Assign Administrator role to admin user
DECLARE @AdminUserId INT = (SELECT UserId FROM dbo.AppUsers WHERE Username = 'admin');
DECLARE @AdminRoleIdFinal INT = (SELECT RoleId FROM dbo.AppRoles WHERE RoleCode = 'ADMIN');

INSERT INTO dbo.AppUserRoles (UserId, RoleId, AssignedBy) VALUES
(@AdminUserId, @AdminRoleIdFinal, 'system');
GO

-- ============================================
-- Seed Master Data
-- ============================================

-- Insert Product Categories
INSERT INTO dbo.ProductCategories (CategoryCode, CategoryName, Description, Status, SortOrder, CreatedBy) VALUES
('CAT-001', 'Pharmaceuticals', 'Pharmaceutical products', 'Active', 1, 'system'),
('CAT-002', 'Medical Devices', 'Medical equipment and devices', 'Active', 2, 'system');
GO

-- Insert Manufacturers
INSERT INTO dbo.Manufacturers (ManufacturerCode, ManufacturerName, Country, Status, CreatedBy) VALUES
('MFG-001', 'Global Pharma Inc', 'United States', 'Active', 'system'),
('MFG-002', 'Cenurgy Pharma', 'Pakistan', 'Active', 'system');
GO

-- Insert Suppliers
INSERT INTO dbo.Suppliers (SupplierCode, SupplierName, City, Country, Status, CreatedBy) VALUES
('SUP-001', 'Cenurgy Pharma Islamabad', 'Islamabad', 'Pakistan', 'Active', 'system'),
('SUP-002', 'ABC Supply Chain', 'Karachi', 'Pakistan', 'Active', 'system');
GO

-- Insert Dosage Forms
INSERT INTO dbo.DosageForms (DosageFormCode, DosageFormName, Status, CreatedBy) VALUES
('DF-SYR', 'Syrup', 'Active', 'system'),
('DF-TAB', 'Tablet', 'Active', 'system'),
('DF-CAP', 'Capsule', 'Active', 'system'),
('DF-INJ', 'Injection', 'Active', 'system');
GO

-- Insert Molecules
INSERT INTO dbo.Molecules (MoleculeCode, MoleculeName, Status, CreatedBy) VALUES
('MOL-IVYLEAF', 'Ivy Leaf Extract', 'Active', 'system'),
('MOL-PARACETAMOL', 'Paracetamol', 'Active', 'system'),
('MOL-IBUPROFEN', 'Ibuprofen', 'Active', 'system');
GO

-- Insert Tax Types
INSERT INTO dbo.TaxTypes (TaxTypeCode, TaxTypeName, Status, CreatedBy) VALUES
('PERCENT', 'Percentage', 'Active', 'system'),
('PER_UNIT', 'Per Unit', 'Active', 'system');
GO

-- Insert Product Master
INSERT INTO dbo.ProductMaster (
    HontisProductCode, ProductName, BrandName, DosageFormCode,
    CategoryCode, ManufacturerCode, SupplierCode, PrimaryMoleculeCode,
    SalesTaxTypeCode, SalesTaxValue, AdvIncomeTaxTypeCode, AdvIncomeTaxValue,
    MrpCurrent, TradePriceCurrent, DistributionPriceCurrent, ProductPriceCurrent,
    PriceEffectiveFrom, LifecycleStatus, CurrentSkuPriceCode, CreatedBy
) VALUES
(
    'HTS-KOFF-120', 'Kuff-Off Syrup', 'Kuff-Off', 'DF-SYR',
    'CAT-001', 'MFG-001', 'SUP-001', 'MOL-IVYLEAF',
    'PERCENT', 7.50, 'PERCENT', 1.00,
    250.00, 212.50, 61.50, 200.00,
    '2025-01-01', 'Active', 'INIT-2025-01', 'system'
),
(
    'HTS-PARA-500', 'Panadol Extra 500mg Tablet', 'Panadol', 'DF-TAB',
    'CAT-001', 'MFG-002', 'SUP-002', 'MOL-PARACETAMOL',
    'PERCENT', 17.00, 'PERCENT', 1.00,
    120.00, 96.00, 84.00, 72.00,
    '2025-01-01', 'Active', 'INIT-2025-01', 'system'
);
GO

-- Insert Initial Price History (4 rows per product)
INSERT INTO dbo.ProductPriceHistory (HontisProductCode, PriceTypeCode, PriceValue, Currency, EffectiveFrom, SkuPriceCode, Source, CreatedBy) VALUES
('HTS-KOFF-120', 'MRP', 350.00, 'PKR', GETUTCDATE(), 'INIT-2025-01', 'Initial Seed', 'system'),
('HTS-KOFF-120', 'TRADE', 280.00, 'PKR', GETUTCDATE(), 'INIT-2025-01', 'Initial Seed', 'system'),
('HTS-KOFF-120', 'DISTRIBUTION', 245.00, 'PKR', GETUTCDATE(), 'INIT-2025-01', 'Initial Seed', 'system'),
('HTS-KOFF-120', 'PRODUCT', 210.00, 'PKR', GETUTCDATE(), 'INIT-2025-01', 'Initial Seed', 'system'),
('HTS-PARA-500', 'MRP', 120.00, 'PKR', GETUTCDATE(), 'INIT-2025-01', 'Initial Seed', 'system'),
('HTS-PARA-500', 'TRADE', 96.00, 'PKR', GETUTCDATE(), 'INIT-2025-01', 'Initial Seed', 'system'),
('HTS-PARA-500', 'DISTRIBUTION', 84.00, 'PKR', GETUTCDATE(), 'INIT-2025-01', 'Initial Seed', 'system'),
('HTS-PARA-500', 'PRODUCT', 72.00, 'PKR', GETUTCDATE(), 'INIT-2025-01', 'Initial Seed', 'system');
GO

-- ============================================
-- Verify Data
-- ============================================

PRINT 'Database setup completed successfully!';
PRINT '';
PRINT 'Summary:';
PRINT 'Users: ' + CAST((SELECT COUNT(*) FROM dbo.AppUsers) AS NVARCHAR(10));
PRINT 'Roles: ' + CAST((SELECT COUNT(*) FROM dbo.AppRoles) AS NVARCHAR(10));
PRINT 'Permissions: ' + CAST((SELECT COUNT(*) FROM dbo.AppPermissions) AS NVARCHAR(10));
PRINT 'User-Role Assignments: ' + CAST((SELECT COUNT(*) FROM dbo.AppUserRoles) AS NVARCHAR(10));
PRINT 'Role-Permission Assignments: ' + CAST((SELECT COUNT(*) FROM dbo.AppRolePermissions) AS NVARCHAR(10));
PRINT '';
PRINT 'Master Data:';
PRINT 'Product Categories: ' + CAST((SELECT COUNT(*) FROM dbo.ProductCategories) AS NVARCHAR(10));
PRINT 'Manufacturers: ' + CAST((SELECT COUNT(*) FROM dbo.Manufacturers) AS NVARCHAR(10));
PRINT 'Suppliers: ' + CAST((SELECT COUNT(*) FROM dbo.Suppliers) AS NVARCHAR(10));
PRINT 'Dosage Forms: ' + CAST((SELECT COUNT(*) FROM dbo.DosageForms) AS NVARCHAR(10));
PRINT 'Molecules: ' + CAST((SELECT COUNT(*) FROM dbo.Molecules) AS NVARCHAR(10));
PRINT 'Tax Types: ' + CAST((SELECT COUNT(*) FROM dbo.TaxTypes) AS NVARCHAR(10));
PRINT 'Products: ' + CAST((SELECT COUNT(*) FROM dbo.ProductMaster) AS NVARCHAR(10));
PRINT 'Product Price History: ' + CAST((SELECT COUNT(*) FROM dbo.ProductPriceHistory) AS NVARCHAR(10));
PRINT '';
PRINT 'Default Admin Credentials:';
PRINT 'Username: admin';
PRINT 'Password: Admin@123';
GO

-- ============================================
-- Additional Useful Queries
-- ============================================

-- View all users with their roles
-- SELECT u.Username, u.Email, r.RoleName
-- FROM dbo.AppUsers u
-- LEFT JOIN dbo.AppUserRoles ur ON u.UserId = ur.UserId
-- LEFT JOIN dbo.AppRoles r ON ur.RoleId = r.RoleId;

-- View all roles with their permissions
-- SELECT r.RoleName, p.PermissionName, p.ModuleName
-- FROM dbo.AppRoles r
-- LEFT JOIN dbo.AppRolePermissions rp ON r.RoleId = rp.RoleId
-- LEFT JOIN dbo.AppPermissions p ON rp.PermissionId = p.PermissionId
-- ORDER BY r.RoleName, p.ModuleName, p.PermissionName;

-- View user permissions (through roles)
-- SELECT DISTINCT u.Username, p.PermissionCode, p.PermissionName
-- FROM dbo.AppUsers u
-- JOIN dbo.AppUserRoles ur ON u.UserId = ur.UserId
-- JOIN dbo.AppRoles r ON ur.RoleId = r.RoleId
-- JOIN dbo.AppRolePermissions rp ON r.RoleId = rp.RoleId
-- JOIN dbo.AppPermissions p ON rp.PermissionId = p.PermissionId
-- WHERE u.Username = 'admin';
