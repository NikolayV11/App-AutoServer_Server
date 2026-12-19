namespace Domain.Abstractions.Services;

public interface IGetTypeNoPagetService<TType, TValue> where TType : class
{
    Task<TType> GetAsync(TValue value, CancellationToken token);
}
