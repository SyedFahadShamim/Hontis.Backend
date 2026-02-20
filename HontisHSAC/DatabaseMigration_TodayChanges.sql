-- ============================================
-- Today's DB Schema Changes
-- ProductMaster update + ProductPriceHistory
-- ============================================
-- Use this script when upgrading an existing database
-- to the new ProductMaster schema and ProductPriceHistory table.
-- ============================================

USE HontisHSAC;
GO

-- Rename legacy tables if they exist
IF OBJECT_ID('dbo.Molecule', 'U') IS NOT NULL AND OBJECT_ID('dbo.Molecules', 'U') IS NULL
BEGIN
    EXEC sp_rename 'dbo.Molecule', 'Molecules';
    PRINT 'Renamed table Molecule -> Molecules';
END

IF OBJECT_ID('dbo.TaxType', 'U') IS NOT NULL AND OBJECT_ID('dbo.TaxTypes', 'U') IS NULL
BEGIN
    EXEC sp_rename 'dbo.TaxType', 'TaxTypes';
    PRINT 'Renamed table TaxType -> TaxTypes';
END

-- Align Molecules/TaxTypes column lengths with ProductMaster FK columns
IF OBJECT_ID('dbo.Molecules', 'U') IS NOT NULL AND COL_LENGTH('dbo.Molecules', 'MoleculeCode') IS NOT NULL
BEGIN
    -- Drop FK before touching Molecules unique constraints
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_Molecule')
        ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_Molecule;

    DECLARE @dropMolSql NVARCHAR(MAX) = '';

    -- Drop unique constraints on MoleculeCode
    SELECT @dropMolSql = @dropMolSql + 'ALTER TABLE dbo.Molecules DROP CONSTRAINT [' + kc.name + '];' + CHAR(13)
    FROM sys.key_constraints kc
    JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE kc.parent_object_id = OBJECT_ID('dbo.Molecules')
      AND c.name = 'MoleculeCode';

    -- Drop non-constraint indexes on MoleculeCode
    SELECT @dropMolSql = @dropMolSql + 'DROP INDEX [' + i.name + '] ON dbo.Molecules;' + CHAR(13)
    FROM sys.indexes i
    JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    LEFT JOIN sys.key_constraints kc ON kc.parent_object_id = i.object_id AND kc.unique_index_id = i.index_id
    WHERE i.object_id = OBJECT_ID('dbo.Molecules')
      AND c.name = 'MoleculeCode'
      AND i.is_primary_key = 0
      AND kc.name IS NULL;

    IF LEN(@dropMolSql) > 0
        EXEC sp_executesql @dropMolSql;

    ALTER TABLE dbo.Molecules ALTER COLUMN MoleculeCode NVARCHAR(50) NOT NULL;

    -- Ensure unique constraint for MoleculeCode
    IF NOT EXISTS (
        SELECT 1
        FROM sys.key_constraints kc
        JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
        JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
        WHERE kc.parent_object_id = OBJECT_ID('dbo.Molecules')
          AND kc.type = 'UQ'
          AND c.name = 'MoleculeCode'
    )
        ALTER TABLE dbo.Molecules ADD CONSTRAINT UQ_Molecules_MoleculeCode UNIQUE (MoleculeCode);

    -- Recreate index for MoleculeCode
    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Molecules_MoleculeCode' AND object_id = OBJECT_ID('dbo.Molecules'))
        CREATE INDEX IX_Molecules_MoleculeCode ON dbo.Molecules(MoleculeCode);
END

