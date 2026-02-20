-- ============================================
-- Database Schema Migration
-- Add Missing Columns for Base Entity Properties
-- ============================================
-- This script adds IsActive and CreatedOn columns to tables that are missing them
-- Execute this against your database if tables were created before the schema update
-- ============================================

USE HontisHSAC;
GO

-- Add IsActive and CreatedOn to AppPermissions if they don't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppPermissions') AND name = 'IsActive')
BEGIN
    ALTER TABLE dbo.AppPermissions
    ADD IsActive BIT NOT NULL CONSTRAINT DF_AppPermissions_IsActive DEFAULT 1;
    PRINT 'Added IsActive column to AppPermissions';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppPermissions') AND name = 'CreatedOn')
BEGIN
    ALTER TABLE dbo.AppPermissions
    ADD CreatedOn DATETIME2 NOT NULL CONSTRAINT DF_AppPermissions_CreatedOn DEFAULT GETUTCDATE();
    PRINT 'Added CreatedOn column to AppPermissions';
END

-- Add CreatedOn to AppUserRoles if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppUserRoles') AND name = 'CreatedOn')
BEGIN
    ALTER TABLE dbo.AppUserRoles
    ADD CreatedOn DATETIME2 NOT NULL CONSTRAINT DF_AppUserRoles_CreatedOn DEFAULT GETUTCDATE();
    PRINT 'Added CreatedOn column to AppUserRoles';
END

-- Add IsActive to AppUserRoles if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppUserRoles') AND name = 'IsActive')
BEGIN
    ALTER TABLE dbo.AppUserRoles
    ADD IsActive BIT NOT NULL CONSTRAINT DF_AppUserRoles_IsActive DEFAULT 1;
    PRINT 'Added IsActive column to AppUserRoles';
END

-- Add CreatedOn to AppRolePermissions if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppRolePermissions') AND name = 'CreatedOn')
BEGIN
    ALTER TABLE dbo.AppRolePermissions
    ADD CreatedOn DATETIME2 NOT NULL CONSTRAINT DF_AppRolePermissions_CreatedOn DEFAULT GETUTCDATE();
    PRINT 'Added CreatedOn column to AppRolePermissions';
END

-- Add IsActive to AppRolePermissions if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppRolePermissions') AND name = 'IsActive')
BEGIN
    ALTER TABLE dbo.AppRolePermissions
    ADD IsActive BIT NOT NULL CONSTRAINT DF_AppRolePermissions_IsActive DEFAULT 1;
    PRINT 'Added IsActive column to AppRolePermissions';
END

-- Add IsActive and CreatedOn to SecurityAuditLogs if they don't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.SecurityAuditLogs') AND name = 'IsActive')
BEGIN
    ALTER TABLE dbo.SecurityAuditLogs
    ADD IsActive BIT NOT NULL CONSTRAINT DF_SecurityAuditLogs_IsActive DEFAULT 1;
    PRINT 'Added IsActive column to SecurityAuditLogs';
END

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.SecurityAuditLogs') AND name = 'CreatedOn')
BEGIN
    ALTER TABLE dbo.SecurityAuditLogs
    ADD CreatedOn DATETIME2 NOT NULL CONSTRAINT DF_SecurityAuditLogs_CreatedOn DEFAULT GETUTCDATE();
    PRINT 'Added CreatedOn column to SecurityAuditLogs';
END

-- Add CreatedOn to AppUsers if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppUsers') AND name = 'CreatedOn')
BEGIN
    ALTER TABLE dbo.AppUsers
    ADD CreatedOn DATETIME2 NOT NULL CONSTRAINT DF_AppUsers_CreatedOn DEFAULT GETUTCDATE();
    PRINT 'Added CreatedOn column to AppUsers';
END

-- Add CreatedOn to AppRoles if it doesn't exist
IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('dbo.AppRoles') AND name = 'CreatedOn')
BEGIN
    ALTER TABLE dbo.AppRoles
    ADD CreatedOn DATETIME2 NOT NULL CONSTRAINT DF_AppRoles_CreatedOn DEFAULT GETUTCDATE();
    PRINT 'Added CreatedOn column to AppRoles';
END

GO

PRINT 'Migration completed successfully';
