using HontisHSAC.Application.DTOs;
using HontisHSAC.Application.Interfaces;
using HontisHSAC.Core.Data;
using HontisHSAC.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace HontisHSAC.Application.Services;

public class DoctorService : IDoctorService
{
    private readonly ApplicationDbContext _context;

    public DoctorService(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<PagedResult<DoctorListResponse>> GetAllAsync(DoctorQueryParams queryParams)
    {
        var query = _context.Doctors
            .Include(d => d.Speciality)
            .Include(d => d.DoctorStatus)
            .Include(d => d.PrimaryCity)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(queryParams.Search))
        {
            var searchTerm = queryParams.Search.ToLower();
            query = query.Where(d =>
                d.DoctorCode.ToLower().Contains(searchTerm) ||
                d.DoctorName.ToLower().Contains(searchTerm));
        }

        if (!string.IsNullOrWhiteSpace(queryParams.SpecialityCode))
            query = query.Where(d => d.SpecialityCode == queryParams.SpecialityCode);

        if (!string.IsNullOrWhiteSpace(queryParams.DoctorStatusCode))
            query = query.Where(d => d.DoctorStatusCode == queryParams.DoctorStatusCode);

        if (!string.IsNullOrWhiteSpace(queryParams.CityCode))
            query = query.Where(d => d.PrimaryCityCode == queryParams.CityCode);

        if (!string.IsNullOrWhiteSpace(queryParams.Status))
            query = query.Where(d => d.Status == queryParams.Status);

        var totalCount = await query.CountAsync();

        if (!string.IsNullOrWhiteSpace(queryParams.SortBy))
        {
            query = queryParams.SortBy.ToLower() switch
            {
                "doctorcode" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.DoctorCode) : query.OrderBy(d => d.DoctorCode),
                "doctorname" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.DoctorName) : query.OrderBy(d => d.DoctorName),
                "speciality" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.Speciality != null ? d.Speciality.SpecialityName : string.Empty)
                    : query.OrderBy(d => d.Speciality != null ? d.Speciality.SpecialityName : string.Empty),
                "doctorstatus" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.DoctorStatus != null ? d.DoctorStatus.DoctorStatusName : string.Empty)
                    : query.OrderBy(d => d.DoctorStatus != null ? d.DoctorStatus.DoctorStatusName : string.Empty),
                "updatedon" => queryParams.SortDir.ToLower() == "desc"
                    ? query.OrderByDescending(d => d.UpdatedOn) : query.OrderBy(d => d.UpdatedOn),
                _ => query.OrderByDescending(d => d.CreatedOn)
            };
        }
        else
        {
            query = query.OrderByDescending(d => d.CreatedOn);
        }

        var items = await query
            .Skip((queryParams.Page - 1) * queryParams.PageSize)
            .Take(queryParams.PageSize)
            .Select(d => new DoctorListResponse
            {
                DoctorId = d.DoctorId,
                DoctorCode = d.DoctorCode,
                DoctorName = d.DoctorName,
                SpecialityCode = d.SpecialityCode,
                SpecialityName = d.Speciality != null ? d.Speciality.SpecialityName : null,
                DoctorStatusCode = d.DoctorStatusCode,
                DoctorStatusName = d.DoctorStatus != null ? d.DoctorStatus.DoctorStatusName : null,
                PrimaryCityCode = d.PrimaryCityCode,
                PrimaryCityName = d.PrimaryCity != null ? d.PrimaryCity.CityName : null,
                Phone = d.Phone,
                Status = d.Status,
                UpdatedOn = d.UpdatedOn
            })
            .ToListAsync();

        return new PagedResult<DoctorListResponse>
        {
            Items = items,
            TotalCount = totalCount,
            Page = queryParams.Page,
            PageSize = queryParams.PageSize
        };
    }

    public async Task<DoctorDetailResponse?> GetByIdAsync(long doctorId)
    {
        return await _context.Doctors
            .Include(d => d.Speciality)
            .Include(d => d.DoctorStatus)
            .Include(d => d.PrimaryCity)
            .Where(d => d.DoctorId == doctorId)
            .Select(d => new DoctorDetailResponse
            {
                DoctorId = d.DoctorId,
                DoctorCode = d.DoctorCode,
                DoctorName = d.DoctorName,
                SpecialityCode = d.SpecialityCode,
                SpecialityName = d.Speciality != null ? d.Speciality.SpecialityName : null,
                DoctorStatusCode = d.DoctorStatusCode,
                DoctorStatusName = d.DoctorStatus != null ? d.DoctorStatus.DoctorStatusName : null,
                PrimaryCityCode = d.PrimaryCityCode,
                PrimaryCityName = d.PrimaryCity != null ? d.PrimaryCity.CityName : null,
                Phone = d.Phone,
                Email = d.Email,
                OnboardedOn = d.OnboardedOn,
                FirstContactBy = d.FirstContactBy,
                Notes = d.Notes,
                Status = d.Status,
                CreatedOn = d.CreatedOn,
                CreatedBy = d.CreatedBy,
                UpdatedOn = d.UpdatedOn,
                UpdatedBy = d.UpdatedBy
            })
            .FirstOrDefaultAsync();
    }

    public async Task<DoctorDetailResponse> CreateAsync(CreateDoctorRequest request, string createdBy)
    {
        var normalizedCode = request.DoctorCode.ToUpper().Trim();

        if (string.IsNullOrWhiteSpace(normalizedCode))
            throw new InvalidOperationException("Doctor code is required.");

        if (normalizedCode.Length > 50)
            throw new InvalidOperationException("Doctor code must be 50 characters or fewer.");

        if (string.IsNullOrWhiteSpace(request.DoctorName))
            throw new InvalidOperationException("Doctor name is required.");

        if (request.DoctorName.Trim().Length > 200)
            throw new InvalidOperationException("Doctor name must be 200 characters or fewer.");

        var codeExists = await _context.Doctors
            .AnyAsync(d => d.DoctorCode == normalizedCode);
        if (codeExists)
            throw new InvalidOperationException($"Doctor code '{normalizedCode}' already exists.");

        if (string.IsNullOrWhiteSpace(request.SpecialityCode))
            throw new InvalidOperationException("Speciality is required.");

        var speciality = await _context.Specialities
            .FirstOrDefaultAsync(s => s.SpecialityCode == request.SpecialityCode);
        if (speciality == null)
            throw new InvalidOperationException($"Speciality '{request.SpecialityCode}' not found.");
        if (speciality.Status != "Active")
            throw new InvalidOperationException($"Speciality '{request.SpecialityCode}' is not active.");

        if (string.IsNullOrWhiteSpace(request.DoctorStatusCode))
            throw new InvalidOperationException("Doctor status is required.");

        var doctorStatus = await _context.DoctorStatuses
            .FirstOrDefaultAsync(s => s.DoctorStatusCode == request.DoctorStatusCode);
        if (doctorStatus == null)
            throw new InvalidOperationException($"Doctor status '{request.DoctorStatusCode}' not found.");
        if (doctorStatus.Status != "Active")
            throw new InvalidOperationException($"Doctor status '{request.DoctorStatusCode}' is not active.");

        if (!string.IsNullOrWhiteSpace(request.PrimaryCityCode))
        {
            var city = await _context.GeoCities
                .FirstOrDefaultAsync(c => c.CityCode == request.PrimaryCityCode);
            if (city == null)
                throw new InvalidOperationException($"City '{request.PrimaryCityCode}' not found.");
            if (city.Status != "Active")
                throw new InvalidOperationException($"City '{request.PrimaryCityCode}' is not active.");
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(request.Email))
                throw new InvalidOperationException("Email format is invalid.");
            if (request.Email.Length > 200)
                throw new InvalidOperationException("Email must be 200 characters or fewer.");
        }

        if (!string.IsNullOrWhiteSpace(request.Phone) && request.Phone.Length > 50)
            throw new InvalidOperationException("Phone must be 50 characters or fewer.");

        if (!string.IsNullOrWhiteSpace(request.FirstContactBy) && request.FirstContactBy.Length > 100)
            throw new InvalidOperationException("First contact by must be 100 characters or fewer.");

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");

        var doctor = new DoctorMaster
        {
            DoctorCode = normalizedCode,
            DoctorName = request.DoctorName.Trim(),
            SpecialityCode = request.SpecialityCode,
            DoctorStatusCode = request.DoctorStatusCode,
            PrimaryCityCode = string.IsNullOrWhiteSpace(request.PrimaryCityCode) ? null : request.PrimaryCityCode,
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim(),
            OnboardedOn = request.OnboardedOn,
            FirstContactBy = string.IsNullOrWhiteSpace(request.FirstContactBy) ? null : request.FirstContactBy.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim(),
            Status = request.Status,
            CreatedBy = createdBy,
            CreatedOn = DateTime.UtcNow
        };

        await _context.Doctors.AddAsync(doctor);
        await _context.SaveChangesAsync();

        return (await GetByIdAsync(doctor.DoctorId))!;
    }

    public async Task<DoctorDetailResponse> UpdateAsync(long doctorId, UpdateDoctorRequest request, string updatedBy)
    {
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        if (doctor == null)
            throw new InvalidOperationException("Doctor not found.");

        var normalizedCode = request.DoctorCode.ToUpper().Trim();

        if (string.IsNullOrWhiteSpace(normalizedCode))
            throw new InvalidOperationException("Doctor code is required.");

        if (normalizedCode.Length > 50)
            throw new InvalidOperationException("Doctor code must be 50 characters or fewer.");

        if (string.IsNullOrWhiteSpace(request.DoctorName))
            throw new InvalidOperationException("Doctor name is required.");

        if (request.DoctorName.Trim().Length > 200)
            throw new InvalidOperationException("Doctor name must be 200 characters or fewer.");

        var codeExists = await _context.Doctors
            .AnyAsync(d => d.DoctorCode == normalizedCode && d.DoctorId != doctorId);
        if (codeExists)
            throw new InvalidOperationException($"Doctor code '{normalizedCode}' already exists.");

        if (string.IsNullOrWhiteSpace(request.SpecialityCode))
            throw new InvalidOperationException("Speciality is required.");

        var speciality = await _context.Specialities
            .FirstOrDefaultAsync(s => s.SpecialityCode == request.SpecialityCode);
        if (speciality == null)
            throw new InvalidOperationException($"Speciality '{request.SpecialityCode}' not found.");
        if (speciality.Status != "Active")
            throw new InvalidOperationException($"Speciality '{request.SpecialityCode}' is not active.");

        if (string.IsNullOrWhiteSpace(request.DoctorStatusCode))
            throw new InvalidOperationException("Doctor status is required.");

        var doctorStatus = await _context.DoctorStatuses
            .FirstOrDefaultAsync(s => s.DoctorStatusCode == request.DoctorStatusCode);
        if (doctorStatus == null)
            throw new InvalidOperationException($"Doctor status '{request.DoctorStatusCode}' not found.");
        if (doctorStatus.Status != "Active")
            throw new InvalidOperationException($"Doctor status '{request.DoctorStatusCode}' is not active.");

        if (!string.IsNullOrWhiteSpace(request.PrimaryCityCode))
        {
            var city = await _context.GeoCities
                .FirstOrDefaultAsync(c => c.CityCode == request.PrimaryCityCode);
            if (city == null)
                throw new InvalidOperationException($"City '{request.PrimaryCityCode}' not found.");
            if (city.Status != "Active")
                throw new InvalidOperationException($"City '{request.PrimaryCityCode}' is not active.");
        }

        if (!string.IsNullOrWhiteSpace(request.Email))
        {
            var emailRegex = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$");
            if (!emailRegex.IsMatch(request.Email))
                throw new InvalidOperationException("Email format is invalid.");
            if (request.Email.Length > 200)
                throw new InvalidOperationException("Email must be 200 characters or fewer.");
        }

        if (!string.IsNullOrWhiteSpace(request.Phone) && request.Phone.Length > 50)
            throw new InvalidOperationException("Phone must be 50 characters or fewer.");

        if (!string.IsNullOrWhiteSpace(request.FirstContactBy) && request.FirstContactBy.Length > 100)
            throw new InvalidOperationException("First contact by must be 100 characters or fewer.");

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(request.Status))
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");

        doctor.DoctorCode = normalizedCode;
        doctor.DoctorName = request.DoctorName.Trim();
        doctor.SpecialityCode = request.SpecialityCode;
        doctor.DoctorStatusCode = request.DoctorStatusCode;
        doctor.PrimaryCityCode = string.IsNullOrWhiteSpace(request.PrimaryCityCode) ? null : request.PrimaryCityCode;
        doctor.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        doctor.Email = string.IsNullOrWhiteSpace(request.Email) ? null : request.Email.Trim();
        doctor.OnboardedOn = request.OnboardedOn;
        doctor.FirstContactBy = string.IsNullOrWhiteSpace(request.FirstContactBy) ? null : request.FirstContactBy.Trim();
        doctor.Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes.Trim();
        doctor.Status = request.Status;
        doctor.UpdatedBy = updatedBy;
        doctor.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return (await GetByIdAsync(doctorId))!;
    }

    public async Task<bool> UpdateStatusAsync(long doctorId, string status, string updatedBy)
    {
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        if (doctor == null)
            return false;

        var validStatuses = new[] { "Active", "Inactive" };
        if (!validStatuses.Contains(status))
            throw new InvalidOperationException("Status must be either 'Active' or 'Inactive'.");

        doctor.Status = status;
        doctor.UpdatedBy = updatedBy;
        doctor.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateDoctorStatusCodeAsync(long doctorId, string doctorStatusCode, string updatedBy)
    {
        var doctor = await _context.Doctors.FirstOrDefaultAsync(d => d.DoctorId == doctorId);
        if (doctor == null)
            return false;

        var doctorStatus = await _context.DoctorStatuses
            .FirstOrDefaultAsync(s => s.DoctorStatusCode == doctorStatusCode);
        if (doctorStatus == null)
            throw new InvalidOperationException($"Doctor status '{doctorStatusCode}' not found.");
        if (doctorStatus.Status != "Active")
            throw new InvalidOperationException($"Doctor status '{doctorStatusCode}' is not active.");

        doctor.DoctorStatusCode = doctorStatusCode;
        doctor.UpdatedBy = updatedBy;
        doctor.UpdatedOn = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }
}
