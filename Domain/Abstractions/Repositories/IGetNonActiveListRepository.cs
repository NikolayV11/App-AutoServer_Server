using Domain.Models;

namespace Domain.Abstractions.Repositories;

// Возвращает СПИСОК записей, у которых статус отличен от Active (Deleted, Archived и т.д.)
public interface IGetNonActiveListRepository<TType> where TType : class
{
    // Обязательно добавляем пагинацию, так как удаленных записей со временем может стать много
    Task<List<TType>> GetNonActiveAsync(Status status, int page = 1, int pageSize = 10);
}
