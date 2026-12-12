namespace Domain.Abstractions.Services;

public interface IGetListNamePagetService<TType> where TType : class
{
    Task<TType> GetListNamePagetAsync(string name, int size, int page, CancellationToken token);
}
