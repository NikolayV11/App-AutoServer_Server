namespace Domain.Abstractions.Repositories;

public interface IGetSingleByRepository<TType, TBy> where TType : class
{
    Task<TType?> GetSingleByAsync(TBy by);
}