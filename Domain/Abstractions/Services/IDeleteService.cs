namespace Domain.Abstractions.Services;

public interface IDeleteService<TId>
{
    Task<bool> DeleteAsync(TId id);
}
