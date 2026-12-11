using GymMangment.Entityes;
using System.Linq.Expressions;

namespace GymMangment.Repository.Interfaces
{
    public interface IGenaricRepositry<T> where T : BaseEntitey
    {
        Task<IEnumerable<T>> GetAllAsync(CancellationToken ct);
        Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct);
        Task<int> SaveCreationAsync(T entity, CancellationToken ct);
        Task<T?> FirstOrDeafultAsync(Expression<Func<T, bool>> predicate, CancellationToken ct, bool Traking = false);
        Task<int> SaveEditedChangesAsync(CancellationToken ct);
        Task<int> DeleteAsync(T entity, CancellationToken ct);
        Task<int> CountAsync (CancellationToken ct, Expression<Func<T, bool>> predicate = null);
    }
}
