namespace Domain.Abstractions.Services;

public interface ICreateService<T>
{
    Task<bool> CreateAsync(T data);
}
