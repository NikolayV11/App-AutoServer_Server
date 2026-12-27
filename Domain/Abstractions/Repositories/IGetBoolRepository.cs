namespace Domain.Abstractions.Repositories;

public interface IGetBoolRepository<TType> where TType : class
{
    Task<bool> ExistsAsync(TType data);
}
