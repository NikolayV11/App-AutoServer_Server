using Domain.Models.Users;
using Domain.Abstractions.Repositories;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;
namespace Infrastructure.Repositories.Users.GetAll;

public class GetAllUserRepository : IGetAllPagetRepository<User>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public GetAllUserRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<User>> GetAllAsync(int pageNumber, int pageSize)
    {
        // Защита от некорректных данных на входе
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;

        var userEntities = await _context.Users
            .AsNoTracking()
            .OrderBy(u => u.LastName)   // 1. Сначала сортируем по фамилии
            .ThenBy(u => u.Id)          // 2. Если фамилии одинаковые, сортируем по уникальному Id
            .Skip((pageNumber - 1) * pageSize) // Пропускаем записи предыдущих страниц
            .Take(pageSize)              // Берем нужное количество
            .ToListAsync();

        // Маппим список сущностей БД в список доменных моделей
        return _mapper.Map<List<User>>(userEntities);
    }
}
