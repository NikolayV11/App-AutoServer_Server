namespace Domain.Abstractions.Repositories;

public interface IGetAllRepository<TType> where TType : class
{
    Task<List<TType>> GetAllAsync(int pageNumber, int pageSize);
}
