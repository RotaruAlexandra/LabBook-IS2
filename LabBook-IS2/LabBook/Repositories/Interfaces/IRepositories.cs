using System.Linq.Expressions;
using LabBook.Models.Entities;

namespace LabBook.Repositories.Interfaces;

public interface IReadRepository<T> where T : class, IEntity
{
    Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
    Task<List<T>> ListAsync(Expression<Func<T, bool>>? filter = null, params Expression<Func<T, object>>[] includes);
    Task<bool> AnyAsync(Expression<Func<T, bool>> filter);
}

public interface IWriteRepository<T> where T : class, IEntity
{
    void Add(T entity);
    void Remove(T entity);
    Task SaveChangesAsync();
}
