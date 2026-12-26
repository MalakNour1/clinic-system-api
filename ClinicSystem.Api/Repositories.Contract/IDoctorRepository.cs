using ClinicSystem.Api.Models;

namespace ClinicSystem.Api.Repositories.Contract;

public interface IDoctorRepository : IGenericRepository<Doctor>
{
    Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default);
    Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default);
}