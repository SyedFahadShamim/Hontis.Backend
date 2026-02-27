/* =====================================================================
   Doctor Attribution Rule + Allocation - Schema Updates & Constraints
   - Adds DCCode/CustomerCode/PercentPolicyCode
   - Adds allocation uniqueness + percent check
   - Adds scope/product/date/policy check constraints
   ===================================================================== */

SET NOCOUNT ON;

--------------------------------------------------------------------------------
-- DoctorAttributionRule updates
--------------------------------------------------------------------------------
IF COL_LENGTH('dbo.DoctorAttributionRule', 'DcCode') IS NULL
    ALTER TABLE dbo.DoctorAttributionRule ADD DcCode NVARCHAR(30) NULL;

IF COL_LENGTH('dbo.DoctorAttributionRule', 'CustomerCode') IS NULL
    ALTER TABLE dbo.DoctorAttributionRule ADD CustomerCode NVARCHAR(80) NULL;

IF COL_LENGTH('dbo.DoctorAttributionRule', 'PercentPolicyCode') IS NULL
    ALTER TABLE dbo.DoctorAttributionRule ADD PercentPolicyCode NVARCHAR(30) NULL;
GO

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DoctorAttributionRule_LevelScope')
    ALTER TABLE dbo.DoctorAttributionRule DROP CONSTRAINT CK_DoctorAttributionRule_LevelScope;

-- Find any existing rows that violate level-scope rules (must fix to fully trust the constraint)
SELECT RuleId, RuleCode, RuleLevelCode, DcCode, CustomerCode, BrickCode, CityCode, RegionCode
FROM dbo.DoctorAttributionRule
WHERE NOT (
    (RuleLevelCode = 'RL-STORE' AND DcCode IS NOT NULL AND CustomerCode IS NOT NULL AND BrickCode IS NULL AND CityCode IS NULL AND RegionCode IS NULL)
    OR
    (RuleLevelCode = 'RL-BRICK' AND BrickCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND CityCode IS NULL AND RegionCode IS NULL)
    OR
    (RuleLevelCode = 'RL-CITY' AND CityCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND BrickCode IS NULL AND RegionCode IS NULL)
    OR
    (RuleLevelCode = 'RL-REGION' AND RegionCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND BrickCode IS NULL AND CityCode IS NULL)
);

ALTER TABLE dbo.DoctorAttributionRule WITH NOCHECK
ADD CONSTRAINT CK_DoctorAttributionRule_LevelScope CHECK (
    (RuleLevelCode = 'RL-STORE' AND DcCode IS NOT NULL AND CustomerCode IS NOT NULL AND BrickCode IS NULL AND CityCode IS NULL AND RegionCode IS NULL)
    OR
    (RuleLevelCode = 'RL-BRICK' AND BrickCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND CityCode IS NULL AND RegionCode IS NULL)
    OR
    (RuleLevelCode = 'RL-CITY' AND CityCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND BrickCode IS NULL AND RegionCode IS NULL)
    OR
    (RuleLevelCode = 'RL-REGION' AND RegionCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND BrickCode IS NULL AND CityCode IS NULL)
);

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DoctorAttributionRule_EffectiveDates')
    ALTER TABLE dbo.DoctorAttributionRule DROP CONSTRAINT CK_DoctorAttributionRule_EffectiveDates;

ALTER TABLE dbo.DoctorAttributionRule
ADD CONSTRAINT CK_DoctorAttributionRule_EffectiveDates CHECK (
    EffectiveTo IS NULL OR EffectiveTo >= EffectiveFrom
);

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DoctorAttributionRule_ProductScope')
    ALTER TABLE dbo.DoctorAttributionRule DROP CONSTRAINT CK_DoctorAttributionRule_ProductScope;

ALTER TABLE dbo.DoctorAttributionRule
ADD CONSTRAINT CK_DoctorAttributionRule_ProductScope CHECK (
    (AppliesToAllProducts = 1 AND HontisProductCode IS NULL)
    OR
    (AppliesToAllProducts = 0 AND HontisProductCode IS NOT NULL)
);

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DoctorAttributionRule_PercentPolicy')
    ALTER TABLE dbo.DoctorAttributionRule DROP CONSTRAINT CK_DoctorAttributionRule_PercentPolicy;

-- Find existing rows that violate percent policy rules
SELECT RuleId, RuleCode, AllocationTypeCode, PercentPolicyCode
FROM dbo.DoctorAttributionRule
WHERE NOT (
    (AllocationTypeCode = 'AT-PCT' AND PercentPolicyCode IS NOT NULL)
    OR
    (AllocationTypeCode <> 'AT-PCT' AND PercentPolicyCode IS NULL)
);

ALTER TABLE dbo.DoctorAttributionRule WITH NOCHECK
ADD CONSTRAINT CK_DoctorAttributionRule_PercentPolicy CHECK (
    (AllocationTypeCode = 'AT-PCT' AND PercentPolicyCode IS NOT NULL)
    OR
    (AllocationTypeCode <> 'AT-PCT' AND PercentPolicyCode IS NULL)
);
GO

--------------------------------------------------------------------------------
-- DoctorAttributionAllocation updates
--------------------------------------------------------------------------------
IF COL_LENGTH('dbo.DoctorAttributionAllocation', 'IsActive') IS NULL
    ALTER TABLE dbo.DoctorAttributionAllocation ADD IsActive BIT NOT NULL CONSTRAINT DF_DoctorAttributionAllocation_IsActive DEFAULT(1);

IF COL_LENGTH('dbo.DoctorAttributionAllocation', 'UpdatedOn') IS NULL
    ALTER TABLE dbo.DoctorAttributionAllocation ADD UpdatedOn DATETIME2 NULL;

IF COL_LENGTH('dbo.DoctorAttributionAllocation', 'UpdatedBy') IS NULL
    ALTER TABLE dbo.DoctorAttributionAllocation ADD UpdatedBy NVARCHAR(100) NULL;
GO

IF EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'UQ_DoctorAttributionAllocation_Rule_Doctor')
    DROP INDEX UQ_DoctorAttributionAllocation_Rule_Doctor ON dbo.DoctorAttributionAllocation;

-- Find duplicates before creating unique index
WITH Dupes AS (
    SELECT RuleId, DoctorId, COUNT(*) AS DuplicateCount
    FROM dbo.DoctorAttributionAllocation
    GROUP BY RuleId, DoctorId
    HAVING COUNT(*) > 1
)
SELECT * FROM Dupes;

CREATE UNIQUE INDEX UQ_DoctorAttributionAllocation_Rule_Doctor
    ON dbo.DoctorAttributionAllocation (RuleId, DoctorId);

IF EXISTS (SELECT 1 FROM sys.check_constraints WHERE name = 'CK_DoctorAttributionAllocation_Percent')
    ALTER TABLE dbo.DoctorAttributionAllocation DROP CONSTRAINT CK_DoctorAttributionAllocation_Percent;

ALTER TABLE dbo.DoctorAttributionAllocation
ADD CONSTRAINT CK_DoctorAttributionAllocation_Percent CHECK (
    AllocationPercent IS NULL OR (AllocationPercent > 0 AND AllocationPercent <= 100)
);
GO

