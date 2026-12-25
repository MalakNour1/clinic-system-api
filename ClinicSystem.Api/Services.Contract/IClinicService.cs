using ClinicSystem.Api.DTOs.ClinicDTOs;

namespace ClinicSystem.Api.Services.Contract;

public interface IClinicService
{
    Task<IEnumerable<ClinicDto>> GetAllClinicsAsync(CancellationToken ct = default);
    Task<ClinicDto?> GetClinicByIdAsync(int id, CancellationToken ct = default);
    Task<ClinicDto>  CreateClinicAsync(CreateClinicDto dto, CancellationToken ct = default);
    Task<bool> UpdateClinicAsync(int id, UpdateClinicDto dto, CancellationToken ct = default);
    Task<bool> ChangeClinicStatusAsync(int id, UpdateClinicStatusDto dto, CancellationToken ct = default);
    Task<bool> DeleteClinicAsync(int id, CancellationToken ct = default);
}