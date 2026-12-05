using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using MapsterMapper;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.GetAll;

public class GetAllEmployeeRepository : IGetAllPagetRepository<EmployeeProfile>
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public GetAllEmployeeRepository(AppDbContext context, IMapper mapper)
    {
        _context = context;
        _mapper = mapper;
    }

    public async Task<List<EmployeeProfile>> GetAllAsync(int pageNumber, int pageSize)
    {
        // Защита от некорректных данных на входе
        if (pageNumber < 1) pageNumber = 1;
        if (pageSize < 1) pageSize = 10;

        var employeesEntities = await _context.Employees
            .AsNoTracking()
            .OrderBy(e => e.Position)   // 1. Сортируем по должности
            .ThenBy(e => e.Id)          // 2. Гарантируем стабильность за счет уникального Id
            .Skip((pageNumber - 1) * pageSize) // Пропускаем записи предыдущих страниц
            .Take(pageSize)              // Берем нужное количество
            .ToListAsync();

        // Маппим список сущностей БД в список доменных моделей
        return _mapper.Map<List<EmployeeProfile>>(employeesEntities);
    }
}
