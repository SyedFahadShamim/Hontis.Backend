using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using HontisHSAC.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class ProductCategoryService : IProductCategoryService
{
    private readonly ApplicationDbContext _context;

    public ProductCategoryService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<ProductCategoryListResponse>> GetAllAsync(ProductCategoryQueryParams queryParams)
    {
        var query = _context.ProductCategories.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchTerm = queryParams.Search.ToLower();
            query = query.Where(c =>
                c.CategoryCode.ToLower().Contains(searchTerm) ||
                c.CategoryName.ToLower().Contains(searchTerm) ||
                (c.Description != null && c.Description.ToLower().Contains(searchTerm)));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
        {
            query = query.Where(c => c.Status == queryParams.Status);
        }

        var totalCount = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
        {
            query = queryParams.SortBy.ToLower() switch
            {
                "categorycode" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(c => c.CategoryCode)
                    : query.OrderBy(c => c.CategoryCode),
                "categoryname" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(c => c.CategoryName)
                    : query.OrderBy(c => c.CategoryName),
                "status" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(c => c.Status)
                    : query.OrderBy(c => c.Status),
                "updatedon" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(c => c.UpdatedOn)
                    : query.OrderBy(c => c.UpdatedOn),
                _ => query.OrderBy(c => c.SortOrder).ThenBy(c => c.CategoryName)
            };
        }
        else
        {
            query = query.OrderBy(c => c.SortOrder).ThenBy(c => c.CategoryName);
        }

        var items = await query
            .Skip((queryParams.Page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(c => new ProductCategoryListResponse
            {
                CategoryId = c.CategoryId,
                CategoryCode = c.CategoryCode,
                CategoryName = c.CategoryName,
                Status = c.Status,
                UpdatedOn = c.UpdatedOn
            })
            .ToListAsync();

        return new PagedResult<ProductCategoryListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = queryParams.Page,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<ProductCategoryDetailResponse?> GetByIdAsync(long categoryId)
    {
        var category = await _context.ProductCategories
            .Where(c => c.CategoryId == categoryId)
            .Select(c => new ProductCategoryDetailResponse
            {
                CategoryId = c.CategoryId,
                CategoryCode = c.CategoryCode,
                CategoryName = c.CategoryName,
                Description = c.Description,
                Status = c.Status,
                SortOrder = c.SortOrder,
                CreatedOn = c.CreatedOn,
                CreatedBy = c.CreatedBy,
                UpdatedOn = c.UpdatedOn,
                UpdatedBy = c.UpdatedBy
            })
            .FirstOrDefaultAsync();

        return category;
    }

    public async Task<ProductCategoryDetailResponse> CreateAsync(CreateProductCategoryRequest request, string createdBy)
    {
        var normalizedCode = request.CategoryCode.ToUpper().Trim();

        var exists = await _context.ProductCategories
            .AnyAsync(c => c.CategoryCode == normalizedCode);

        if (exists)
        {
            throw new InvalidOperationException($"Category code '{normalizedCode}' already exists.");
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        var category = new ProductCategory
        {
            CategoryCode = normalizedCode,
            CategoryName = request.CategoryName.Trim(),
            Description = request.Description?.Trim(),
            Status = request.Status,
            SortOrder = request.SortOrder,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };

        await _context.ProductCategories.AddAsync(category);
        await _context.SaveChangesAsync();

        return new ProductCategoryDetailResponse
        {
            CategoryId = category.CategoryId,
            CategoryCode = category.CategoryCode,
            CategoryName = category.CategoryName,
            Description = category.Description,
            Status = category.Status,
            SortOrder = category.SortOrder,
            CreatedOn = category.CreatedOn,
            CreatedBy = category.CreatedBy,
            UpdatedOn = category.UpdatedOn,
            UpdatedBy = category.UpdatedBy
        };
    }

    public async Task<ProductCategoryDetailResponse> UpdateAsync(long categoryId, UpdateProductCategoryRequest request, string updatedBy)
    {
        var category = await _context.ProductCategories
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

        if (category == null)
        {
            throw new InvalidOperationException("Category not found.");
        }

        var normalizedCode = request.CategoryCode.ToUpper().Trim();

        var duplicateExists = await _context.ProductCategories
            .AnyAsync(c => c.CategoryCode == normalizedCode && c.CategoryId != categoryId);

        if (duplicateExists)
        {
            throw new InvalidOperationException($"Category code '{normalizedCode}' already exists.");
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        category.CategoryCode = normalizedCode;
        category.CategoryName = request.CategoryName.Trim();
        category.Description = request.Description?.Trim();
        category.Status = request.Status;
        category.SortOrder = request.SortOrder;
        category.UpdatedBy = updatedBy;
        category.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new ProductCategoryDetailResponse
        {
            CategoryId = category.CategoryId,
            CategoryCode = category.CategoryCode,
            CategoryName = category.CategoryName,
            Description = category.Description,
            Status = category.Status,
            SortOrder = category.SortOrder,
            CreatedOn = category.CreatedOn,
            CreatedBy = category.CreatedBy,
            UpdatedOn = category.UpdatedOn,
            UpdatedBy = category.UpdatedBy
        };
    }

    public async Task<bool> UpdateStatusAsync(long categoryId, string status, string updatedBy)
    {
        var category = await _context.ProductCategories
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

        if (category == null)
        {
            return false;
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        category.Status = status;
        category.UpdatedBy = updatedBy;
        category.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(long categoryId, string updatedBy)
    {
        var category = await _context.ProductCategories
            .FirstOrDefaultAsync(c => c.CategoryId == categoryId);

        if (category == null)
        {
            return false;
        }

        category.Status = "Inactive";
        category.UpdatedBy = updatedBy;
        category.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
