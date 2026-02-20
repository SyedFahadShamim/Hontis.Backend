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
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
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
            entity.Property(e => e.IsActive).IsRequired().HasDefaultValue(true);
            entity.Property(e => e.CreatedOn).IsRequired().HasDefaultValueSql("GETUTCDATE()");
            entity.Property(e => e.CreatedBy).HasMaxLength(100);

            entity.HasOne(e => e.Product)
                .WithMany()
                .HasForeignKey(e => e.HontisProductCode)
                .HasPrincipalKey(e => e.HontisProductCode)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
