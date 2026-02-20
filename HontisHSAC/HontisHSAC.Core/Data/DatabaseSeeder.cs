using HontisHSAC.Core.Entities;
using HontisHSAC.Core.Interfaces;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HontisHSAC.Core.Data;

public class DatabaseSeeder
{
    private readonly ApplicationDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly ILogger<DatabaseSeeder> _logger;

    public DatabaseSeeder(
        ApplicationDbContext context,
        IPasswordHasher passwordHasher,
        ILogger<DatabaseSeeder> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _logger = logger;
    }

    public async Task SeedAsync()
    {
        try
        {
            await _context.Database.MigrateAsync();

            if (await _context.Permissions.AnyAsync())
            {
                _logger.LogInformation("Database already seeded");
                return;
            }

            _logger.LogInformation("Starting database seeding...");

            await SeedPermissions();
            await SeedRoles();
            await SeedAdminUser();
            await SeedProductCategories();
            await SeedManufacturers();
            await SeedSuppliers();
            await SeedDosageForms();
            await SeedMolecules();
            await SeedTaxTypes();
            await SeedProducts();

            _logger.LogInformation("Database seeding completed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database");
            throw;
        }
    }

    private async Task SeedPermissions()
    {
        var permissions = new List<AppPermission>
        {
            new AppPermission { PermissionCode = "USER_CREATE", PermissionName = "Create User", ModuleName = "User Management", Description = "Create new users in the system" },
            new AppPermission { PermissionCode = "USER_READ", PermissionName = "Read User", ModuleName = "User Management", Description = "View user details" },
            new AppPermission { PermissionCode = "USER_UPDATE", PermissionName = "Update User", ModuleName = "User Management", Description = "Update user information" },
            new AppPermission { PermissionCode = "USER_DELETE", PermissionName = "Delete User", ModuleName = "User Management", Description = "Delete users from the system" },
            new AppPermission { PermissionCode = "USER_ACTIVATE", PermissionName = "Activate/Deactivate User", ModuleName = "User Management", Description = "Enable or disable user accounts" },
            new AppPermission { PermissionCode = "USER_RESET_PASSWORD", PermissionName = "Reset User Password", ModuleName = "User Management", Description = "Reset user passwords" },
            new AppPermission { PermissionCode = "USER_ASSIGN_ROLES", PermissionName = "Assign Roles to User", ModuleName = "User Management", Description = "Assign or remove roles from users" },

            new AppPermission { PermissionCode = "ROLE_CREATE", PermissionName = "Create Role", ModuleName = "Role Management", Description = "Create new roles" },
            new AppPermission { PermissionCode = "ROLE_READ", PermissionName = "Read Role", ModuleName = "Role Management", Description = "View role details" },
            new AppPermission { PermissionCode = "ROLE_UPDATE", PermissionName = "Update Role", ModuleName = "Role Management", Description = "Update role information" },
            new AppPermission { PermissionCode = "ROLE_DELETE", PermissionName = "Delete Role", ModuleName = "Role Management", Description = "Delete roles from the system" },
            new AppPermission { PermissionCode = "ROLE_ASSIGN_PERMISSIONS", PermissionName = "Assign Permissions to Role", ModuleName = "Role Management", Description = "Assign or remove permissions from roles" },

            new AppPermission { PermissionCode = "PERMISSION_READ", PermissionName = "Read Permission", ModuleName = "Permission Management", Description = "View permission details" },
            new AppPermission { PermissionCode = "PERMISSION_ASSIGN", PermissionName = "Assign Permission", ModuleName = "Permission Management", Description = "Assign permissions to roles" },

            new AppPermission { PermissionCode = "MASTER_PRODUCT_VIEW", PermissionName = "View Product Categories", ModuleName = "Master Data", Description = "View product category master data" },
            new AppPermission { PermissionCode = "MASTER_PRODUCT_EDIT", PermissionName = "Edit Product Categories", ModuleName = "Master Data", Description = "Create, update, and manage product category master data" },

            new AppPermission { PermissionCode = "MASTER_MANUFACTURER_VIEW", PermissionName = "View Manufacturers", ModuleName = "Master Data", Description = "View manufacturer master data" },
            new AppPermission { PermissionCode = "MASTER_MANUFACTURER_EDIT", PermissionName = "Edit Manufacturers", ModuleName = "Master Data", Description = "Create, update, and manage manufacturer master data" },

            new AppPermission { PermissionCode = "MASTER_SUPPLIER_VIEW", PermissionName = "View Suppliers", ModuleName = "Master Data", Description = "View supplier master data" },
            new AppPermission { PermissionCode = "MASTER_SUPPLIER_EDIT", PermissionName = "Edit Suppliers", ModuleName = "Master Data", Description = "Create, update, and manage supplier master data" },

            new AppPermission { PermissionCode = "MASTER_DOSAGEFORM_VIEW", PermissionName = "View Dosage Forms", ModuleName = "Master Data", Description = "View dosage form master data" },
            new AppPermission { PermissionCode = "MASTER_DOSAGEFORM_EDIT", PermissionName = "Edit Dosage Forms", ModuleName = "Master Data", Description = "Create, update, and manage dosage form master data" }
        };

        await _context.Permissions.AddRangeAsync(permissions);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Seeded {permissions.Count} permissions");
    }

