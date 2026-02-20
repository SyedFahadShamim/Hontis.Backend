using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using HontisHSAC.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class ManufacturerService : IManufacturerService
{
    private readonly ApplicationDbContext _context;

    public ManufacturerService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ManufacturerListResponse>> GetAllAsync(ProductCategoryQueryParams queryParams)
    {
        var query = _context.Manufacturers.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchTerm = queryParams.Search.ToLower();
            query = query.Where(m =>
                m.ManufacturerCode.ToLower().Contains(searchTerm) ||
                m.ManufacturerName.ToLower().Contains(searchTerm) ||
                (m.Country != null && m.Country.ToLower().Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
        {
            query = query.Where(m => m.Status == queryParams.Status);
        }

        var totalCount = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
        {
            query = queryParams.SortBy.ToLower() switch
            {
                "manufacturercode" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(m => m.ManufacturerCode)
                    : query.OrderBy(m => m.ManufacturerCode),
                "manufacturername" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(m => m.ManufacturerName)
                    : query.OrderBy(m => m.ManufacturerName),
                "country" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(m => m.Country)
                    : query.OrderBy(m => m.Country),
                "status" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(m => m.Status)
                    : query.OrderBy(m => m.Status),
                "updatedon" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(m => m.UpdatedOn)
                    : query.OrderBy(m => m.UpdatedOn),
                _ => query.OrderBy(m => m.ManufacturerName)
            };
        }
        else
        {
            query = query.OrderBy(m => m.ManufacturerName);
        }

        var items = await query
            .Skip((queryParams.Page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(m => new ManufacturerListResponse
            {
                ManufacturerId = m.ManufacturerId,
                ManufacturerCode = m.ManufacturerCode,
                ManufacturerName = m.ManufacturerName,
                Country = m.Country,
                Status = m.Status,
                UpdatedOn = m.UpdatedOn
            })
            .ToListAsync();

        return new PagedResult<ManufacturerListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = queryParams.Page,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<ManufacturerDetailResponse?> GetByIdAsync(long manufacturerId)
    {
        var manufacturer = await _context.Manufacturers
            .Where(m => m.ManufacturerId == manufacturerId)
            .Select(m => new ManufacturerDetailResponse
            {
                ManufacturerId = m.ManufacturerId,
                ManufacturerCode = m.ManufacturerCode,
                ManufacturerName = m.ManufacturerName,
                Country = m.Country,
                Status = m.Status,
                CreatedOn = m.CreatedOn,
                CreatedBy = m.CreatedBy,
                UpdatedOn = m.UpdatedOn,
                UpdatedBy = m.UpdatedBy
            })
            .FirstOrDefaultAsync();

        return manufacturer;
    }

    public async Task<ManufacturerDetailResponse> CreateAsync(CreateManufacturerRequest request, string createdBy)
    {
        var normalizedCode = request.ManufacturerCode.ToUpper().Trim();

        var exists = await _context.Manufacturers
            .AnyAsync(m => m.ManufacturerCode == normalizedCode);

        if (exists)
        {
            throw new InvalidOperationException($"Manufacturer code '{normalizedCode}' already exists.");
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        var manufacturer = new Manufacturer
        {
            ManufacturerCode = normalizedCode,
            ManufacturerName = request.ManufacturerName.Trim(),
            Country = request.Country?.Trim(),
            Status = request.Status,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };

        await _context.Manufacturers.AddAsync(manufacturer);
        await _context.SaveChangesAsync();

        return new ManufacturerDetailResponse
        {
            ManufacturerId = manufacturer.ManufacturerId,
            ManufacturerCode = manufacturer.ManufacturerCode,
            ManufacturerName = manufacturer.ManufacturerName,
            Country = manufacturer.Country,
            Status = manufacturer.Status,
            CreatedOn = manufacturer.CreatedOn,
            CreatedBy = manufacturer.CreatedBy,
            UpdatedOn = manufacturer.UpdatedOn,
            UpdatedBy = manufacturer.UpdatedBy
        };
    }

    public async Task<ManufacturerDetailResponse> UpdateAsync(long manufacturerId, UpdateManufacturerRequest request, string updatedBy)
    {
        var manufacturer = await _context.Manufacturers
            .FirstOrDefaultAsync(m => m.ManufacturerId == manufacturerId);

        if (manufacturer == null)
        {
            throw new InvalidOperationException("Manufacturer not found.");
        }

        var normalizedCode = request.ManufacturerCode.ToUpper().Trim();

        var duplicateExists = await _context.Manufacturers
            .AnyAsync(m => m.ManufacturerCode == normalizedCode && m.ManufacturerId != manufacturerId);

        if (duplicateExists)
        {
            throw new InvalidOperationException($"Manufacturer code '{normalizedCode}' already exists.");
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        manufacturer.ManufacturerCode = normalizedCode;
        manufacturer.ManufacturerName = request.ManufacturerName.Trim();
        manufacturer.Country = request.Country?.Trim();
        manufacturer.Status = request.Status;
        manufacturer.UpdatedBy = updatedBy;
        manufacturer.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ManufacturerDetailResponse
        {
            ManufacturerId = manufacturer.ManufacturerId,
            ManufacturerCode = manufacturer.ManufacturerCode,
            ManufacturerName = manufacturer.ManufacturerName,
            Country = manufacturer.Country,
            Status = manufacturer.Status,
            CreatedOn = manufacturer.CreatedOn,
            CreatedBy = manufacturer.CreatedBy,
            UpdatedOn = manufacturer.UpdatedOn,
            UpdatedBy = manufacturer.UpdatedBy
        };
    }

    public async Task<bool> UpdateStatusAsync(long manufacturerId, string status, string updatedBy)
    {
        var manufacturer = await _context.Manufacturers
            .FirstOrDefaultAsync(m => m.ManufacturerId == manufacturerId);

        if (manufacturer == null)
        {
            return false;
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        manufacturer.Status = status;
        manufacturer.UpdatedBy = updatedBy;
        manufacturer.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(long manufacturerId, string updatedBy)
    {
        var manufacturer = await _context.Manufacturers
            .FirstOrDefaultAsync(m => m.ManufacturerId == manufacturerId);

        if (manufacturer == null)
        {
            return false;
        }

        manufacturer.Status = "Inactive";
        manufacturer.UpdatedBy = updatedBy;
        manufacturer.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