IF OBJECT_ID('dbo.TaxTypes', 'U') IS NOT NULL AND COL_LENGTH('dbo.TaxTypes', 'TaxTypeCode') IS NOT NULL
BEGIN
    -- Drop FK before touching TaxTypes unique constraints
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_SalesTaxType')
        ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_SalesTaxType;
    IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_AdvIncomeTaxType')
        ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_AdvIncomeTaxType;

    DECLARE @dropTaxSql NVARCHAR(MAX) = '';

    -- Drop unique constraints on TaxTypeCode
    SELECT @dropTaxSql = @dropTaxSql + 'ALTER TABLE dbo.TaxTypes DROP CONSTRAINT [' + kc.name + '];' + CHAR(13)
    FROM sys.key_constraints kc
    JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    WHERE kc.parent_object_id = OBJECT_ID('dbo.TaxTypes')
      AND c.name = 'TaxTypeCode';

    -- Drop non-constraint indexes on TaxTypeCode
    SELECT @dropTaxSql = @dropTaxSql + 'DROP INDEX [' + i.name + '] ON dbo.TaxTypes;' + CHAR(13)
    FROM sys.indexes i
    JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
    JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
    LEFT JOIN sys.key_constraints kc ON kc.parent_object_id = i.object_id AND kc.unique_index_id = i.index_id
    WHERE i.object_id = OBJECT_ID('dbo.TaxTypes')
      AND c.name = 'TaxTypeCode'
      AND i.is_primary_key = 0
      AND kc.name IS NULL;

    IF LEN(@dropTaxSql) > 0
        EXEC sp_executesql @dropTaxSql;

    ALTER TABLE dbo.TaxTypes ALTER COLUMN TaxTypeCode NVARCHAR(50) NOT NULL;

    -- Ensure unique constraint for TaxTypeCode
    IF NOT EXISTS (
        SELECT 1
        FROM sys.key_constraints kc
        JOIN sys.index_columns ic ON ic.object_id = kc.parent_object_id AND ic.index_id = kc.unique_index_id
        JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
        WHERE kc.parent_object_id = OBJECT_ID('dbo.TaxTypes')
          AND kc.type = 'UQ'
          AND c.name = 'TaxTypeCode'
    )
        ALTER TABLE dbo.TaxTypes ADD CONSTRAINT UQ_TaxTypes_TaxTypeCode UNIQUE (TaxTypeCode);

    IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_TaxTypes_TaxTypeCode' AND object_id = OBJECT_ID('dbo.TaxTypes'))
        CREATE INDEX IX_TaxTypes_TaxTypeCode ON dbo.TaxTypes(TaxTypeCode);
END

-- Drop dependent foreign keys and indexes before altering columns
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_DosageForm')
    ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_DosageForm;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_Category')
    ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_Category;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_Manufacturer')
    ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_Manufacturer;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_Supplier')
    ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_Supplier;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_Molecule')
    ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_Molecule;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_SalesTaxType')
    ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_SalesTaxType;
IF EXISTS (SELECT 1 FROM sys.foreign_keys WHERE name = 'FK_ProductMaster_AdvIncomeTaxType')
    ALTER TABLE dbo.ProductMaster DROP CONSTRAINT FK_ProductMaster_AdvIncomeTaxType;

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_ProductMaster_PrimaryMoleculeCode' AND object_id = OBJECT_ID('dbo.ProductMaster'))
    DROP INDEX IX_ProductMaster_PrimaryMoleculeCode ON dbo.ProductMaster;

-- Update ProductMaster columns (non-destructive where possible)
IF COL_LENGTH('dbo.ProductMaster', 'ProductName') IS NOT NULL
BEGIN
    ALTER TABLE dbo.ProductMaster ALTER COLUMN ProductName NVARCHAR(300) NOT NULL;
END

-- Make optional foreign key code columns nullable
IF COL_LENGTH('dbo.ProductMaster', 'DosageFormCode') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN DosageFormCode NVARCHAR(50) NULL;
IF COL_LENGTH('dbo.ProductMaster', 'CategoryCode') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN CategoryCode NVARCHAR(50) NULL;
IF COL_LENGTH('dbo.ProductMaster', 'ManufacturerCode') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN ManufacturerCode NVARCHAR(50) NULL;
IF COL_LENGTH('dbo.ProductMaster', 'SupplierCode') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN SupplierCode NVARCHAR(50) NULL;
IF COL_LENGTH('dbo.ProductMaster', 'PrimaryMoleculeCode') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN PrimaryMoleculeCode NVARCHAR(50) NULL;
IF COL_LENGTH('dbo.ProductMaster', 'SalesTaxTypeCode') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN SalesTaxTypeCode NVARCHAR(50) NULL;
IF COL_LENGTH('dbo.ProductMaster', 'AdvIncomeTaxTypeCode') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN AdvIncomeTaxTypeCode NVARCHAR(50) NULL;

