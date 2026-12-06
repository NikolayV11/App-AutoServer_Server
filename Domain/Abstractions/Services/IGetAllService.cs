namespace Domain.Abstractions.Services;

public interface IGetAllService<TType> where TType : class
{
    Task<List<TType>> GetAllAsync(CancellationToken token = default);
}