    private async Task SeedRoles()
    {
        var allPermissions = await _context.Permissions.ToListAsync();

        var roles = new List<(AppRole Role, List<string> PermissionCodes)>
        {
            (new AppRole { RoleCode = "ADMIN", RoleName = "Administrator", Description = "Full system access with all permissions" },
                allPermissions.Select(p => p.PermissionCode).ToList()),

            (new AppRole { RoleCode = "USER_MANAGER", RoleName = "User Manager", Description = "Can manage users and their roles" },
                new List<string> { "USER_CREATE", "USER_READ", "USER_UPDATE", "USER_DELETE", "USER_ACTIVATE", "USER_RESET_PASSWORD", "USER_ASSIGN_ROLES" }),

            (new AppRole { RoleCode = "ROLE_MANAGER", RoleName = "Role Manager", Description = "Can manage roles and permissions" },
                new List<string> { "ROLE_CREATE", "ROLE_READ", "ROLE_UPDATE", "ROLE_DELETE", "ROLE_ASSIGN_PERMISSIONS", "PERMISSION_READ", "PERMISSION_ASSIGN" }),

            (new AppRole { RoleCode = "READ_ONLY", RoleName = "Read Only", Description = "View-only access to system resources" },
                new List<string> { "USER_READ", "ROLE_READ", "PERMISSION_READ" })
        };

        foreach (var (role, permissionCodes) in roles)
        {
            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();

            foreach (var permCode in permissionCodes)
            {
                var permission = allPermissions.FirstOrDefault(p => p.PermissionCode == permCode);
                if (permission != null)
                {
                    await _context.RolePermissions.AddAsync(new AppRolePermission
                    {
                        RoleId = role.RoleId,
                        PermissionId = permission.PermissionId,
                        GrantedBy = "system"
                    });
                }
            }

            await _context.SaveChangesAsync();
        }

        _logger.LogInformation($"Seeded {roles.Count} roles with permissions");
    }

    private async Task SeedAdminUser()
    {
        const string adminUsername = "admin";
        const string adminEmail = "admin@hontis.com";
        const string adminPassword = "Admin@123";

        var adminRole = await _context.Roles.FirstOrDefaultAsync(r => r.RoleCode == "ADMIN");

        if (adminRole == null)
        {
            _logger.LogError("ADMIN role not found");
            return;
        }

        var adminUser = new AppUser
        {
            Username = adminUsername,
            Email = adminEmail,
            FullName = "System Administrator",
            PasswordHash = _passwordHasher.HashPassword(adminPassword),
            CreatedBy = "system"
        };

        await _context.Users.AddAsync(adminUser);
        await _context.SaveChangesAsync();

        await _context.UserRoles.AddAsync(new AppUserRole
        {
            UserId = adminUser.UserId,
            RoleId = adminRole.RoleId,
            AssignedBy = "system"
        });

        await _context.SaveChangesAsync();

        _logger.LogInformation("========================================");
        _logger.LogInformation("ADMIN USER CREATED");
        _logger.LogInformation("========================================");
        _logger.LogInformation($"Username: {adminUsername}");
        _logger.LogInformation($"Email: {adminEmail}");
        _logger.LogInformation($"Password: {adminPassword}");
        _logger.LogInformation("========================================");
        _logger.LogInformation("Please change the admin password after first login!");
        _logger.LogInformation("========================================");
    }

