using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using HontisHSAC.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class ProductService : IProductService
{
    private readonly ApplicationDbContext _context;

    public ProductService(ApplicationDbContext context)
    {
        _context = context;
    }

    private static readonly string[] ValidLifecycleStatuses = { "Draft", "Active", "Discontinued", "Cancelled" };

    public async Task<PagedResult<ProductListResponse>> GetAllAsync(ProductQueryParams queryParams)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.Manufacturer)
            .Include(p => p.DosageForm)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchTerm = queryParams.Search.ToLower();
            query = query.Where(p =>
                p.HontisProductCode.ToLower().Contains(searchTerm) ||
                p.ProductName.ToLower().Contains(searchTerm) ||
                (p.BrandName != null && p.BrandName.ToLower().Contains(searchTerm)));
        }

        var statusFilter = !string.IsNullOrWhiteSpace(queryParams.Status)
            ? queryParams.Status
            : queryParams.LifecycleStatus;

        if (!string.IsNullOrWhiteSpace(statusFilter))
            query = query.Where(p => p.LifecycleStatus == statusFilter);

        if (!string.IsNullOrWhiteSpace(queryParams.CategoryCode))
            query = query.Where(p => p.CategoryCode == queryParams.CategoryCode);

        if (!string.IsNullOrWhiteSpace(queryParams.ManufacturerCode))
            query = query.Where(p => p.ManufacturerCode == queryParams.ManufacturerCode);

        if (!string.IsNullOrWhiteSpace(queryParams.SupplierCode))
            query = query.Where(p => p.SupplierCode == queryParams.SupplierCode);

        if (!string.IsNullOrWhiteSpace(queryParams.DosageFormCode))
            query = query.Where(p => p.DosageFormCode == queryParams.DosageFormCode);

        var totalCount = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
        {
            query = queryParams.SortBy.ToLower() switch
            {
                "productcode" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.HontisProductCode) : query.OrderBy(p => p.HontisProductCode),
                "productname" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.ProductName) : query.OrderBy(p => p.ProductName),
                "mrp" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.MrpCurrent) : query.OrderBy(p => p.MrpCurrent),
                "status" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.LifecycleStatus) : query.OrderBy(p => p.LifecycleStatus),
                "priceeffectivefrom" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.PriceEffectiveFrom) : query.OrderBy(p => p.PriceEffectiveFrom),
                "updatedon" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(p => p.UpdatedOn) : query.OrderBy(p => p.UpdatedOn),
                _ => query.OrderByDescending(p => p.CreatedOn)
            };
        }
        else
        {
            query = query.OrderByDescending(p => p.CreatedOn);
        }

        var items = await query
            .Skip((queryParams.Page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(p => new ProductListResponse
            {
                ProductId = p.ProductId,
                HontisProductCode = p.HontisProductCode,
                ProductName = p.ProductName,
                BrandName = p.BrandName,
                CategoryCode = p.CategoryCode,
                CategoryName = p.Category != null ? p.Category.CategoryName : null,
                ManufacturerCode = p.ManufacturerCode,
                ManufacturerName = p.Manufacturer != null ? p.Manufacturer.ManufacturerName : null,
                DosageFormName = p.DosageForm != null ? p.DosageForm.DosageFormName : null,
                MrpCurrent = p.MrpCurrent,
                LifecycleStatus = p.LifecycleStatus,
                CurrentSkuPriceCode = p.CurrentSkuPriceCode,
                UpdatedOn = p.UpdatedOn
            })
            .ToListAsync();

        return new PagedResult<ProductListResponse>
        {
            Items = items, TotalCount = totalCount,
            Page = queryParams.Page, PageSize = queryParams.PageSize
        };
    }

    public async Task<ProductDetailResponse?> GetByIdAsync(long productId)
    {
        return await _context.Products
            .Include(p => p.Category).Include(p => p.Manufacturer)
            .Include(p => p.Supplier).Include(p => p.DosageForm)
            .Include(p => p.PrimaryMolecule).Include(p => p.SalesTaxType)
            .Include(p => p.AdvIncomeTaxType)
            .Where(p => p.ProductId == productId)
            .Select(p => new ProductDetailResponse
            {
                ProductId = p.ProductId,
                HontisProductCode = p.HontisProductCode,
                ProductName = p.ProductName,
                BrandName = p.BrandName,
                DosageFormCode = p.DosageFormCode,
                DosageFormName = p.DosageForm != null ? p.DosageForm.DosageFormName : null,
                CategoryCode = p.CategoryCode,
                CategoryName = p.Category != null ? p.Category.CategoryName : null,
                ManufacturerCode = p.ManufacturerCode,
                ManufacturerName = p.Manufacturer != null ? p.Manufacturer.ManufacturerName : null,
                SupplierCode = p.SupplierCode,
                SupplierName = p.Supplier != null ? p.Supplier.SupplierName : null,
                PrimaryMoleculeCode = p.PrimaryMoleculeCode,
                PrimaryMoleculeName = p.PrimaryMolecule != null ? p.PrimaryMolecule.MoleculeName : null,
                SalesTaxTypeCode = p.SalesTaxTypeCode,
                SalesTaxValue = p.SalesTaxValue,
                AdvIncomeTaxTypeCode = p.AdvIncomeTaxTypeCode,
                AdvIncomeTaxValue = p.AdvIncomeTaxValue,
                MrpCurrent = p.MrpCurrent,
                TradePriceCurrent = p.TradePriceCurrent,
                DistributionPriceCurrent = p.DistributionPriceCurrent,
                ProductPriceCurrent = p.ProductPriceCurrent,
                PriceEffectiveFrom = p.PriceEffectiveFrom,
                LifecycleStatus = p.LifecycleStatus,
                CurrentSkuPriceCode = p.CurrentSkuPriceCode,
                CreatedOn = p.CreatedOn,
                CreatedBy = p.CreatedBy,
                UpdatedOn = p.UpdatedOn,
                UpdatedBy = p.UpdatedBy
            })
            .FirstOrDefaultAsync();
    }

    public async Task<ProductDetailResponse> CreateAsync(CreateProductRequest request, string createdBy)
    {
        var normalizedCode = request.HontisProductCode.ToUpper().Trim();
        var skuPriceCode = request.SkuPriceCode?.Trim();
        if (string.IsNullOrWhiteSpace(skuPriceCode))
            skuPriceCode = GenerateSkuPriceCode();
        if (skuPriceCode.Length > 60)
            throw new InvalidOperationException("SKU Product Price Code must be 60 characters or fewer.");

        var exists = await _context.Products.AnyAsync(p => p.HontisProductCode == normalizedCode);
        if (exists)
            throw new InvalidOperationException($"Product code '{normalizedCode}' already exists.");

        if (!ValidLifecycleStatuses.Contains(request.LifecycleStatus))
            throw new InvalidOperationException($"Lifecycle status must be one of: {string.Join(", ", ValidLifecycleStatuses)}.");

        var effectiveFrom = request.PriceEffectiveFrom ?? DateTime.UtcNow;

        var product = new ProductMaster
        {
            HontisProductCode = normalizedCode,
            ProductName = request.ProductName.Trim(),
            BrandName = request.BrandName?.Trim(),
            DosageFormCode = request.DosageFormCode?.Trim(),
            CategoryCode = request.CategoryCode?.Trim(),
            ManufacturerCode = request.ManufacturerCode?.Trim(),
            SupplierCode = request.SupplierCode?.Trim(),
            PrimaryMoleculeCode = request.PrimaryMoleculeCode?.Trim(),
            SalesTaxTypeCode = request.SalesTaxTypeCode?.Trim(),
            SalesTaxValue = request.SalesTaxValue,
            AdvIncomeTaxTypeCode = request.AdvIncomeTaxTypeCode?.Trim(),
            AdvIncomeTaxValue = request.AdvIncomeTaxValue,
            MrpCurrent = request.MrpCurrent,
            TradePriceCurrent = request.TradePriceCurrent,
            DistributionPriceCurrent = request.DistributionPriceCurrent,
            ProductPriceCurrent = request.ProductPriceCurrent,
            PriceEffectiveFrom = effectiveFrom,
            LifecycleStatus = request.LifecycleStatus,
            CurrentSkuPriceCode = skuPriceCode,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };

        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();

        var priceMap = new Dictionary<string, decimal>
        {
            { "MRP", request.MrpCurrent },
            { "TRADE", request.TradePriceCurrent },
            { "DISTRIBUTION", request.DistributionPriceCurrent },
            { "PRODUCT", request.ProductPriceCurrent }
        };

        await AddPriceHistoryRows(normalizedCode, skuPriceCode, effectiveFrom, priceMap, createdBy, "Initial");

        await _context.SaveChangesAsync();
        return (await GetByIdAsync(product.ProductId))!;
    }

    public async Task<ProductDetailResponse> UpdateAsync(long productId, UpdateProductRequest request, string updatedBy)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (product == null)
            throw new InvalidOperationException("Product not found.");

        var normalizedCode = request.HontisProductCode.ToUpper().Trim();
        var duplicateExists = await _context.Products
            .AnyAsync(p => p.HontisProductCode == normalizedCode && p.ProductId != productId);
        if (duplicateExists)
            throw new InvalidOperationException($"Product code '{normalizedCode}' already exists.");

        if (!ValidLifecycleStatuses.Contains(request.LifecycleStatus))
            throw new InvalidOperationException($"Lifecycle status must be one of: {string.Join(", ", ValidLifecycleStatuses)}.");

        product.HontisProductCode = normalizedCode;
        product.ProductName = request.ProductName.Trim();
        product.BrandName = request.BrandName?.Trim();
        product.DosageFormCode = request.DosageFormCode?.Trim();
        product.CategoryCode = request.CategoryCode?.Trim();
        product.ManufacturerCode = request.ManufacturerCode?.Trim();
        product.SupplierCode = request.SupplierCode?.Trim();
        product.PrimaryMoleculeCode = request.PrimaryMoleculeCode?.Trim();
        product.SalesTaxTypeCode = request.SalesTaxTypeCode?.Trim();
        product.SalesTaxValue = request.SalesTaxValue;
        product.AdvIncomeTaxTypeCode = request.AdvIncomeTaxTypeCode?.Trim();
        product.AdvIncomeTaxValue = request.AdvIncomeTaxValue;
        product.MrpCurrent = request.MrpCurrent;
        product.TradePriceCurrent = request.TradePriceCurrent;
        product.DistributionPriceCurrent = request.DistributionPriceCurrent;
        product.ProductPriceCurrent = request.ProductPriceCurrent;
        product.PriceEffectiveFrom = request.PriceEffectiveFrom;
        product.LifecycleStatus = request.LifecycleStatus;

        var pricesChanged =
            product.MrpCurrent != request.MrpCurrent ||
            product.TradePriceCurrent != request.TradePriceCurrent ||
            product.DistributionPriceCurrent != request.DistributionPriceCurrent ||
            product.ProductPriceCurrent != request.ProductPriceCurrent ||
            product.PriceEffectiveFrom != request.PriceEffectiveFrom;

        product.UpdatedBy = updatedBy;
        product.UpdatedOn = DateTime.UtcNow;

        if (pricesChanged)
        {
            var newSkuPriceCode = GenerateSkuPriceCode();
            var effectiveFrom = request.PriceEffectiveFrom ?? DateTime.UtcNow;
            await CloseActivePriceRows(product.HontisProductCode, effectiveFrom.AddDays(-1));

            var priceMap = new Dictionary<string, decimal>
            {
                { "MRP", request.MrpCurrent },
                { "TRADE", request.TradePriceCurrent },
                { "DISTRIBUTION", request.DistributionPriceCurrent },
                { "PRODUCT", request.ProductPriceCurrent }
            };

            await AddPriceHistoryRows(product.HontisProductCode, newSkuPriceCode, effectiveFrom, priceMap, updatedBy, "Update");
            product.CurrentSkuPriceCode = newSkuPriceCode;
        }

        await _context.SaveChangesAsync();
        return (await GetByIdAsync(product.ProductId))!;
    }

    public async Task<bool> UpdateLifecycleStatusAsync(long productId, string status, string updatedBy)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (product == null) return false;
        if (!ValidLifecycleStatuses.Contains(status))
            throw new InvalidOperationException($"Lifecycle status must be one of: {string.Join(", ", ValidLifecycleStatuses)}.");

        product.LifecycleStatus = status;
        product.UpdatedBy = updatedBy;
        product.UpdatedOn = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> DeleteAsync(long productId, string updatedBy)
    {
        var product = await _context.Products.FirstOrDefaultAsync(p => p.ProductId == productId);
        if (product == null) return false;

        product.LifecycleStatus = "Cancelled";
        product.UpdatedBy = updatedBy;
        product.UpdatedOn = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<MoleculeListResponse>> GetMoleculesAsync()
    {
        return await _context.Molecules
            .Where(m => m.Status == "Active")
            .OrderBy(m => m.MoleculeName)
            .Select(m => new MoleculeListResponse
            {
                MoleculeId = m.MoleculeId, MoleculeCode = m.MoleculeCode,
                MoleculeName = m.MoleculeName, Status = m.Status
            })
            .ToListAsync();
    }

    public async Task<List<TaxTypeListResponse>> GetTaxTypesAsync()
    {
        return await _context.TaxTypes
            .Where(t => t.Status == "Active")
            .OrderBy(t => t.TaxTypeName)
            .Select(t => new TaxTypeListResponse
            {
                TaxTypeId = t.TaxTypeId, TaxTypeCode = t.TaxTypeCode,
                TaxTypeName = t.TaxTypeName, Status = t.Status
            })
            .ToListAsync();
    }

    public async Task<ChangePricesResponse> ChangePricesAsync(string hontisProductCode, ChangePricesRequest request, string updatedBy)
    {
        var skuPriceCode = request.SkuPriceCode?.Trim();
        if (string.IsNullOrWhiteSpace(skuPriceCode))
            skuPriceCode = GenerateSkuPriceCode();
        if (skuPriceCode.Length > 60)
            throw new InvalidOperationException("SKU Product Price Code must be 60 characters or fewer.");
        if (request.Mrp < 0 || request.TradePrice < 0 || request.DistributionPrice < 0 || request.ProductPrice < 0)
            throw new InvalidOperationException("All prices must be >= 0.");

        var product = await _context.Products.FirstOrDefaultAsync(p => p.HontisProductCode == hontisProductCode);
        if (product == null)
            throw new InvalidOperationException($"Product '{hontisProductCode}' not found.");
        if (product.LifecycleStatus == "Cancelled")
            throw new InvalidOperationException("Cannot change prices for a cancelled product.");

        if (product.PriceEffectiveFrom.HasValue && request.EffectiveFrom <= product.PriceEffectiveFrom.Value)
            throw new InvalidOperationException(
                $"Effective date must be after the current effective date ({product.PriceEffectiveFrom.Value:yyyy-MM-dd}).");

        var skuExists = await _context.ProductPriceHistory
            .AnyAsync(h => h.HontisProductCode == hontisProductCode && h.SkuPriceCode == skuPriceCode);
        if (skuExists)
            throw new InvalidOperationException(
                "SKU Product Price Code already exists for this product. Please enter the latest manufacturer code.");

        var closingDate = request.EffectiveFrom.AddDays(-1);
        await CloseActivePriceRows(hontisProductCode, closingDate);

        var priceMap = new Dictionary<string, decimal>
        {
            { "MRP", request.Mrp }, { "TRADE", request.TradePrice },
            { "DISTRIBUTION", request.DistributionPrice }, { "PRODUCT", request.ProductPrice }
        };

        await AddPriceHistoryRows(
            hontisProductCode,
            skuPriceCode,
            request.EffectiveFrom,
            priceMap,
            updatedBy,
            request.Source,
            request.Notes,
            request.Currency ?? "PKR"
        );

        product.MrpCurrent = request.Mrp;
        product.TradePriceCurrent = request.TradePrice;
        product.DistributionPriceCurrent = request.DistributionPrice;
        product.ProductPriceCurrent = request.ProductPrice;
        product.PriceEffectiveFrom = request.EffectiveFrom;
        product.CurrentSkuPriceCode = skuPriceCode;
        product.UpdatedBy = updatedBy;
        product.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ChangePricesResponse
        {
            HontisProductCode = hontisProductCode,
            SkuPriceCode = skuPriceCode,
            MrpCurrent = request.Mrp,
            TradePriceCurrent = request.TradePrice,
            DistributionPriceCurrent = request.DistributionPrice,
            ProductPriceCurrent = request.ProductPrice,
            PriceEffectiveFrom = request.EffectiveFrom,
            CurrentSkuPriceCode = skuPriceCode
        };
    }

    public async Task<List<PriceHistoryResponse>> GetPriceHistoryAsync(string hontisProductCode)
    {
        return await _context.ProductPriceHistory
            .Where(h => h.HontisProductCode == hontisProductCode)
            .OrderByDescending(h => h.EffectiveFrom)
            .ThenBy(h => h.PriceTypeCode)
            .Select(h => new PriceHistoryResponse
            {
                PriceHistoryId = h.PriceHistoryId,
                HontisProductCode = h.HontisProductCode,
                PriceTypeCode = h.PriceTypeCode,
                PriceValue = h.PriceValue,
                Currency = h.Currency,
                EffectiveFrom = h.EffectiveFrom,
                EffectiveTo = h.EffectiveTo,
                SkuPriceCode = h.SkuPriceCode,
                Source = h.Source,
                Notes = h.Notes,
                CreatedOn = h.CreatedOn,
                CreatedBy = h.CreatedBy
            })
            .ToListAsync();
    }

    public async Task<CurrentPricesResponse?> GetCurrentPricesAsync(string hontisProductCode)
    {
        return await _context.Products
            .Where(p => p.HontisProductCode == hontisProductCode)
            .Select(p => new CurrentPricesResponse
            {
                HontisProductCode = p.HontisProductCode,
                ProductName = p.ProductName,
                MrpCurrent = p.MrpCurrent,
                TradePriceCurrent = p.TradePriceCurrent,
                DistributionPriceCurrent = p.DistributionPriceCurrent,
                ProductPriceCurrent = p.ProductPriceCurrent,
                PriceEffectiveFrom = p.PriceEffectiveFrom,
                CurrentSkuPriceCode = p.CurrentSkuPriceCode
            })
            .FirstOrDefaultAsync();
    }

    private static string GenerateSkuPriceCode()
    {
        return $"AUTO-{DateTime.UtcNow:yyyyMMddHHmmss}";
    }

    private async Task AddPriceHistoryRows(
        string hontisProductCode,
        string skuPriceCode,
        DateTime effectiveFrom,
        Dictionary<string, decimal> priceMap,
        string? createdBy,
        string? source,
        string? notes = null,
        string currency = "PKR")
    {
        foreach (var (priceType, priceValue) in priceMap)
        {
            await _context.ProductPriceHistory.AddAsync(new ProductPriceHistory
            {
                HontisProductCode = hontisProductCode,
                PriceTypeCode = priceType,
                PriceValue = priceValue,
                Currency = currency,
                EffectiveFrom = effectiveFrom,
                SkuPriceCode = skuPriceCode,
                Source = source,
                Notes = notes,
                CreatedBy = createdBy,
                CreatedOn = DateTime.UtcNow
            });
        }
    }

    private async Task CloseActivePriceRows(string hontisProductCode, DateTime closingDate)
    {
        var activeRows = await _context.ProductPriceHistory
            .Where(h => h.HontisProductCode == hontisProductCode && h.EffectiveTo == null)
            .ToListAsync();

        foreach (var row in activeRows)
            row.EffectiveTo = closingDate;
    }
}

