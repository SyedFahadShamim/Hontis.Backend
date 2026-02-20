using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using HontisHSAC.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class SupplierService : ISupplierService
{
    private readonly ApplicationDbContext _context;

    public SupplierService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<SupplierListResponse>> GetAllAsync(ProductCategoryQueryParams queryParams)
    {
        var query = _context.Suppliers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchTerm = queryParams.Search.ToLower();
            query = query.Where(s =>
                s.SupplierCode.ToLower().Contains(searchTerm) ||
                s.SupplierName.ToLower().Contains(searchTerm) ||
                (s.City != null && s.City.ToLower().Contains(searchTerm)) ||
                (s.Country != null && s.Country.ToLower().Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
        {
            query = query.Where(s => s.Status == queryParams.Status);
        }

        var totalCount = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
        {
            query = queryParams.SortBy.ToLower() switch
            {
                "suppliercode" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.SupplierCode)
                    : query.OrderBy(s => s.SupplierCode),
                "suppliername" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.SupplierName)
                    : query.OrderBy(s => s.SupplierName),
                "city" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.City)
                    : query.OrderBy(s => s.City),
                "country" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.Country)
                    : query.OrderBy(s => s.Country),
                "status" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.Status)
                    : query.OrderBy(s => s.Status),
                "updatedon" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(s => s.UpdatedOn)
                    : query.OrderBy(s => s.UpdatedOn),
                _ => query.OrderBy(s => s.SupplierName)
            };
        }
        else
        {
            query = query.OrderBy(s => s.SupplierName);
        }

        var items = await query
            .Skip((queryParams.Page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(s => new SupplierListResponse
            {
                SupplierId = s.SupplierId,
                SupplierCode = s.SupplierCode,
                SupplierName = s.SupplierName,
                City = s.City,
                Country = s.Country,
                Status = s.Status,
                UpdatedOn = s.UpdatedOn
            })
            .ToListAsync();

        return new PagedResult<SupplierListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = queryParams.Page,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<SupplierDetailResponse?> GetByIdAsync(long supplierId)
    {
        var supplier = await _context.Suppliers
            .Where(s => s.SupplierId == supplierId)
            .Select(s => new SupplierDetailResponse
            {
                SupplierId = s.SupplierId,
                SupplierCode = s.SupplierCode,
                SupplierName = s.SupplierName,
                City = s.City,
                Country = s.Country,
                Status = s.Status,
                CreatedOn = s.CreatedOn,
                CreatedBy = s.CreatedBy,
                UpdatedOn = s.UpdatedOn,
                UpdatedBy = s.UpdatedBy
            })
            .FirstOrDefaultAsync();

        return supplier;
    }

    public async Task<SupplierDetailResponse> CreateAsync(CreateSupplierRequest request, string createdBy)
    {
        var normalizedCode = request.SupplierCode.ToUpper().Trim();

        var exists = await _context.Suppliers
            .AnyAsync(s => s.SupplierCode == normalizedCode);

        if (exists)
        {
            throw new InvalidOperationException($"Supplier code '{normalizedCode}' already exists.");
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        var supplier = new Supplier
        {
            SupplierCode = normalizedCode,
            SupplierName = request.SupplierName.Trim(),
            City = request.City?.Trim(),
            Country = request.Country?.Trim(),
            Status = request.Status,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };

        await _context.Suppliers.AddAsync(supplier);
        await _context.SaveChangesAsync();

        return new SupplierDetailResponse
        {
            SupplierId = supplier.SupplierId,
            SupplierCode = supplier.SupplierCode,
            SupplierName = supplier.SupplierName,
            City = supplier.City,
            Country = supplier.Country,
            Status = supplier.Status,
            CreatedOn = supplier.CreatedOn,
            CreatedBy = supplier.CreatedBy,
            UpdatedOn = supplier.UpdatedOn,
            UpdatedBy = supplier.UpdatedBy
        };
    }

    public async Task<SupplierDetailResponse> UpdateAsync(long supplierId, UpdateSupplierRequest request, string updatedBy)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

        if (supplier == null)
        {
            throw new InvalidOperationException("Supplier not found.");
        }

        var normalizedCode = request.SupplierCode.ToUpper().Trim();

        var duplicateExists = await _context.Suppliers
            .AnyAsync(s => s.SupplierCode == normalizedCode && s.SupplierId != supplierId);

        if (duplicateExists)
        {
            throw new InvalidOperationException($"Supplier code '{normalizedCode}' already exists.");
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        supplier.SupplierCode = normalizedCode;
        supplier.SupplierName = request.SupplierName.Trim();
        supplier.City = request.City?.Trim();
        supplier.Country = request.Country?.Trim();
        supplier.Status = request.Status;
        supplier.UpdatedBy = updatedBy;
        supplier.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new SupplierDetailResponse
        {
            SupplierId = supplier.SupplierId,
            SupplierCode = supplier.SupplierCode,
            SupplierName = supplier.SupplierName,
            City = supplier.City,
            Country = supplier.Country,
            Status = supplier.Status,
            CreatedOn = supplier.CreatedOn,
            CreatedBy = supplier.CreatedBy,
            UpdatedOn = supplier.UpdatedOn,
            UpdatedBy = supplier.UpdatedBy
        };
    }

    public async Task<bool> UpdateStatusAsync(long supplierId, string status, string updatedBy)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

        if (supplier == null)
        {
            return false;
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        supplier.Status = status;
        supplier.UpdatedBy = updatedBy;
        supplier.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(long supplierId, string updatedBy)
    {
        var supplier = await _context.Suppliers
            .FirstOrDefaultAsync(s => s.SupplierId == supplierId);

        if (supplier == null)
        {
            return false;
        }

        supplier.Status = "Inactive";
        supplier.UpdatedBy = updatedBy;
        supplier.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
