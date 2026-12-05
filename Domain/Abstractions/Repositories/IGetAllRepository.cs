namespace Domain.Abstractions.Repositories;

public interface IGetAllRepository <TType> where TType : class
{
    Task<List<TType>> GetAllAsync(CancellationToken token = default);
}
