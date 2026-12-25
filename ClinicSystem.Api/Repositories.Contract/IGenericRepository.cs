using System.Linq.Expressions;
using ClinicSystem.Api.Models;

namespace ClinicSystem.Api.Repositories.Contract;

// Who will use it, decides the table 
public interface IGenericRepository<TEntity>  where TEntity : BaseEntity
{
    Task<IEnumerable<TEntity>> GetAllAsync(CancellationToken ct = default);
    Task<TEntity?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> AddAsync(TEntity entity, CancellationToken ct = default);
    Task<int> UpdateAsync(CancellationToken ct = default); // Connected Scenario ( 1 DbContext object) , No need to pass the entity.
    Task<int> DeleteAsync(TEntity entity, CancellationToken ct = default);
    Task<bool> AnyAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default);
    // Get first item that matches an expression
    Task<TEntity?> FirstOrDefaultAsync(Expression<Func<TEntity, bool>> predicate, bool tracking = false ,CancellationToken ct = default);
}