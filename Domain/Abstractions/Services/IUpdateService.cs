namespace Domain.Abstractions.Services;

public interface IUpdateService<TType, TId> where TType : class
{
    Task<TType?> UpdateAndResultAsync(TType data ,TId id);
    Task<bool> UpdateAsync(TType data ,TId id);
}
