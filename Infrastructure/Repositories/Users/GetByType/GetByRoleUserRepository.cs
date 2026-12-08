using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetByType;

public class GetByRoleUserRepository : IGetListByPagetRepository<User, UserRole>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;

    public GetByRoleUserRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<User>> GetListByAsync(UserRole role, int page, int pageSize)
    {
        // 1. Защита от некорректных значений на входе
        if (page < 1) page = 1;
        if (pageSize < 1) pageSize = 5;

        // 2. Делаем пагинацию на уровне базы данных (возвращаем сущности БД)
        var userEntities = await _context.Users
            .AsNoTracking()
            .Where(u => u.Role == role)
            .OrderBy(u => u.Id) // Сортировка обязательна, чтобы база данных возвращала стабильный порядок строк!
            .Skip((page - 1) * pageSize) // Пропускаем старые страницы
            .Take(pageSize)              // Берем только текущую страницу
            .ToListAsync();              // Данные скачались в память приложения

        // 3. Маппим весь полученный список в доменные модели одной строкой
        return _mapper.Map<List<User>>(userEntities);
    }
}
