using Microsoft.EntityFrameworkCore;
using TechnicalExamination.Domain.Base;
using TechnicalExamination.Repository.DB;

namespace TechnicalExamination.Repository.Repositories;

public abstract class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
{
    protected GenericRepository(AppDbContext dbContext)
    {
        DbContext = dbContext;
    }

    protected readonly AppDbContext DbContext;


    public virtual async Task AddAsync(T entity)
    {
        await DbContext.Set<T>().AddAsync(entity);
        await DbContext.SaveChangesAsync();
    }

    public virtual async Task SoftDeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is null)
            throw new ArgumentException($"Entity of type {typeof(T).Name} does not exist");
        entity.IsDeleted = true;
        DbContext.Set<T>().Update(entity);
        await DbContext.SaveChangesAsync();
    }

    public virtual async Task DeleteAsync(int id)
    {
        var entity = await GetByIdAsync(id);
        if (entity is null)
            throw new ArgumentException($"Entity of type {typeof(T).Name} does not exist");

        DbContext.Set<T>().Remove(entity);
        await DbContext.SaveChangesAsync();
    }

    public virtual async Task<T?> GetByIdAsync(int id)
    {
        var entity = await DbContext.Set<T>().FirstOrDefaultAsync(e => e.Id == id);
        return entity;
    }

    public virtual async Task<List<T>> GetAllAsync(int page, int pageSize)
    {
        var entities = await DbContext.Set<T>().OrderBy(e => e.Id).Skip((page - 1) * pageSize).Take(pageSize)
            .ToListAsync();
        return entities;
    }
}