    private async Task SeedProductCategories()
    {
        var categories = new List<ProductCategory>
        {
            new ProductCategory
            {
                CategoryCode = "ELEC",
                CategoryName = "Electronics",
                Description = "Electronic devices and components",
                Status = "Active",
                SortOrder = 1,
                CreatedBy = "system"
            },
            new ProductCategory
            {
                CategoryCode = "FURN",
                CategoryName = "Furniture",
                Description = "Home and office furniture items",
                Status = "Active",
                SortOrder = 2,
                CreatedBy = "system"
            },
            new ProductCategory
            {
                CategoryCode = "APPL",
                CategoryName = "Appliances",
                Description = "Home and kitchen appliances",
                Status = "Active",
                SortOrder = 3,
                CreatedBy = "system"
            }
        };

        await _context.ProductCategories.AddRangeAsync(categories);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Seeded {categories.Count} product categories");
    }

    private async Task SeedManufacturers()
    {
        var manufacturers = new List<Manufacturer>
        {
            new Manufacturer
            {
                ManufacturerCode = "MFG-001",
                ManufacturerName = "ABC Pharma",
                Country = "Pakistan",
                Status = "Active",
                CreatedBy = "system"
            },
            new Manufacturer
            {
                ManufacturerCode = "MFG-002",
                ManufacturerName = "Cenurgy Pharma",
                Country = "Pakistan",
                Status = "Active",
                CreatedBy = "system"
            }
        };

        await _context.Manufacturers.AddRangeAsync(manufacturers);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Seeded {manufacturers.Count} manufacturers");
    }

    private async Task SeedSuppliers()
    {
        var suppliers = new List<Supplier>
        {
            new Supplier
            {
                SupplierCode = "SUP-001",
                SupplierName = "Cenurgy Pharma Islamabad",
                City = "Islamabad",
                Country = "Pakistan",
                Status = "Active",
                CreatedBy = "system"
            },
            new Supplier
            {
                SupplierCode = "SUP-002",
                SupplierName = "ABC Supply Chain",
                City = "Karachi",
                Country = "Pakistan",
                Status = "Active",
                CreatedBy = "system"
            }
        };

        await _context.Suppliers.AddRangeAsync(suppliers);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Seeded {suppliers.Count} suppliers");
    }

    private async Task SeedDosageForms()
    {
        var dosageForms = new List<DosageForm>
        {
            new DosageForm
            {
                DosageFormCode = "DF-SYR",
                DosageFormName = "Syrup",
                Status = "Active",
                CreatedBy = "system"
            },
            new DosageForm
            {
                DosageFormCode = "DF-TAB",
                DosageFormName = "Tablet",
                Status = "Active",
                CreatedBy = "system"
            },
            new DosageForm
            {
                DosageFormCode = "DF-CAP",
                DosageFormName = "Capsule",
                Status = "Active",
                CreatedBy = "system"
            },
            new DosageForm
            {
                DosageFormCode = "DF-INJ",
                DosageFormName = "Injection",
                Status = "Active",
                CreatedBy = "system"
            }
        };

        await _context.DosageForms.AddRangeAsync(dosageForms);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Seeded {dosageForms.Count} dosage forms");
    }

    private async Task SeedMolecules()
    {
        var molecules = new List<Molecule>
        {
            new Molecule
            {
                MoleculeCode = "MOL-IVYLEAF",
                MoleculeName = "Ivy Leaf Extract",
                Status = "Active",
                CreatedBy = "system"
            },
            new Molecule
            {
                MoleculeCode = "MOL-PARACETAMOL",
                MoleculeName = "Paracetamol",
                Status = "Active",
                CreatedBy = "system"
            },
            new Molecule
            {
                MoleculeCode = "MOL-IBUPROFEN",
                MoleculeName = "Ibuprofen",
                Status = "Active",
                CreatedBy = "system"
            },
            new Molecule
            {
                MoleculeCode = "MOL-AMOXICILLIN",
                MoleculeName = "Amoxicillin",
                Status = "Active",
                CreatedBy = "system"
            }
        };

        await _context.Molecules.AddRangeAsync(molecules);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Seeded {molecules.Count} molecules");
    }

