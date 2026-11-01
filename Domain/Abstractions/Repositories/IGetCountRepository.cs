namespace Domain.Abstractions.Repositories;

public interface IGetCountRepository<T>
{
    Task<int> GetCountAsync(T date);
}
