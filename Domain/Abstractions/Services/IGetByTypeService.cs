namespace Domain.Abstractions.Services;

public interface IGetByTypeService<TType, TBy> where TType : class
{
    Task<TType?> GetByAsync(TBy value);
}
