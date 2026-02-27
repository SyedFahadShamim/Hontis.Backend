using HontisHSAC.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Core.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
    {
    }

    public DbSet<AppUser> Users { get; set; }
    public DbSet<AppRole> Roles { get; set; }
    public DbSet<AppPermission> Permissions { get; set; }
    public DbSet<AppUserRole> UserRoles { get; set; }
    public DbSet<AppRolePermission> RolePermissions { get; set; }
    public DbSet<SecurityAuditLog> AuditLogs { get; set; }
    public DbSet<ProductCategory> ProductCategories { get; set; }
    public DbSet<Manufacturer> Manufacturers { get; set; }
    public DbSet<Supplier> Suppliers { get; set; }
    public DbSet<DosageForm> DosageForms { get; set; }
    public DbSet<Molecule> Molecules { get; set; }
    public DbSet<TaxType> TaxTypes { get; set; }
    public DbSet<ProductMaster> Products { get; set; }
    public DbSet<ProductPriceHistory> ProductPriceHistory { get; set; }
    public DbSet<Speciality> Specialities { get; set; }
    public DbSet<DoctorStatus> DoctorStatuses { get; set; }
    public DbSet<GeoRegion> GeoRegions { get; set; }
    public DbSet<GeoCity> GeoCities { get; set; }
    public DbSet<GeoBrick> GeoBricks { get; set; }
    public DbSet<DoctorMaster> Doctors { get; set; }
    public DbSet<RuleLevel> RuleLevels { get; set; }
    public DbSet<AllocationType> AllocationTypes { get; set; }
    public DbSet<RuleStatus> RuleStatuses { get; set; }
    public DbSet<ClinicType> ClinicTypes { get; set; }
    public DbSet<PriceType> PriceTypes { get; set; }
    public DbSet<TaxTypeLookup> TaxTypeLookups { get; set; }
    public DbSet<DoctorAttributionRule> DoctorAttributionRules { get; set; }
    public DbSet<DoctorAttributionAllocation> DoctorAttributionAllocations { get; set; }
    public DbSet<EmailAccount> EmailAccounts { get; set; }
    public DbSet<EmailDraft> EmailDrafts { get; set; }
    public DbSet<EmailSentLog> EmailSentLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<AppUser>(entity =>
        {
            entity.ToTable("AppUsers");
            entity.HasKey(e => e.UserId);
            entity.HasIndex(e => e.Username).IsUnique();
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Username).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(255);
            entity.Property(e => e.FullName).IsRequired().HasMaxLength(255);
            entity.Property(e => e.PasswordHash).IsRequired();
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasMany(e => e.UserRoles)
                .WithOne(e => e.User)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AppRole>(entity =>
        {
            entity.ToTable("AppRoles");
            entity.HasKey(e => e.RoleId);
            entity.HasIndex(e => e.RoleCode).IsUnique();
            entity.Property(e => e.RoleCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.RoleName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasMany(e => e.UserRoles)
                .WithOne(e => e.Role)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasMany(e => e.RolePermissions)
                .WithOne(e => e.Role)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AppPermission>(entity =>
        {
            entity.ToTable("AppPermissions");
            entity.HasKey(e => e.PermissionId);
            entity.HasIndex(e => e.PermissionCode).IsUnique();
            entity.Property(e => e.PermissionCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PermissionName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ModuleName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");

            entity.HasMany(e => e.RolePermissions)
                .WithOne(e => e.Permission)
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AppUserRole>(entity =>
        {
            entity.ToTable("AppUserRoles");
            entity.HasKey(e => e.UserRoleId);
            entity.HasIndex(e => new { e.UserId, e.RoleId }).IsUnique();
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.AssignedBy).HasMaxLength(100);

            entity.HasOne(e => e.User)
                .WithMany(e => e.UserRoles)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Role)
                .WithMany(e => e.UserRoles)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AppRolePermission>(entity =>
        {
            entity.ToTable("AppRolePermissions");
            entity.HasKey(e => e.RolePermissionId);
            entity.HasIndex(e => new { e.RoleId, e.PermissionId }).IsUnique();
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.GrantedBy).HasMaxLength(100);

            entity.HasOne(e => e.Role)
                .WithMany(e => e.RolePermissions)
                .HasForeignKey(e => e.RoleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Permission)
                .WithMany(e => e.RolePermissions)
                .HasForeignKey(e => e.PermissionId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<SecurityAuditLog>(entity =>
        {
            entity.ToTable("SecurityAuditLogs");
            entity.HasKey(e => e.AuditId);
            entity.Property(e => e.EventType).IsRequired().HasMaxLength(100);
            entity.Property(e => e.EventData).HasColumnType("nvarchar(max)");
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(e => e.ActorUser)
                .WithMany(e => e.AuditLogsAsActor)
                .HasForeignKey(e => e.ActorUserId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.TargetUser)
                .WithMany(e => e.AuditLogsAsTarget)
                .HasForeignKey(e => e.TargetUserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ProductCategory>(entity =>
        {
            entity.ToTable("ProductCategories");
            entity.HasKey(e => e.CategoryId);
            entity.HasIndex(e => e.CategoryCode).IsUnique();
            entity.Property(e => e.CategoryCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.CategoryName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Description).HasMaxLength(500);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).IsRequired().HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<Manufacturer>(entity =>
        {
            entity.ToTable("Manufacturers");
            entity.HasKey(e => e.ManufacturerId);
            entity.HasIndex(e => e.ManufacturerCode).IsUnique();
            entity.Property(e => e.ManufacturerCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ManufacturerName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<Supplier>(entity =>
        {
            entity.ToTable("Suppliers");
            entity.HasKey(e => e.SupplierId);
            entity.HasIndex(e => e.SupplierCode).IsUnique();
            entity.Property(e => e.SupplierCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.SupplierName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.City).HasMaxLength(120);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<DosageForm>(entity =>
        {
            entity.ToTable("DosageForms");
            entity.HasKey(e => e.DosageFormId);
            entity.HasIndex(e => e.DosageFormCode).IsUnique();
            entity.Property(e => e.DosageFormCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DosageFormName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<Molecule>(entity =>
        {
            entity.ToTable("Molecules");
            entity.HasKey(e => e.MoleculeId);
            entity.HasIndex(e => e.MoleculeCode).IsUnique();
            entity.Property(e => e.MoleculeCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.MoleculeName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<TaxType>(entity =>
        {
            entity.ToTable("TaxTypes");
            entity.HasKey(e => e.TaxTypeId);
            entity.HasIndex(e => e.TaxTypeCode).IsUnique();
            entity.Property(e => e.TaxTypeCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TaxTypeName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<ProductMaster>(entity =>
        {
            entity.ToTable("ProductMaster");
            entity.HasKey(e => e.ProductId);
            entity.HasIndex(e => e.HontisProductCode).IsUnique();
            entity.Property(e => e.HontisProductCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.ProductName).IsRequired().HasMaxLength(300);
            entity.Property(e => e.BrandName).HasMaxLength(200);
            entity.Property(e => e.DosageFormCode).HasMaxLength(50);
            entity.Property(e => e.CategoryCode).HasMaxLength(50);
            entity.Property(e => e.ManufacturerCode).HasMaxLength(50);
            entity.Property(e => e.SupplierCode).HasMaxLength(50);
            entity.Property(e => e.PrimaryMoleculeCode).HasMaxLength(50);
            entity.Property(e => e.SalesTaxTypeCode).HasMaxLength(50);
            entity.Property(e => e.SalesTaxValue).HasColumnType("decimal(18,4)").HasDefaultValue(0m);
            entity.Property(e => e.AdvIncomeTaxTypeCode).HasMaxLength(50);
            entity.Property(e => e.AdvIncomeTaxValue).HasColumnType("decimal(18,4)").HasDefaultValue(0m);
            entity.Property(e => e.MrpCurrent).HasColumnType("decimal(18,4)").HasDefaultValue(0m);
            entity.Property(e => e.TradePriceCurrent).HasColumnType("decimal(18,4)").HasDefaultValue(0m);
            entity.Property(e => e.DistributionPriceCurrent).HasColumnType("decimal(18,4)").HasDefaultValue(0m);
            entity.Property(e => e.ProductPriceCurrent).HasColumnType("decimal(18,4)").HasDefaultValue(0m);
            entity.Property(e => e.LifecycleStatus).IsRequired().HasMaxLength(30).HasDefaultValue("Draft");
            entity.Property(e => e.CurrentSkuPriceCode).HasMaxLength(60);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasOne(e => e.DosageForm)
                .WithMany()
                .HasForeignKey(e => e.DosageFormCode)
                .HasPrincipalKey(e => e.DosageFormCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Category)
                .WithMany()
                .HasForeignKey(e => e.CategoryCode)
                .HasPrincipalKey(e => e.CategoryCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Manufacturer)
                .WithMany()
                .HasForeignKey(e => e.ManufacturerCode)
                .HasPrincipalKey(e => e.ManufacturerCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Supplier)
                .WithMany()
                .HasForeignKey(e => e.SupplierCode)
                .HasPrincipalKey(e => e.SupplierCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.PrimaryMolecule)
                .WithMany()
                .HasForeignKey(e => e.PrimaryMoleculeCode)
                .HasPrincipalKey(e => e.MoleculeCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.SalesTaxType)
                .WithMany()
                .HasForeignKey(e => e.SalesTaxTypeCode)
                .HasPrincipalKey(e => e.TaxTypeCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.AdvIncomeTaxType)
                .WithMany()
                .HasForeignKey(e => e.AdvIncomeTaxTypeCode)
                .HasPrincipalKey(e => e.TaxTypeCode)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<ProductPriceHistory>(entity =>
        {
            entity.ToTable("ProductPriceHistory");
            entity.HasKey(e => e.PriceHistoryId);
            entity.HasIndex(e => new { e.HontisProductCode, e.SkuPriceCode, e.PriceTypeCode }).IsUnique();
            entity.Property(e => e.HontisProductCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PriceTypeCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.PriceValue).HasColumnType("decimal(18,4)");
            entity.Property(e => e.Currency).IsRequired().HasMaxLength(10).HasDefaultValue("PKR");
            entity.Property(e => e.SkuPriceCode).IsRequired().HasMaxLength(60);
            entity.Property(e => e.Source).HasMaxLength(50);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.HontisProductCode)
                .HasPrincipalKey(e => e.HontisProductCode)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Speciality>(entity =>
        {
            entity.ToTable("Speciality");
            entity.HasKey(e => e.SpecialityCode);
            entity.Property(e => e.SpecialityCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.SpecialityName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<DoctorStatus>(entity =>
        {
            entity.ToTable("DoctorStatus");
            entity.HasKey(e => e.DoctorStatusCode);
            entity.Property(e => e.DoctorStatusCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DoctorStatusName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<GeoRegion>(entity =>
        {
            entity.ToTable("GeoRegion");
            entity.HasKey(e => e.RegionCode);
            entity.Property(e => e.RegionCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.RegionName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Country).HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasMany(e => e.Cities)
                .WithOne(e => e.Region)
                .HasForeignKey(e => e.RegionCode)
                .HasPrincipalKey(e => e.RegionCode)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<GeoCity>(entity =>
        {
            entity.ToTable("GeoCity");
            entity.HasKey(e => e.CityCode);
            entity.Property(e => e.CityCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.CityName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.RegionCode).HasMaxLength(30);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasMany(e => e.Bricks)
                .WithOne(e => e.City)
                .HasForeignKey(e => e.CityCode)
                .HasPrincipalKey(e => e.CityCode)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<GeoBrick>(entity =>
        {
            entity.ToTable("GeoBrick");
            entity.HasKey(e => e.BrickCode);
            entity.Property(e => e.BrickCode).IsRequired().HasMaxLength(40);
            entity.Property(e => e.BrickName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.CityCode).HasMaxLength(30);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasOne(e => e.City)
                .WithMany(e => e.Bricks)
                .HasForeignKey(e => e.CityCode)
                .HasPrincipalKey(e => e.CityCode)
                .OnDelete(DeleteBehavior.SetNull);
        });

        modelBuilder.Entity<RuleLevel>(entity =>
        {
            entity.ToTable("RuleLevel");
            entity.HasKey(e => e.RuleLevelCode);
            entity.Property(e => e.RuleLevelCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.RuleLevelName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<AllocationType>(entity =>
        {
            entity.ToTable("AllocationType");
            entity.HasKey(e => e.AllocationTypeCode);
            entity.Property(e => e.AllocationTypeCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.AllocationTypeName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Notes).HasMaxLength(300);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<RuleStatus>(entity =>
        {
            entity.ToTable("RuleStatus");
            entity.HasKey(e => e.RuleStatusCode);
            entity.Property(e => e.RuleStatusCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.RuleStatusName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<ClinicType>(entity =>
        {
            entity.ToTable("ClinicType");
            entity.HasKey(e => e.ClinicTypeCode);
            entity.Property(e => e.ClinicTypeCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.ClinicTypeName).IsRequired().HasMaxLength(150);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<PriceType>(entity =>
        {
            entity.ToTable("PriceType");
            entity.HasKey(e => e.PriceTypeCode);
            entity.Property(e => e.PriceTypeCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.PriceTypeName).IsRequired().HasMaxLength(120);
            entity.Property(e => e.Notes).HasMaxLength(300);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<TaxTypeLookup>(entity =>
        {
            entity.ToTable("TaxType");
            entity.HasKey(e => e.TaxTypeCode);
            entity.Property(e => e.TaxTypeCode).IsRequired().HasMaxLength(20);
            entity.Property(e => e.TaxTypeName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.SortOrder).HasDefaultValue(0);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<DoctorAttributionRule>(entity =>
        {
            entity.ToTable("DoctorAttributionRule");
            entity.HasKey(e => e.RuleId);
            entity.HasIndex(e => e.RuleCode).IsUnique();
            entity.Property(e => e.RuleCode).IsRequired().HasMaxLength(60);
            entity.Property(e => e.RuleName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.RuleLevelCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.AllocationTypeCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.RuleStatusCode).IsRequired().HasMaxLength(30);
            entity.Property(e => e.DcCode).HasMaxLength(30);
            entity.Property(e => e.CustomerCode).HasMaxLength(80);
            entity.Property(e => e.BrickCode).HasMaxLength(40);
            entity.Property(e => e.CityCode).HasMaxLength(30);
            entity.Property(e => e.RegionCode).HasMaxLength(30);
            entity.Property(e => e.HontisProductCode).HasMaxLength(50);
            entity.Property(e => e.PercentPolicyCode).HasMaxLength(30);
            entity.Property(e => e.EffectiveFrom).IsRequired();
            entity.Property(e => e.Priority).IsRequired().HasDefaultValue(100);
            entity.Property(e => e.ApprovedBy).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(500);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasOne(e => e.RuleLevel)
                .WithMany()
                .HasForeignKey(e => e.RuleLevelCode)
                .HasPrincipalKey(e => e.RuleLevelCode)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.AllocationType)
                .WithMany()
                .HasForeignKey(e => e.AllocationTypeCode)
                .HasPrincipalKey(e => e.AllocationTypeCode)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.RuleStatus)
                .WithMany()
                .HasForeignKey(e => e.RuleStatusCode)
                .HasPrincipalKey(e => e.RuleStatusCode)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Brick)
                .WithMany()
                .HasForeignKey(e => e.BrickCode)
                .HasPrincipalKey(e => e.BrickCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.City)
                .WithMany()
                .HasForeignKey(e => e.CityCode)
                .HasPrincipalKey(e => e.CityCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(e => e.Region)
                .WithMany()
                .HasForeignKey(e => e.RegionCode)
                .HasPrincipalKey(e => e.RegionCode)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasCheckConstraint(
                "CK_DoctorAttributionRule_LevelScope",
                "(RuleLevelCode = 'RL-STORE' AND DcCode IS NOT NULL AND CustomerCode IS NOT NULL AND BrickCode IS NULL AND CityCode IS NULL AND RegionCode IS NULL) " +
                "OR (RuleLevelCode = 'RL-BRICK' AND BrickCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND CityCode IS NULL AND RegionCode IS NULL) " +
                "OR (RuleLevelCode = 'RL-CITY' AND CityCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND BrickCode IS NULL AND RegionCode IS NULL) " +
                "OR (RuleLevelCode = 'RL-REGION' AND RegionCode IS NOT NULL AND DcCode IS NULL AND CustomerCode IS NULL AND BrickCode IS NULL AND CityCode IS NULL)"
            );

            entity.HasCheckConstraint(
                "CK_DoctorAttributionRule_EffectiveDates",
                "(EffectiveTo IS NULL OR EffectiveTo >= EffectiveFrom)"
            );

            entity.HasCheckConstraint(
                "CK_DoctorAttributionRule_ProductScope",
                "(AppliesToAllProducts = 1 AND HontisProductCode IS NULL) OR (AppliesToAllProducts = 0 AND HontisProductCode IS NOT NULL)"
            );

            entity.HasCheckConstraint(
                "CK_DoctorAttributionRule_PercentPolicy",
                "(AllocationTypeCode = 'AT-PCT' AND PercentPolicyCode IS NOT NULL) OR (AllocationTypeCode <> 'AT-PCT' AND PercentPolicyCode IS NULL)"
            );
        });

        modelBuilder.Entity<DoctorAttributionAllocation>(entity =>
        {
            entity.ToTable("DoctorAttributionAllocation");
            entity.HasKey(e => e.AllocationId);
            entity.Property(e => e.AllocationPercent).HasColumnType("decimal(5,2)");
            entity.Property(e => e.Notes).HasMaxLength(300);
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasIndex(e => new { e.RuleId, e.DoctorId }).IsUnique();

            entity.HasCheckConstraint(
                "CK_DoctorAttributionAllocation_Percent",
                "(AllocationPercent IS NULL OR (AllocationPercent > 0 AND AllocationPercent <= 100))"
            );

            entity.HasOne(e => e.Rule)
                .WithMany(e => e.Allocations)
                .HasForeignKey(e => e.RuleId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(e => e.Doctor)
                .WithMany()
                .HasForeignKey(e => e.DoctorId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<EmailAccount>(entity =>
        {
            entity.ToTable("EmailAccounts");
            entity.HasKey(e => e.EmailAccountId);
            entity.Property(e => e.AccountName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.EmailAddress).IsRequired().HasMaxLength(255);
            entity.Property(e => e.DisplayName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.ImapHost).IsRequired().HasMaxLength(255);
            entity.Property(e => e.ImapPort).IsRequired().HasDefaultValue(993);
            entity.Property(e => e.ImapUseSsl).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.SmtpHost).IsRequired().HasMaxLength(255);
            entity.Property(e => e.SmtpPort).IsRequired().HasDefaultValue(465);
            entity.Property(e => e.SmtpUseSsl).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.EncryptedPassword).IsRequired();
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).IsRequired().HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);
        });

        modelBuilder.Entity<EmailDraft>(entity =>
        {
            entity.ToTable("EmailDrafts");
            entity.HasKey(e => e.EmailDraftId);
            entity.Property(e => e.ToRecipients).IsRequired().HasColumnType("nvarchar(max)");
            entity.Property(e => e.CcRecipients).HasColumnType("nvarchar(max)");
            entity.Property(e => e.BccRecipients).HasColumnType("nvarchar(max)");
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(998);
            entity.Property(e => e.BodyHtml).HasColumnType("nvarchar(max)");
            entity.Property(e => e.InReplyToMessageId).HasMaxLength(500);
            entity.Property(e => e.ForwardOfMessageId).HasMaxLength(500);
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(e => e.OwnedByUser)
                .WithMany()
                .HasForeignKey(e => e.OwnedByUserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<EmailSentLog>(entity =>
        {
            entity.ToTable("EmailSentLogs");
            entity.HasKey(e => e.EmailSentLogId);
            entity.Property(e => e.ToRecipients).IsRequired().HasColumnType("nvarchar(max)");
            entity.Property(e => e.CcRecipients).HasColumnType("nvarchar(max)");
            entity.Property(e => e.BccRecipients).HasColumnType("nvarchar(max)");
            entity.Property(e => e.Subject).IsRequired().HasMaxLength(998);
            entity.Property(e => e.DeliveryStatus).IsRequired().HasMaxLength(30).HasDefaultValue("Sent");
            entity.Property(e => e.ErrorMessage).HasMaxLength(2000);
            entity.Property(e => e.SentOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(e => e.SentByUser)
                .WithMany()
                .HasForeignKey(e => e.SentByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<DoctorMaster>(entity =>
        {
            entity.ToTable("DoctorMaster");
            entity.HasKey(e => e.DoctorId);
            entity.HasIndex(e => e.DoctorCode).IsUnique();
            entity.Property(e => e.DoctorCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DoctorName).IsRequired().HasMaxLength(200);
            entity.Property(e => e.SpecialityCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.DoctorStatusCode).IsRequired().HasMaxLength(50);
            entity.Property(e => e.PrimaryCityCode).HasMaxLength(50);
            entity.Property(e => e.Phone).HasMaxLength(50);
            entity.Property(e => e.Email).HasMaxLength(200);
            entity.Property(e => e.FirstContactBy).HasMaxLength(100);
            entity.Property(e => e.Notes).HasMaxLength(2000);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);
            entity.Property(e => e.UpdatedBy).HasMaxLength(100);

            entity.HasOne(e => e.Speciality)
                .WithMany()
                .HasForeignKey(e => e.SpecialityCode)
                .HasPrincipalKey(e => e.SpecialityCode)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.DoctorStatus)
                .WithMany()
                .HasForeignKey(e => e.DoctorStatusCode)
                .HasPrincipalKey(e => e.DoctorStatusCode)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.PrimaryCity)
                .WithMany()
                .HasForeignKey(e => e.PrimaryCityCode)
                .HasPrincipalKey(e => e.CityCode)
                .OnDelete(DeleteBehavior.SetNull);
        });
    }
}
