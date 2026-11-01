namespace Domain.Abstractions.Repositories;

public interface IGetListByRepository<TType, TBy> where TType : class
{
    Task<List<TType>> GetListByAsync(TBy by, int page = 1, int pageSize = 10);
}
