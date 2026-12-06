namespace Domain.Abstractions.Services;

public interface IGetAllPagetService<TType, TBy> where TType : class
{
    Task<TType> GetAllAsync(TBy value, int pageNumber, int pageSize);
}
