namespace Domain.Abstractions.Services;

public interface IGetCountService<T>
{
    Task<int> CountAsync(T entity);
}
