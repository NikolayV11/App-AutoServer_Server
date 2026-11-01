namespace Domain.Abstractions.Repositories;

public interface ICreateRepository<TType> where TType : class
{
    Task<TType?> CreateAndResultAsync(TType model);
    Task<bool> CreateAsync(TType model);
}