-- Rename legacy price columns if needed
DECLARE @dropSql NVARCHAR(MAX) = '';

-- Drop default constraints on legacy price columns
SELECT @dropSql = @dropSql + 'ALTER TABLE dbo.ProductMaster DROP CONSTRAINT [' + dc.name + '];' + CHAR(13)
FROM sys.default_constraints dc
JOIN sys.columns c ON c.object_id = dc.parent_object_id AND c.column_id = dc.parent_column_id
WHERE dc.parent_object_id = OBJECT_ID('dbo.ProductMaster')
  AND c.name IN ('MRP_Current', 'TradePrice_Current', 'DistributionPrice_Current', 'ProductPrice_Current');

-- Drop check constraints referencing legacy price columns
SELECT @dropSql = @dropSql + 'ALTER TABLE dbo.ProductMaster DROP CONSTRAINT [' + cc.name + '];' + CHAR(13)
FROM sys.check_constraints cc
WHERE cc.parent_object_id = OBJECT_ID('dbo.ProductMaster')
  AND (
        cc.definition LIKE '%MRP_Current%' OR
        cc.definition LIKE '%TradePrice_Current%' OR
        cc.definition LIKE '%DistributionPrice_Current%' OR
        cc.definition LIKE '%ProductPrice_Current%'
      );

-- Drop indexes that reference legacy price columns
SELECT @dropSql = @dropSql + 'DROP INDEX [' + i.name + '] ON dbo.ProductMaster;' + CHAR(13)
FROM sys.indexes i
JOIN sys.index_columns ic ON ic.object_id = i.object_id AND ic.index_id = i.index_id
JOIN sys.columns c ON c.object_id = ic.object_id AND c.column_id = ic.column_id
WHERE i.object_id = OBJECT_ID('dbo.ProductMaster')
  AND c.name IN ('MRP_Current', 'TradePrice_Current', 'DistributionPrice_Current', 'ProductPrice_Current');

IF LEN(@dropSql) > 0
    EXEC sp_executesql @dropSql;

IF COL_LENGTH('dbo.ProductMaster', 'MRP_Current') IS NOT NULL AND COL_LENGTH('dbo.ProductMaster', 'MrpCurrent') IS NULL
    EXEC sp_rename 'dbo.ProductMaster.MRP_Current', 'MrpCurrent', 'COLUMN';
IF COL_LENGTH('dbo.ProductMaster', 'TradePrice_Current') IS NOT NULL AND COL_LENGTH('dbo.ProductMaster', 'TradePriceCurrent') IS NULL
    EXEC sp_rename 'dbo.ProductMaster.TradePrice_Current', 'TradePriceCurrent', 'COLUMN';
IF COL_LENGTH('dbo.ProductMaster', 'DistributionPrice_Current') IS NOT NULL AND COL_LENGTH('dbo.ProductMaster', 'DistributionPriceCurrent') IS NULL
    EXEC sp_rename 'dbo.ProductMaster.DistributionPrice_Current', 'DistributionPriceCurrent', 'COLUMN';
IF COL_LENGTH('dbo.ProductMaster', 'ProductPrice_Current') IS NOT NULL AND COL_LENGTH('dbo.ProductMaster', 'ProductPriceCurrent') IS NULL
    EXEC sp_rename 'dbo.ProductMaster.ProductPrice_Current', 'ProductPriceCurrent', 'COLUMN';

