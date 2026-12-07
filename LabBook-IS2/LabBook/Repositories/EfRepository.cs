using System.Linq.Expressions;
using LabBook.Data;
using LabBook.Models.Entities;
using LabBook.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace LabBook.Repositories;

public class EfRepository<T>(LabBookDbContext db) : IReadRepository<T>, IWriteRepository<T> where T : class, IEntity
{
    private static IQueryable<T> WithIncludes(IQueryable<T> q, Expression<Func<T, object>>[] includes) =>
        includes.Aggregate(q, (cur, inc) => cur.Include(inc));

    public Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes) =>
        WithIncludes(db.Set<T>(), includes).FirstOrDefaultAsync(e => e.Id == id);

    public async Task<List<T>> ListAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes)
    {
        var q = WithIncludes(db.Set<T>().AsNoTracking(), includes);
        if (filter is not null) q = q.Where(filter);
        return await q.ToListAsync();
    }

    public Task<bool> AnyAsync(Expression<Func<T, bool>> filter) => db.Set<T>().AnyAsync(filter);

    public void Add(T entity) => db.Set<T>().Add(entity);
    public void Remove(T entity) => db.Set<T>().Remove(entity);
    public Task SaveChangesAsync() => db.SaveChangesAsync();
}
