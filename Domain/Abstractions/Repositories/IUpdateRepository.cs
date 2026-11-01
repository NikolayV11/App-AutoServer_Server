namespace Domain.Abstractions.Repositories;

public interface IUpdateRepository<TType> where TType : class
{
    Task<TType?> UpdateAndResultAsync(TType model);
    Task<bool> UpdateAsync(TType model);
}
