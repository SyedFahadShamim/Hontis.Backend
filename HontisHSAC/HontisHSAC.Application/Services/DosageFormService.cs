using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using HontisHSAC.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace HontisHSAC.Application.Services;

public class DosageFormService : IDosageFormService
{
    private readonly ApplicationDbContext _context;

    public DosageFormService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<DosageFormListResponse>> GetAllAsync(ProductCategoryQueryParams queryParams)
    {
        var query = _context.DosageForms.AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchTerm = queryParams.Search.ToLower();
            query = query.Where(d =>
                d.DosageFormCode.ToLower().Contains(searchTerm) ||
                d.DosageFormName.ToLower().Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
        {
            query = query.Where(d => d.Status == queryParams.Status);
        }

        var totalCount = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
        {
            query = queryParams.SortBy.ToLower() switch
            {
                "dosageformcode" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.DosageFormCode)
                    : query.OrderBy(d => d.DosageFormCode),
                "dosageformname" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.DosageFormName)
                    : query.OrderBy(d => d.DosageFormName),
                "status" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.Status)
                    : query.OrderBy(d => d.Status),
                "updatedon" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.UpdatedOn)
                    : query.OrderBy(d => d.UpdatedOn),
                _ => query.OrderBy(d => d.DosageFormName)
            };
        }
        else
        {
            query = query.OrderBy(d => d.DosageFormName);
        }

        var items = await query
            .Skip((queryParams.Page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(d => new DosageFormListResponse
            {
                DosageFormId = d.DosageFormId,
                DosageFormCode = d.DosageFormCode,
                DosageFormName = d.DosageFormName,
                Status = d.Status,
                UpdatedOn = d.UpdatedOn
            })
            .ToListAsync();

        return new PagedResult<DosageFormListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = queryParams.Page,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<DosageFormDetailResponse?> GetByIdAsync(long dosageFormId)
    {
        var dosageForm = await _context.DosageForms
            .Where(d => d.DosageFormId == dosageFormId)
            .Select(d => new DosageFormDetailResponse
            {
                DosageFormId = d.DosageFormId,
                DosageFormCode = d.DosageFormCode,
                DosageFormName = d.DosageFormName,
                Status = d.Status,
                CreatedOn = d.CreatedOn,
                CreatedBy = d.CreatedBy,
                UpdatedOn = d.UpdatedOn,
                UpdatedBy = d.UpdatedBy
            })
            .FirstOrDefaultAsync();

        return dosageForm;
    }

    public async Task<DosageFormDetailResponse> CreateAsync(CreateDosageFormRequest request, string createdBy)
    {
        var normalizedCode = request.DosageFormCode.ToUpper().Trim();

        var exists = await _context.DosageForms
            .AnyAsync(d => d.DosageFormCode == normalizedCode);

        if (exists)
        {
            throw new InvalidOperationException($"Dosage form code '{normalizedCode}' already exists.");
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        var dosageForm = new DosageForm
        {
            DosageFormCode = normalizedCode,
            DosageFormName = request.DosageFormName.Trim(),
            Status = request.Status,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };

        await _context.DosageForms.AddAsync(dosageForm);
        await _context.SaveChangesAsync();

        return new DosageFormDetailResponse
        {
            DosageFormId = dosageForm.DosageFormId,
            DosageFormCode = dosageForm.DosageFormCode,
            DosageFormName = dosageForm.DosageFormName,
            Status = dosageForm.Status,
            CreatedOn = dosageForm.CreatedOn,
            CreatedBy = dosageForm.CreatedBy,
            UpdatedOn = dosageForm.UpdatedOn,
            UpdatedBy = dosageForm.UpdatedBy
        };
    }

    public async Task<DosageFormDetailResponse> UpdateAsync(long dosageFormId, UpdateDosageFormRequest request, string updatedBy)
    {
        var dosageForm = await _context.DosageForms
            .FirstOrDefaultAsync(d => d.DosageFormId == dosageFormId);

        if (dosageForm == null)
        {
            throw new InvalidOperationException("Dosage form not found.");
        }

        var normalizedCode = request.DosageFormCode.ToUpper().Trim();

        var duplicateExists = await _context.DosageForms
            .AnyAsync(d => d.DosageFormCode == normalizedCode && d.DosageFormId != dosageFormId);

        if (duplicateExists)
        {
            throw new InvalidOperationException($"Dosage form code '{normalizedCode}' already exists.");
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        dosageForm.DosageFormCode = normalizedCode;
        dosageForm.DosageFormName = request.DosageFormName.Trim();
        dosageForm.Status = request.Status;
        dosageForm.UpdatedBy = updatedBy;
        dosageForm.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return new DosageFormDetailResponse
        {
            DosageFormId = dosageForm.DosageFormId,
            DosageFormCode = dosageForm.DosageFormCode,
            DosageFormName = dosageForm.DosageFormName,
            Status = dosageForm.Status,
            CreatedOn = dosageForm.CreatedOn,
            CreatedBy = dosageForm.CreatedBy,
            UpdatedOn = dosageForm.UpdatedOn,
            UpdatedBy = dosageForm.UpdatedBy
        };
    }

    public async Task<bool> UpdateStatusAsync(long dosageFormId, string status, string updatedBy)
    {
        var dosageForm = await _context.DosageForms
            .FirstOrDefaultAsync(d => d.DosageFormId == dosageFormId);

        if (dosageForm == null)
        {
            return false;
        }

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(status))
        {
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");
        }

        dosageForm.Status = status;
        dosageForm.UpdatedBy = updatedBy;
        dosageForm.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<bool> DeleteAsync(long dosageFormId, string updatedBy)
    {
        var dosageForm = await _context.DosageForms
            .FirstOrDefaultAsync(d => d.DosageFormId == dosageFormId);

        if (dosageForm == null)
        {
            return false;
        }

        dosageForm.Status = "Inactive";
        dosageForm.UpdatedBy = updatedBy;
        dosageForm.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return true;
    }
}
