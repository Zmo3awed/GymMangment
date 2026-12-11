using AutoMapper.Execution;
using GymMangment.Contexts;
using GymMangment.Entityes;
using GymMangment.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GymMangment.Repository.Classes
{
    public class GenaricRepositry<T> : IGenaricRepositry<T> where T : BaseEntitey
    {
        protected readonly GymContext _context;


        public GenaricRepositry(GymContext context)
        {
            _context = context;
        }

        private async Task<int> SaveChangesAsync(CancellationToken ct)
        {
            try
            {
                return await _context.SaveChangesAsync(ct);
            }
            catch (DbUpdateException ex)
            {
                Console.WriteLine("Some Thing Happen Try Again");
                Console.WriteLine(ex.Message);
                return 0;
            }
        }
        public async Task<bool> AnyAsync(Expression<Func<T, bool>> predicate, CancellationToken ct)
        {
            return await _context.Set<T>().AsNoTracking().AnyAsync(predicate, ct);
        }
        public async Task<T?> FirstOrDeafultAsync(Expression<Func<T, bool>> predicate, CancellationToken ct, bool Traking = false)
        {
            if (Traking)
            {
                return await _context.Set<T>().FirstOrDefaultAsync(predicate, ct);
            }
            else
            {
                return await _context.Set<T>().AsNoTracking().FirstOrDefaultAsync(predicate, ct);
            }
        }

        public async Task<IEnumerable<T>> GetAllAsync(CancellationToken ct)
        {
            var entitys = await _context.Set<T>().AsNoTracking().ToListAsync(ct);
            return entitys;
        }
        public async Task<int> SaveCreationAsync(T entity, CancellationToken ct)
        {
            _context.Set<T>().Add(entity);
            return await SaveChangesAsync(ct);
        }
        public async Task<int> SaveEditedChangesAsync(CancellationToken ct)
        {
            return await SaveChangesAsync(ct);
        }

        // Soft Delete: مفيش Remove، بنعلّم الـ Entity إنها اتحذفت والـ Query Filter بيخفيها
        public async Task<int> DeleteAsync(T entity, CancellationToken ct)
        {
            if (_context.Entry(entity).State == EntityState.Detached)
                _context.Attach(entity);

            entity.IsDeleted = true;
            entity.UpdatedAt = DateTime.Now;
            return await SaveChangesAsync(ct);
        }

        public async Task<int> CountAsync(CancellationToken ct, Expression<Func<T, bool>> predicate = null!)
        {
            return predicate == null ? await _context.Set<T>().CountAsync(ct) : await _context.Set<T>().CountAsync(predicate, ct);
        }
    }
}