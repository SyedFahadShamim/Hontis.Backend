/* =====================================================================
   Hontis HSAC Phase-1: Lookup + Doctor + Attribution Tables (SQL Server)
   - Includes TABLE-LEVEL + COLUMN-LEVEL "comments" via Extended Properties
   - Includes sample seed data (reasonable amount)
   ===================================================================== */

SET NOCOUNT ON;

--------------------------------------------------------------------------------
-- Helper: Add Extended Property safely
--------------------------------------------------------------------------------
/*
  SQL Server "comments" best practice = Extended Properties.
  We’ll add MS_Description at table + column levels.
*/
GO

--------------------------------------------------------------------------------
-- 1) LOOKUP TABLES
--------------------------------------------------------------------------------

/* =========================
   dbo.TaxType
   ========================= */
IF OBJECT_ID('dbo.TaxType','U') IS NOT NULL DROP TABLE dbo.TaxType;
GO
CREATE TABLE dbo.TaxType (
    TaxTypeCode     NVARCHAR(20)  NOT NULL CONSTRAINT PK_TaxType PRIMARY KEY,
    TaxTypeName     NVARCHAR(100) NOT NULL,
    Status          NVARCHAR(20)  NOT NULL CONSTRAINT DF_TaxType_Status DEFAULT('Active'), -- Active/Inactive
    SortOrder       INT           NULL,
    CreatedOn       DATETIME2     NOT NULL CONSTRAINT DF_TaxType_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lookup: Tax calculation type used in Product Master (PERCENT vs PER_UNIT).', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'TaxType';
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Unique tax type code.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'TaxType',@level2type=N'COLUMN',@level2name=N'TaxTypeCode';
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Display name of tax type.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'TaxType',@level2type=N'COLUMN',@level2name=N'TaxTypeName';
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lifecycle status (Active/Inactive).', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'TaxType',@level2type=N'COLUMN',@level2name=N'Status';
GO

INSERT INTO dbo.TaxType (TaxTypeCode, TaxTypeName, Status, SortOrder) VALUES
(N'PERCENT',  N'Percentage',        N'Active', 1),
(N'PER_UNIT', N'Per Unit / Piece',  N'Active', 2);
GO


/* =========================
   dbo.PriceType
   ========================= */
IF OBJECT_ID('dbo.PriceType','U') IS NOT NULL DROP TABLE dbo.PriceType;
GO
CREATE TABLE dbo.PriceType (
    PriceTypeCode   NVARCHAR(20)  NOT NULL CONSTRAINT PK_PriceType PRIMARY KEY, -- MRP/TRADE/DISTRIBUTION/PRODUCT
    PriceTypeName   NVARCHAR(120) NOT NULL,
    Notes           NVARCHAR(300) NULL,
    Status          NVARCHAR(20)  NOT NULL CONSTRAINT DF_PriceType_Status DEFAULT('Active'),
    SortOrder       INT           NULL,
    CreatedOn       DATETIME2     NOT NULL CONSTRAINT DF_PriceType_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lookup: Price types tracked in Product Price History.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'PriceType';
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Unique code for price type.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'PriceType',@level2type=N'COLUMN',@level2name=N'PriceTypeCode';
GO

INSERT INTO dbo.PriceType (PriceTypeCode, PriceTypeName, Notes, Status, SortOrder) VALUES
(N'MRP',          N'MRP (Retail)',          N'End consumer retail price', N'Active', 1),
(N'TRADE',        N'Trade Price',           N'Distributor to retailer/wholesaler price', N'Active', 2),
(N'DISTRIBUTION', N'Distribution Price',    N'Manufacturer/supplier charge price', N'Active', 3),
(N'PRODUCT',      N'Product Base Price',    N'Internal/base price definition used by Hontis', N'Active', 4);
GO


/* =========================
   dbo.Speciality
   ========================= */
IF OBJECT_ID('dbo.Speciality','U') IS NOT NULL DROP TABLE dbo.Speciality;
GO
CREATE TABLE dbo.Speciality (
    SpecialityCode  NVARCHAR(30)  NOT NULL CONSTRAINT PK_Speciality PRIMARY KEY,
    SpecialityName  NVARCHAR(150) NOT NULL,
    Status          NVARCHAR(20)  NOT NULL CONSTRAINT DF_Speciality_Status DEFAULT('Active'),
    SortOrder       INT           NULL,
    CreatedOn       DATETIME2     NOT NULL CONSTRAINT DF_Speciality_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lookup: Doctor speciality.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'Speciality';
GO

INSERT INTO dbo.Speciality (SpecialityCode, SpecialityName, Status, SortOrder) VALUES
(N'SP-GP',    N'General Physician (GP)', N'Active', 1),
(N'SP-IM',    N'Internal Medicine',     N'Active', 2),
(N'SP-PEDS',  N'Pediatrics',            N'Active', 3),
(N'SP-ENT',   N'ENT',                   N'Active', 4),
(N'SP-PULM',  N'Pulmonology',           N'Active', 5),
(N'SP-CARD',  N'Cardiology',            N'Active', 6),
(N'SP-DERM',  N'Dermatology',           N'Active', 7),
(N'SP-ORTHO', N'Orthopedics',           N'Active', 8),
(N'SP-GYN',   N'Gynecology',            N'Active', 9),
(N'SP-NEURO', N'Neurology',             N'Active', 10);
GO


/* =========================
   dbo.ClinicType
   ========================= */
IF OBJECT_ID('dbo.ClinicType','U') IS NOT NULL DROP TABLE dbo.ClinicType;
GO
CREATE TABLE dbo.ClinicType (
    ClinicTypeCode  NVARCHAR(30)  NOT NULL CONSTRAINT PK_ClinicType PRIMARY KEY,
    ClinicTypeName  NVARCHAR(150) NOT NULL,
    Status          NVARCHAR(20)  NOT NULL CONSTRAINT DF_ClinicType_Status DEFAULT('Active'),
    SortOrder       INT           NULL,
    CreatedOn       DATETIME2     NOT NULL CONSTRAINT DF_ClinicType_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lookup: Place/setting where doctor sits (clinic/hospital/health center).', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'ClinicType';
GO

INSERT INTO dbo.ClinicType (ClinicTypeCode, ClinicTypeName, Status, SortOrder) VALUES
(N'CT-CLINIC',  N'Private Clinic',     N'Active', 1),
(N'CT-HOSP',    N'Hospital',           N'Active', 2),
(N'CT-HC',      N'Health Center',      N'Active', 3),
(N'CT-LAB',     N'Diagnostic Center',  N'Active', 4);
GO


/* =========================
   dbo.DoctorStatus
   ========================= */
IF OBJECT_ID('dbo.DoctorStatus','U') IS NOT NULL DROP TABLE dbo.DoctorStatus;
GO
CREATE TABLE dbo.DoctorStatus (
    DoctorStatusCode NVARCHAR(30)  NOT NULL CONSTRAINT PK_DoctorStatus PRIMARY KEY,
    DoctorStatusName NVARCHAR(150) NOT NULL,
    Status           NVARCHAR(20)  NOT NULL CONSTRAINT DF_DoctorStatus_Status DEFAULT('Active'),
    SortOrder        INT           NULL,
    CreatedOn        DATETIME2     NOT NULL CONSTRAINT DF_DoctorStatus_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lookup: Doctor lifecycle status in Hontis onboarding.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'DoctorStatus';
GO

INSERT INTO dbo.DoctorStatus (DoctorStatusCode, DoctorStatusName, Status, SortOrder) VALUES
(N'DS-PROSPECT',  N'Prospect',   N'Active', 1),
(N'DS-ACTIVE',    N'Active',     N'Active', 2),
(N'DS-INACTIVE',  N'Inactive',   N'Active', 3),
(N'DS-BLOCKED',   N'Blocked',    N'Active', 4);
GO


/* =========================
   dbo.RuleLevel
   ========================= */
IF OBJECT_ID('dbo.RuleLevel','U') IS NOT NULL DROP TABLE dbo.RuleLevel;
GO
CREATE TABLE dbo.RuleLevel (
    RuleLevelCode  NVARCHAR(30)  NOT NULL CONSTRAINT PK_RuleLevel PRIMARY KEY,
    RuleLevelName  NVARCHAR(150) NOT NULL,
    Status         NVARCHAR(20)  NOT NULL CONSTRAINT DF_RuleLevel_Status DEFAULT('Active'),
    SortOrder      INT           NULL,
    CreatedOn      DATETIME2     NOT NULL CONSTRAINT DF_RuleLevel_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lookup: Attribution rule scope level (Store/Brick/City/Region).', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'RuleLevel';
GO

INSERT INTO dbo.RuleLevel (RuleLevelCode, RuleLevelName, Status, SortOrder) VALUES
(N'RL-STORE',  N'Medical Store / Pharmacy', N'Active', 1),
(N'RL-BRICK',  N'Brick / Area',            N'Active', 2),
(N'RL-CITY',   N'City',                    N'Active', 3),
(N'RL-REGION', N'Region',                  N'Active', 4);
GO


/* =========================
   dbo.AllocationType
   ========================= */
IF OBJECT_ID('dbo.AllocationType','U') IS NOT NULL DROP TABLE dbo.AllocationType;
GO
CREATE TABLE dbo.AllocationType (
    AllocationTypeCode NVARCHAR(30)  NOT NULL CONSTRAINT PK_AllocationType PRIMARY KEY,
    AllocationTypeName NVARCHAR(150) NOT NULL,
    Notes              NVARCHAR(300) NULL,
    Status             NVARCHAR(20)  NOT NULL CONSTRAINT DF_AllocationType_Status DEFAULT('Active'),
    SortOrder          INT           NULL,
    CreatedOn          DATETIME2     NOT NULL CONSTRAINT DF_AllocationType_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lookup: How allocation is applied (Percentage based for Phase-1).', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'AllocationType';
GO

INSERT INTO dbo.AllocationType (AllocationTypeCode, AllocationTypeName, Notes, Status, SortOrder) VALUES
(N'AT-PCT',  N'Percentage', N'AllocationPercent is used. Sum can be <= 100 (unassigned allowed).', N'Active', 1);
GO


/* =========================
   dbo.RuleStatus
   ========================= */
IF OBJECT_ID('dbo.RuleStatus','U') IS NOT NULL DROP TABLE dbo.RuleStatus;
GO
CREATE TABLE dbo.RuleStatus (
    RuleStatusCode NVARCHAR(30)  NOT NULL CONSTRAINT PK_RuleStatus PRIMARY KEY,
    RuleStatusName NVARCHAR(150) NOT NULL,
    Status         NVARCHAR(20)  NOT NULL CONSTRAINT DF_RuleStatus_Status DEFAULT('Active'),
    SortOrder      INT           NULL,
    CreatedOn      DATETIME2     NOT NULL CONSTRAINT DF_RuleStatus_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Lookup: Status for attribution rules (Draft/Approved/etc.).', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'RuleStatus';
GO

INSERT INTO dbo.RuleStatus (RuleStatusCode, RuleStatusName, Status, SortOrder) VALUES
(N'RS-DRAFT',     N'Draft',     N'Active', 1),
(N'RS-PROPOSED',  N'Proposed',  N'Active', 2),
(N'RS-APPROVED',  N'Approved',  N'Active', 3),
(N'RS-INACTIVE',  N'Inactive',  N'Active', 4);
GO


--------------------------------------------------------------------------------
-- 2) GEO TABLES
--------------------------------------------------------------------------------

/* =========================
   dbo.GeoRegion
   ========================= */
IF OBJECT_ID('dbo.GeoRegion','U') IS NOT NULL DROP TABLE dbo.GeoRegion;
GO
CREATE TABLE dbo.GeoRegion (
    RegionCode   NVARCHAR(30)  NOT NULL CONSTRAINT PK_GeoRegion PRIMARY KEY,
    RegionName   NVARCHAR(150) NOT NULL,
    Country      NVARCHAR(100) NULL,
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_GeoRegion_Status DEFAULT('Active'),
    SortOrder    INT           NULL,
    CreatedOn    DATETIME2     NOT NULL CONSTRAINT DF_GeoRegion_CreatedOn DEFAULT SYSUTCDATETIME()
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Geography: Region grouping (e.g., Punjab North/Sindh). Used for rollups and optional rule scope.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GeoRegion';
GO

INSERT INTO dbo.GeoRegion (RegionCode, RegionName, Country, Status, SortOrder) VALUES
(N'RG-PUN-N', N'Punjab (North)', N'Pakistan', N'Active', 1),
(N'RG-PUN-S', N'Punjab (South)', N'Pakistan', N'Active', 2),
(N'RG-SIN',   N'Sindh',          N'Pakistan', N'Active', 3),
(N'RG-KPK',   N'KPK',            N'Pakistan', N'Active', 4),
(N'RG-BAL',   N'Balochistan',    N'Pakistan', N'Active', 5);
GO


/* =========================
   dbo.GeoCity
   ========================= */
IF OBJECT_ID('dbo.GeoCity','U') IS NOT NULL DROP TABLE dbo.GeoCity;
GO
CREATE TABLE dbo.GeoCity (
    CityCode     NVARCHAR(30)  NOT NULL CONSTRAINT PK_GeoCity PRIMARY KEY,
    CityName     NVARCHAR(150) NOT NULL,
    RegionCode   NVARCHAR(30)  NOT NULL,
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_GeoCity_Status DEFAULT('Active'),
    SortOrder    INT           NULL,
    CreatedOn    DATETIME2     NOT NULL CONSTRAINT DF_GeoCity_CreatedOn DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_GeoCity_Region FOREIGN KEY (RegionCode) REFERENCES dbo.GeoRegion(RegionCode)
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Geography: City master linked to Region.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GeoCity';
GO

INSERT INTO dbo.GeoCity (CityCode, CityName, RegionCode, Status, SortOrder) VALUES
(N'CTY-ISB', N'Islamabad', N'RG-PUN-N', N'Active', 1),
(N'CTY-RWP', N'Rawalpindi', N'RG-PUN-N', N'Active', 2),
(N'CTY-LHR', N'Lahore',    N'RG-PUN-N', N'Active', 3),
(N'CTY-FSD', N'Faisalabad',N'RG-PUN-N', N'Active', 4),
(N'CTY-KHI', N'Karachi',   N'RG-SIN',   N'Active', 5),
(N'CTY-HYD', N'Hyderabad', N'RG-SIN',   N'Active', 6),
(N'CTY-PSH', N'Peshawar',  N'RG-KPK',   N'Active', 7),
(N'CTY-QTA', N'Quetta',    N'RG-BAL',   N'Active', 8);
GO


/* =========================
   dbo.GeoBrick
   ========================= */
IF OBJECT_ID('dbo.GeoBrick','U') IS NOT NULL DROP TABLE dbo.GeoBrick;
GO
CREATE TABLE dbo.GeoBrick (
    BrickCode    NVARCHAR(40)  NOT NULL CONSTRAINT PK_GeoBrick PRIMARY KEY,
    BrickName    NVARCHAR(150) NOT NULL,
    CityCode     NVARCHAR(30)  NOT NULL,
    Status       NVARCHAR(20)  NOT NULL CONSTRAINT DF_GeoBrick_Status DEFAULT('Active'),
    SortOrder    INT           NULL,
    CreatedOn    DATETIME2     NOT NULL CONSTRAINT DF_GeoBrick_CreatedOn DEFAULT SYSUTCDATETIME(),
    CONSTRAINT FK_GeoBrick_City FOREIGN KEY (CityCode) REFERENCES dbo.GeoCity(CityCode)
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Geography: Brick/Area master linked to City. Used for attribution rules.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'GeoBrick';
GO

INSERT INTO dbo.GeoBrick (BrickCode, BrickName, CityCode, Status, SortOrder) VALUES
(N'BR-ISB-F10',  N'F-10',        N'CTY-ISB', N'Active', 1),
(N'BR-ISB-G11',  N'G-11',        N'CTY-ISB', N'Active', 2),
(N'BR-ISB-I8',   N'I-8',         N'CTY-ISB', N'Active', 3),
(N'BR-RWP-SAT',  N'Saddar',      N'CTY-RWP', N'Active', 1),
(N'BR-RWP-BAH',  N'Bahria Town', N'CTY-RWP', N'Active', 2),
(N'BR-LHR-GUL',  N'Gulberg',     N'CTY-LHR', N'Active', 1),
(N'BR-LHR-DHA',  N'DHA',         N'CTY-LHR', N'Active', 2),
(N'BR-KHI-DEF',  N'Defence',     N'CTY-KHI', N'Active', 1),
(N'BR-KHI-PECH', N'PECHS',       N'CTY-KHI', N'Active', 2),
(N'BR-PSH-HAY',  N'Hayatabad',   N'CTY-PSH', N'Active', 1),
(N'BR-QTA-JIN',  N'Jinnah Town', N'CTY-QTA', N'Active', 1);
GO


--------------------------------------------------------------------------------
-- 3) DOCTOR + RULE TABLES
--------------------------------------------------------------------------------
/*
  Note:
  - We are intentionally NOT creating Customer/Pharmacy master (DC-controlled).
  - For Store-level rules, we store ExternalCustomerCode from DC data.
  - Product targeting (optional) uses HontisProductCode string.
*/

/* =========================
   dbo.DoctorMaster
   ========================= */
IF OBJECT_ID('dbo.DoctorMaster','U') IS NOT NULL DROP TABLE dbo.DoctorMaster;
GO
CREATE TABLE dbo.DoctorMaster (
    DoctorId            BIGINT IDENTITY(1,1) PRIMARY KEY,
    DoctorCode          NVARCHAR(50)  NOT NULL UNIQUE,      -- internal code
    DoctorName          NVARCHAR(200) NOT NULL,
    SpecialityCode      NVARCHAR(30)  NOT NULL,
    DoctorStatusCode    NVARCHAR(30)  NOT NULL,

    PrimaryCityCode     NVARCHAR(30)  NULL,                 -- optional (doctor can operate in multiple areas via rules)
    Phone               NVARCHAR(50)  NULL,
    Email               NVARCHAR(200) NULL,

    OnboardedOn         DATE          NULL,
    FirstContactBy      NVARCHAR(100) NULL,                 -- sales rep/user who brought doctor onboard
    Notes               NVARCHAR(500) NULL,

    Status              NVARCHAR(20)  NOT NULL CONSTRAINT DF_DoctorMaster_Status DEFAULT('Active'), -- Active/Inactive (system)
    CreatedOn           DATETIME2     NOT NULL CONSTRAINT DF_DoctorMaster_CreatedOn DEFAULT SYSUTCDATETIME(),
    CreatedBy           NVARCHAR(100) NULL,
    UpdatedOn           DATETIME2     NULL,
    UpdatedBy           NVARCHAR(100) NULL,

    CONSTRAINT FK_DoctorMaster_Speciality FOREIGN KEY (SpecialityCode) REFERENCES dbo.Speciality(SpecialityCode),
    CONSTRAINT FK_DoctorMaster_DoctorStatus FOREIGN KEY (DoctorStatusCode) REFERENCES dbo.DoctorStatus(DoctorStatusCode),
    CONSTRAINT FK_DoctorMaster_PrimaryCity FOREIGN KEY (PrimaryCityCode) REFERENCES dbo.GeoCity(CityCode)
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Master: Doctor maintained by Hontis (speciality, onboard info).', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'DoctorMaster';
GO

INSERT INTO dbo.DoctorMaster
(DoctorCode, DoctorName, SpecialityCode, DoctorStatusCode, PrimaryCityCode, Phone, Email, OnboardedOn, FirstContactBy, Notes)
VALUES
(N'DR-ISB-001', N'Dr. Ali Khan',     N'SP-GP',    N'DS-ACTIVE',   N'CTY-ISB', N'0300-1111111', NULL, '2025-01-10', N'SalesRep-A', N'Focus: cough/cold'),
(N'DR-ISB-002', N'Dr. Sana Iqbal',   N'SP-PEDS',  N'DS-ACTIVE',   N'CTY-ISB', N'0300-2222222', NULL, '2025-02-05', N'SalesRep-B', N'Pediatrics OPD'),
(N'DR-RWP-001', N'Dr. Usman Shah',   N'SP-IM',    N'DS-ACTIVE',   N'CTY-RWP', N'0300-3333333', NULL, '2025-02-15', N'SalesRep-A', N'Internal medicine clinic'),
(N'DR-LHR-001', N'Dr. Hina Malik',   N'SP-ENT',   N'DS-PROSPECT', N'CTY-LHR', N'0300-4444444', NULL, '2025-03-01', N'SalesRep-C', N'New prospect'),
(N'DR-KHI-001', N'Dr. Farhan Raza',  N'SP-PULM',  N'DS-ACTIVE',   N'CTY-KHI', N'0300-5555555', NULL, '2025-03-10', N'SalesRep-D', N'Pulmonology in hospital'),
(N'DR-KHI-002', N'Dr. Nadia Abbas',  N'SP-CARD',  N'DS-ACTIVE',   N'CTY-KHI', N'0300-6666666', NULL, '2025-03-20', N'SalesRep-D', N'Cardiology - brick attribution'),
(N'DR-PSH-001', N'Dr. Imran Yousaf', N'SP-GP',    N'DS-INACTIVE', N'CTY-PSH', N'0300-7777777', NULL, '2025-01-25', N'SalesRep-E', N'Inactive currently');
GO


/* =========================
   dbo.DoctorAttributionRule
   ========================= */
IF OBJECT_ID('dbo.DoctorAttributionRule','U') IS NOT NULL DROP TABLE dbo.DoctorAttributionRule;
GO
CREATE TABLE dbo.DoctorAttributionRule (
    RuleId              BIGINT IDENTITY(1,1) PRIMARY KEY,

    RuleCode            NVARCHAR(60)  NOT NULL UNIQUE,        -- human-friendly ID
    RuleName            NVARCHAR(200) NOT NULL,

    RuleLevelCode       NVARCHAR(30)  NOT NULL,               -- RL-STORE / RL-BRICK / RL-CITY / RL-REGION
    AllocationTypeCode  NVARCHAR(30)  NOT NULL,               -- AT-PCT
    RuleStatusCode      NVARCHAR(30)  NOT NULL,               -- RS-DRAFT/RS-APPROVED/etc.

    -- Scope identifiers (only one should be filled based on RuleLevel)
    ExternalCustomerCode NVARCHAR(80)  NULL,                  -- STORE-level (from DC customer file)
    BrickCode            NVARCHAR(40)  NULL,
    CityCode             NVARCHAR(30)  NULL,
    RegionCode           NVARCHAR(30)  NULL,

    -- Product targeting
    AppliesToAllProducts BIT           NOT NULL CONSTRAINT DF_Rule_AppliesAll DEFAULT(0),
    HontisProductCode    NVARCHAR(50)  NULL,                  -- required if AppliesToAllProducts=0 (Phase-1)
    
    EffectiveFrom        DATE          NOT NULL,
    EffectiveTo          DATE          NULL,                  -- NULL = currently active
    Priority             INT           NOT NULL CONSTRAINT DF_Rule_Priority DEFAULT(100), -- lower = higher priority

    ApprovedBy           NVARCHAR(100) NULL,
    ApprovedOn           DATETIME2     NULL,

    Notes                NVARCHAR(500) NULL,

    CreatedOn            DATETIME2     NOT NULL CONSTRAINT DF_Rule_CreatedOn DEFAULT SYSUTCDATETIME(),
    CreatedBy            NVARCHAR(100) NULL,
    UpdatedOn            DATETIME2     NULL,
    UpdatedBy            NVARCHAR(100) NULL,

    CONSTRAINT FK_Rule_Level FOREIGN KEY (RuleLevelCode) REFERENCES dbo.RuleLevel(RuleLevelCode),
    CONSTRAINT FK_Rule_AllocType FOREIGN KEY (AllocationTypeCode) REFERENCES dbo.AllocationType(AllocationTypeCode),
    CONSTRAINT FK_Rule_Status FOREIGN KEY (RuleStatusCode) REFERENCES dbo.RuleStatus(RuleStatusCode),
    CONSTRAINT FK_Rule_Brick FOREIGN KEY (BrickCode) REFERENCES dbo.GeoBrick(BrickCode),
    CONSTRAINT FK_Rule_City  FOREIGN KEY (CityCode) REFERENCES dbo.GeoCity(CityCode),
    CONSTRAINT FK_Rule_Region FOREIGN KEY (RegionCode) REFERENCES dbo.GeoRegion(RegionCode),

    CONSTRAINT CK_Rule_EffectiveDates CHECK (EffectiveTo IS NULL OR EffectiveTo >= EffectiveFrom),
    CONSTRAINT CK_Rule_ProductTarget CHECK (
        (AppliesToAllProducts = 1 AND HontisProductCode IS NULL)
        OR
        (AppliesToAllProducts = 0 AND HontisProductCode IS NOT NULL)
    )
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Attribution Rule header. Defines scope (store/brick/city/region) and product targeting for allocating sales to doctors.', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'DoctorAttributionRule';
GO

/* =========================
   dbo.DoctorAttributionAllocation
   ========================= */
IF OBJECT_ID('dbo.DoctorAttributionAllocation','U') IS NOT NULL DROP TABLE dbo.DoctorAttributionAllocation;
GO
CREATE TABLE dbo.DoctorAttributionAllocation (
    AllocationId        BIGINT IDENTITY(1,1) PRIMARY KEY,
    RuleId              BIGINT        NOT NULL,
    DoctorId            BIGINT        NOT NULL,
    AllocationPercent   DECIMAL(6,2)  NOT NULL, -- e.g. 10.00 means 10%
    Notes               NVARCHAR(300) NULL,

    CreatedOn           DATETIME2     NOT NULL CONSTRAINT DF_Alloc_CreatedOn DEFAULT SYSUTCDATETIME(),
    CreatedBy           NVARCHAR(100) NULL,

    CONSTRAINT FK_Alloc_Rule FOREIGN KEY (RuleId) REFERENCES dbo.DoctorAttributionRule(RuleId),
    CONSTRAINT FK_Alloc_Doctor FOREIGN KEY (DoctorId) REFERENCES dbo.DoctorMaster(DoctorId),
    CONSTRAINT CK_Alloc_Pct CHECK (AllocationPercent > 0 AND AllocationPercent <= 100)
);
GO
EXEC sys.sp_addextendedproperty @name=N'MS_Description', @value=N'Rule allocations: one rule can allocate % shares to multiple doctors. Sum may be <= 100 (unassigned allowed).', @level0type=N'SCHEMA',@level0name=N'dbo',@level1type=N'TABLE',@level1name=N'DoctorAttributionAllocation';
GO

--------------------------------------------------------------------------------
-- 4) SEED RULES + ALLOCATIONS (Examples)
--------------------------------------------------------------------------------

/*
  Example scenarios:
  A) Store-level: one pharmacy 100% to one doctor (common)
  B) Brick-level: multiple doctors get small share in a brick, rest unassigned
  C) Brick-level product-specific: same brick but only for a product (most common)
*/

-- A) Store-level: ExternalCustomerCode "CUST-ISB-0001" 100% to Dr. Ali Khan
INSERT INTO dbo.DoctorAttributionRule
(RuleCode, RuleName, RuleLevelCode, AllocationTypeCode, RuleStatusCode,
 ExternalCustomerCode, BrickCode, CityCode, RegionCode,
 AppliesToAllProducts, HontisProductCode,
 EffectiveFrom, EffectiveTo, Priority, ApprovedBy, ApprovedOn, Notes, CreatedBy)
VALUES
(N'R-STORE-ISB-0001', N'Store 100% to Dr Ali (CUST-ISB-0001)',
 N'RL-STORE', N'AT-PCT', N'RS-APPROVED',
 N'CUST-ISB-0001', NULL, NULL, NULL,
 0, N'HTS-KOFF-120',
 '2025-02-01', NULL, 10, N'Mgmt', SYSUTCDATETIME(),
 N'Store level attribution for specific product.', N'ProductOwner');

DECLARE @RuleId_Store BIGINT = SCOPE_IDENTITY();
DECLARE @DrAli BIGINT = (SELECT DoctorId FROM dbo.DoctorMaster WHERE DoctorCode = N'DR-ISB-001');

INSERT INTO dbo.DoctorAttributionAllocation (RuleId, DoctorId, AllocationPercent, Notes, CreatedBy)
VALUES (@RuleId_Store, @DrAli, 100.00, N'100% attribution to single doctor.', N'ProductOwner');


-- B) Brick-level: Brick "BR-ISB-F10" general share for a product (unassigned allowed)
INSERT INTO dbo.DoctorAttributionRule
(RuleCode, RuleName, RuleLevelCode, AllocationTypeCode, RuleStatusCode,
 BrickCode, AppliesToAllProducts, HontisProductCode,
 EffectiveFrom, EffectiveTo, Priority, ApprovedBy, ApprovedOn, Notes, CreatedBy)
VALUES
(N'R-BRICK-ISB-F10-KOFF', N'Brick F10 shares for HTS-KOFF-120',
 N'RL-BRICK', N'AT-PCT', N'RS-APPROVED',
 N'BR-ISB-F10', 0, N'HTS-KOFF-120',
 '2025-03-01', NULL, 50, N'Mgmt', SYSUTCDATETIME(),
 N'Multiple doctors share; remaining % unassigned.', N'ProductOwner');

DECLARE @RuleId_Brick BIGINT = SCOPE_IDENTITY();
DECLARE @DrSana BIGINT = (SELECT DoctorId FROM dbo.DoctorMaster WHERE DoctorCode = N'DR-ISB-002');
DECLARE @DrUsman BIGINT = (SELECT DoctorId FROM dbo.DoctorMaster WHERE DoctorCode = N'DR-RWP-001');

INSERT INTO dbo.DoctorAttributionAllocation (RuleId, DoctorId, AllocationPercent, Notes, CreatedBy) VALUES
(@RuleId_Brick, @DrAli,  10.00, N'Dr Ali share in F10 for product.', N'ProductOwner'),
(@RuleId_Brick, @DrSana,  5.00, N'Dr Sana share in F10 for product.', N'ProductOwner'),
(@RuleId_Brick, @DrUsman, 2.00, N'Dr Usman share in F10 for product.', N'ProductOwner');
-- Total = 17% (83% unassigned)


-- C) City-level: City "CTY-KHI" shares for HTS-KOFF-120 (example)
INSERT INTO dbo.DoctorAttributionRule
(RuleCode, RuleName, RuleLevelCode, AllocationTypeCode, RuleStatusCode,
 CityCode, AppliesToAllProducts, HontisProductCode,
 EffectiveFrom, Priority,  ApprovedBy, ApprovedOn, Notes, CreatedBy)
SELECT
N'R-CITY-KHI-KOFF', N'City Karachi shares for HTS-KOFF-120',
N'RL-CITY', N'AT-PCT', N'RS-APPROVED',
N'CTY-KHI', 0, N'HTS-KOFF-120',
'2025-03-15', 80,  N'Mgmt', SYSUTCDATETIME(),
N'City-level attribution to support brick-wide share.', N'ProductOwner';

DECLARE @RuleId_City BIGINT = SCOPE_IDENTITY();
DECLARE @DrFarhan BIGINT = (SELECT DoctorId FROM dbo.DoctorMaster WHERE DoctorCode = N'DR-KHI-001');
DECLARE @DrNadia  BIGINT = (SELECT DoctorId FROM dbo.DoctorMaster WHERE DoctorCode = N'DR-KHI-002');

INSERT INTO dbo.DoctorAttributionAllocation (RuleId, DoctorId, AllocationPercent, Notes, CreatedBy) VALUES
(@RuleId_City, @DrFarhan, 5.00, N'Karachi city share - pulmonology.', N'ProductOwner'),
(@RuleId_City, @DrNadia,  3.00, N'Karachi city share - cardiology.', N'ProductOwner');
-- Total = 8% (92% unassigned)

--------------------------------------------------------------------------------
-- 5) QUICK SANITY QUERIES (optional)
--------------------------------------------------------------------------------
-- SELECT * FROM dbo.GeoRegion;
-- SELECT * FROM dbo.GeoCity;
-- SELECT * FROM dbo.GeoBrick;
-- SELECT * FROM dbo.DoctorMaster;
-- SELECT r.RuleCode, r.RuleLevelCode, r.BrickCode, r.CityCode, r.ExternalCustomerCode, r.HontisProductCode, a.AllocationPercent, d.DoctorName
-- FROM dbo.DoctorAttributionRule r
-- JOIN dbo.DoctorAttributionAllocation a ON a.RuleId = r.RuleId
-- JOIN dbo.DoctorMaster d ON d.DoctorId = a.DoctorId
-- ORDER BY r.RuleId, a.AllocationId;

PRINT '? Phase-1 lookup + geo + doctor + attribution tables created and seeded successfully.';
