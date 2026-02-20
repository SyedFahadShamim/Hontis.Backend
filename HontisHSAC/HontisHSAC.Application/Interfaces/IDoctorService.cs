using HontisHSAC.Application.DTOs;

namespace HontisHSAC.Application.Interfaces;

public interface IDoctorService
{
    Task<PagedResult<DoctorListResponse>> GetAllAsync(DoctorQueryParams queryParams);
    Task<DoctorDetailResponse?> GetByIdAsync(long doctorId);
    Task<DoctorDetailResponse> CreateAsync(CreateDoctorRequest request, string createdBy);
    Task<DoctorDetailResponse> UpdateAsync(long doctorId, UpdateDoctorRequest request, string updatedBy);
    Task<bool> UpdateStatusAsync(long doctorId, string status, string updatedBy);
    Task<bool> UpdateDoctorStatusCodeAsync(long doctorId, string doctorStatusCode, string updatedBy);
}
