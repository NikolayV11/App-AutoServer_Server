namespace Domain.Abstractions.Repositories;

public interface IGetAllPagetRepository<TType> where TType : class
{
    Task<List<TType>> GetAllAsync(int pageNumber, int pageSize);
}
