namespace Domain.Abstractions.Services;

public interface IGetAllService<TType, TBy> where TType : class
{
    Task<TType> GetAllAsync(TBy value, int pageNumber, int pageSize);
}
