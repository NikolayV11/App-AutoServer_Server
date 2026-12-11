namespace Domain.Abstractions.Repositories;

public interface IGetByListRepository<TType, TValue> where TType : class
{
    Task<List<TType>> GetByListAsync(TValue value, CancellationToken token);
}