-- Update decimal scales
IF COL_LENGTH('dbo.ProductMaster', 'SalesTaxValue') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN SalesTaxValue DECIMAL(18,4) NOT NULL;
IF COL_LENGTH('dbo.ProductMaster', 'AdvIncomeTaxValue') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN AdvIncomeTaxValue DECIMAL(18,4) NOT NULL;
IF COL_LENGTH('dbo.ProductMaster', 'MrpCurrent') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN MrpCurrent DECIMAL(18,4) NOT NULL;
IF COL_LENGTH('dbo.ProductMaster', 'TradePriceCurrent') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN TradePriceCurrent DECIMAL(18,4) NOT NULL;
IF COL_LENGTH('dbo.ProductMaster', 'DistributionPriceCurrent') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN DistributionPriceCurrent DECIMAL(18,4) NOT NULL;
IF COL_LENGTH('dbo.ProductMaster', 'ProductPriceCurrent') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN ProductPriceCurrent DECIMAL(18,4) NOT NULL;

-- Update datetime column
IF COL_LENGTH('dbo.ProductMaster', 'PriceEffectiveFrom') IS NOT NULL
    ALTER TABLE dbo.ProductMaster ALTER COLUMN PriceEffectiveFrom DATETIME2 NULL;

-- Add new columns if missing
IF COL_LENGTH('dbo.ProductMaster', 'CurrentSkuPriceCode') IS NULL
    ALTER TABLE dbo.ProductMaster ADD CurrentSkuPriceCode NVARCHAR(60) NULL;
IF COL_LENGTH('dbo.ProductMaster', 'IsActive') IS NULL
    ALTER TABLE dbo.ProductMaster ADD IsActive BIT NOT NULL CONSTRAINT DF_ProductMaster_IsActive DEFAULT 1;

-- Create ProductPriceHistory table if missing
IF OBJECT_ID('dbo.ProductPriceHistory', 'U') IS NULL
BEGIN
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
    PRINT 'Created ProductPriceHistory table';
END

-- Recreate foreign keys and indexes after alterations
IF OBJECT_ID('dbo.ProductMaster', 'U') IS NOT NULL
BEGIN
    ALTER TABLE dbo.ProductMaster
        ADD CONSTRAINT FK_ProductMaster_DosageForm FOREIGN KEY (DosageFormCode) REFERENCES dbo.DosageForms(DosageFormCode);
    ALTER TABLE dbo.ProductMaster
        ADD CONSTRAINT FK_ProductMaster_Category FOREIGN KEY (CategoryCode) REFERENCES dbo.ProductCategories(CategoryCode);
    ALTER TABLE dbo.ProductMaster
        ADD CONSTRAINT FK_ProductMaster_Manufacturer FOREIGN KEY (ManufacturerCode) REFERENCES dbo.Manufacturers(ManufacturerCode);
    ALTER TABLE dbo.ProductMaster
        ADD CONSTRAINT FK_ProductMaster_Supplier FOREIGN KEY (SupplierCode) REFERENCES dbo.Suppliers(SupplierCode);
    ALTER TABLE dbo.ProductMaster
        ADD CONSTRAINT FK_ProductMaster_Molecule FOREIGN KEY (PrimaryMoleculeCode) REFERENCES dbo.Molecules(MoleculeCode);
    ALTER TABLE dbo.ProductMaster
        ADD CONSTRAINT FK_ProductMaster_SalesTaxType FOREIGN KEY (SalesTaxTypeCode) REFERENCES dbo.TaxTypes(TaxTypeCode);
    ALTER TABLE dbo.ProductMaster
        ADD CONSTRAINT FK_ProductMaster_AdvIncomeTaxType FOREIGN KEY (AdvIncomeTaxTypeCode) REFERENCES dbo.TaxTypes(TaxTypeCode);

    CREATE INDEX IX_ProductMaster_PrimaryMoleculeCode ON dbo.ProductMaster(PrimaryMoleculeCode);
END

PRINT 'ProductMaster schema update completed.';

