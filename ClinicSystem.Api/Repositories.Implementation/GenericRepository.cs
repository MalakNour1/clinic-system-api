using System.Linq.Expressions;
using ClinicSystem.Api.Contexts;
using ClinicSystem.Api.Models;
using ClinicSystem.Api.Repositories.Contract;
using Microsoft.EntityFrameworkCore;

namespace ClinicSystem.Api.Repositories.Implementation;

public class GenericRepository<TEntity> : IGenericRepository<TEntity> where TEntity : BaseEntity
{
    protected readonly ClinicDbContext _dbContext; // protected to be able to be inherited
    private readonly DbSet<TEntity> _Set; // represents the table of TEntity
    // Ask CLR for dbcontext obj
    public GenericRepository(ClinicDbContext dbcontext)
    {
        _dbContext = dbcontext;
        _Set = _dbContext.Set<TEntity>();
    }
    
    public async Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default)
    => await _Set.AsNoTracking().ToListAsync(ct);

    public async Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default)
    => await _Set.FindAsync([id], ct); // Searches first in RAM 

    public async Task<int> AddAsync(TEntity entity, CancellationToken ct = default)
    {
        _Set.Add(entity);
        return await SaveChangesAsync(ct);
    }
    
    public async Task<int> UpdateAsync(CancellationToken ct = default)
    => await SaveChangesAsync(ct);

    public async Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default)
    {
        _Set.Remove(entity);
        return await SaveChangesAsync(ct);
    }

    public async Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default)
    => await _Set.AnyAsync(predicate, ct);

    public async Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false, CancellationToken ct = default)
    => tracking ? await _Set.FirstOrDefaultAsync(predicate, ct) : await _Set.AsNoTracking().FirstOrDefaultAsync(predicate, ct);
    private async Task<int> SaveChangesAsync(CancellationToken ct)
    {
        try
        {
            return await _dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex)
        {
            Console.WriteLine(ex);
            return 0;
        }
    }
}