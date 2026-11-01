namespace Domain.Abstractions.Repositories;

public interface IDeleteRepository<TEntity> where TEntity : class
{
    Task<bool> DeleteAsync(Guid id);
}