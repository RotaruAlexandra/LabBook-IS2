using System.Linq.Expressions;
using LabBook.Helpers;
using LabBook.Models.Entities;
using LabBook.Repositories.Interfaces;
using LabBook.Services.Interfaces;

namespace LabBook.Services;

/// <summary>Scheletul comun CRUD; fiecare serviciu adaugă doar maparea și regulile proprii.</summary>
public abstract class CrudService<TEntity, TDto>(IReadRepository<TEntity> read, IWriteRepository<TEntity> write)
    : IQueryService<TDto>, ICommandService<TDto>
    where TEntity : class, IEntity, new()
    where TDto : class
{
    protected IReadRepository<TEntity> Read => read;
    protected IWriteRepository<TEntity> Write => write;

    protected virtual Expression<Func<TEntity, object>>[] Includes => [];
    protected abstract TDto ToDto(TEntity entity);
    protected abstract void Apply(TDto dto, TEntity entity);
    /// <param name="id">0 la creare</param>
    protected virtual Task<List<string>> ValidateAsync(TDto dto, int id) => Task.FromResult(new List<string>());
    protected virtual Task<string?> DeleteBlockerAsync(int id) => Task.FromResult<string?>(null);

    public async Task<IReadOnlyList<TDto>> ListAsync() =>
        (await read.ListAsync(null, Includes)).Select(ToDto).ToList();

    public async Task<TDto?> GetAsync(int id)
    {
        var e = await read.GetByIdAsync(id, Includes);
        return e is null ? null : ToDto(e);
    }

    public async Task<Result> CreateAsync(TDto dto)
    {
        var errors = await ValidateAsync(dto, 0);
        if (errors.Count > 0) return Result.Fail(errors);
        var e = new TEntity();
        Apply(dto, e);
        write.Add(e);
        await write.SaveChangesAsync();
        return Result.Success;
    }

    public async Task<Result> UpdateAsync(int id, TDto dto)
    {
        var e = await read.GetByIdAsync(id);
        if (e is null) return Result.Fail("Înregistrarea nu există.");
        var errors = await ValidateAsync(dto, id);
        if (errors.Count > 0) return Result.Fail(errors);
        Apply(dto, e);
        await write.SaveChangesAsync();
        return Result.Success;
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var e = await read.GetByIdAsync(id);
        if (e is null) return Result.Fail("Înregistrarea nu există.");
        var blocker = await DeleteBlockerAsync(id);
        if (blocker is not null) return Result.Fail(blocker);
        write.Remove(e);
        await write.SaveChangesAsync();
        return Result.Success;
    }
}