    private async Task SeedTaxTypes()
    {
        var taxTypes = new List<TaxType>
        {
            new TaxType
            {
                TaxTypeCode = "PERCENT",
                TaxTypeName = "Percentage",
                Status = "Active",
                CreatedBy = "system"
            },
            new TaxType
            {
                TaxTypeCode = "PER_UNIT",
                TaxTypeName = "Per Unit (Fixed)",
                Status = "Active",
                CreatedBy = "system"
            }
        };

        await _context.TaxTypes.AddRangeAsync(taxTypes);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Seeded {taxTypes.Count} tax types");
    }

    private async Task SeedProducts()
    {
        var effectiveDate = DateTime.UtcNow;

        var products = new List<ProductMaster>
        {
            new ProductMaster
            {
                HontisProductCode = "HTS-KOFF-120",
                ProductName = "Kuff-Off Syrup 120ml",
                BrandName = "Kuff-Off",
                DosageFormCode = "DF-SYR",
                CategoryCode = "ELEC",
                ManufacturerCode = "MFG-001",
                SupplierCode = "SUP-001",
                PrimaryMoleculeCode = "MOL-IVYLEAF",
                SalesTaxTypeCode = "PERCENT",
                SalesTaxValue = 17.0m,
                AdvIncomeTaxTypeCode = "PERCENT",
                AdvIncomeTaxValue = 1.0m,
                MrpCurrent = 350.00m,
                TradePriceCurrent = 280.00m,
                DistributionPriceCurrent = 245.00m,
                ProductPriceCurrent = 210.00m,
                PriceEffectiveFrom = effectiveDate,
                LifecycleStatus = "Active",
                CurrentSkuPriceCode = "INIT-2025-01",
                CreatedBy = "system"
            },
            new ProductMaster
            {
                HontisProductCode = "HTS-PARA-500",
                ProductName = "Panadol Extra 500mg Tablet",
                BrandName = "Panadol",
                DosageFormCode = "DF-TAB",
                CategoryCode = "ELEC",
                ManufacturerCode = "MFG-002",
                SupplierCode = "SUP-002",
                PrimaryMoleculeCode = "MOL-PARACETAMOL",
                SalesTaxTypeCode = "PERCENT",
                SalesTaxValue = 17.0m,
                MrpCurrent = 120.00m,
                TradePriceCurrent = 96.00m,
                DistributionPriceCurrent = 84.00m,
                ProductPriceCurrent = 72.00m,
                PriceEffectiveFrom = effectiveDate,
                LifecycleStatus = "Active",
                CurrentSkuPriceCode = "INIT-2025-01",
                CreatedBy = "system"
            }
        };

        await _context.Products.AddRangeAsync(products);
        await _context.SaveChangesAsync();

        var priceHistoryRows = new List<ProductPriceHistory>();

        foreach (var product in products)
        {
            var prices = new (string TypeCode, decimal Value)[]
            {
                ("MRP", product.MrpCurrent),
                ("TRADE", product.TradePriceCurrent),
                ("DISTRIBUTION", product.DistributionPriceCurrent),
                ("PRODUCT", product.ProductPriceCurrent),
            };

            foreach (var (typeCode, value) in prices)
            {
                priceHistoryRows.Add(new ProductPriceHistory
                {
                    HontisProductCode = product.HontisProductCode,
                    PriceTypeCode = typeCode,
                    PriceValue = value,
                    Currency = "PKR",
                    EffectiveFrom = effectiveDate,
                    SkuPriceCode = "INIT-2025-01",
                    Source = "Initial Seed",
                    CreatedBy = "system"
                });
            }
        }

        await _context.ProductPriceHistory.AddRangeAsync(priceHistoryRows);
        await _context.SaveChangesAsync();

        _logger.LogInformation($"Seeded {products.Count} products with {priceHistoryRows.Count} price history rows");
    }

    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        using var scope = serviceProvider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var passwordHasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();
        var logger = scope.ServiceProvider.GetRequiredService<ILogger<DatabaseSeeder>>();

        var seeder = new DatabaseSeeder(context, passwordHasher, logger);
        await seeder.SeedAsync();
    }
}
