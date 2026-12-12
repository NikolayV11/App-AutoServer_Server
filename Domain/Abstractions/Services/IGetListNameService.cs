namespace Domain.Abstractions.Services;

public interface IGetListNameService<TType> where TType : class
{
    Task<TType> GetListName(string name, CancellationToken token);
}
