using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetAll;

public class GetAllAdminRepository : IGetAllPagetRepository<AdminProfile>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public GetAllAdminRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<AdminProfile>> GetAllAsync(int pageNumber, int pageSize)
    {
        // Защита от некорректных данных на входе
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;

        var adminEntities = await _context.Admins
            .AsNoTracking()
            .OrderBy(a => a.Department) // Важно! Для стабильной пагинации данные ВСЕГДА нужно сортировать
            .Skip((pageNumber - 1) * pageSize) // Пропускаем записи предыдущих страниц
            .Take(pageSize)              // Берем нужное количество
            .ToListAsync();

        // Маппим список сущностей БД в список доменных моделей
        return _mapper.Map<List<AdminProfile>>(adminEntities);
    }
}
