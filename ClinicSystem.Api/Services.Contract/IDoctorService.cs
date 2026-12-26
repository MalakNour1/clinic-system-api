using ClinicSystem.Api.DTOs.DoctorDTOs;

namespace ClinicSystem.Api.Services.Contract;

public interface IDoctorService
{
    Task<IEnumerable<DoctorDto>> GetAllDoctorsAsync(CancellationToken ct = default);
    Task<DoctorDto?> GetDoctorByIdAsync(int id, CancellationToken ct = default);
    Task<DoctorDto>  CreateDoctorAsync(CreateDoctorDto dto, CancellationToken ct = default);
    Task<bool> UpdateDoctorAsync(int id, UpdateDoctorDto dto, CancellationToken ct = default);
    Task<bool> DeleteDoctorAsync(int id, CancellationToken ct = default);
}