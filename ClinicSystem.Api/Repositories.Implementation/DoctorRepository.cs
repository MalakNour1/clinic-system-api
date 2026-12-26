using ClinicSystem.Api.Contexts;
using ClinicSystem.Api.Models;
using ClinicSystem.Api.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Api.Repositories.Implementation;

public class DoctorRepository : GenericRepository<Doctor>, IDoctorRepository
{
    private readonly ClinicDbContext _context;

    public DoctorRepository(ClinicDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<IEnumerable<Doctor>> GetAllWithClinicAsync(CancellationToken ct = default)
    {
        return await _context.Doctors
            .AsNoTracking()
            .Include(d => d.Clinic)
            .ToListAsync(ct);
    }

    public async Task<Doctor?> GetByIdWithClinicAsync(int id, CancellationToken ct = default)
    {
        return await _context.Doctors
            .AsNoTracking()
            .Include(d => d.Clinic)
            .FirstOrDefaultAsync(d => d.Id == id, ct);
    }
}