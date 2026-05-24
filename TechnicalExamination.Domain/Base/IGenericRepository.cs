namespace TechnicalExamination.Domain.Base;

public interface IGenericRepository<T> where T : BaseEntity
{
    public Task AddAsync(T entity);
    public Task SoftDeleteAsync(int id);
    public Task DeleteAsync(int id);
    public Task<T?> GetByIdAsync(int id);
    public Task<List<T>> GetAllAsync(int page, int pageSize);
}