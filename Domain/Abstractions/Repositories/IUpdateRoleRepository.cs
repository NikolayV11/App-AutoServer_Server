namespace Domain.Abstractions.Repositories;

public interface IUpdateRoleRepository<T> where T : class
{
    Task<T?> UpdateAndResultAsync(T model);
    Task<bool> UpdateAsync(T model);
}
