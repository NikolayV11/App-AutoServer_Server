using Domain.Abstractions.Repositories;
using Domain.Models.Users;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories.Users.Update;

public class UpdateUserRepository : IUpdateRepository<User>
{
    private readonly AppDbContext _context;

    public UpdateUserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> UpdateAndResultAsync(User model)
    {
        // 1. Находим существующего пользователя
        var userEntity = await _context.Users.FindAsync(model.Id);
        if (userEntity == null) return null;

        // 2. Проверяем email на уникальность, если он изменился
        if (!userEntity.Email.Equals(model.Email, StringComparison.OrdinalIgnoreCase))
        {
            var emailExists = await _context.Users
                .AnyAsync(u => u.Email.ToLower() == model.Email.ToLower());

            if (emailExists) return null;

            userEntity.Email = model.Email;
        }

        // 3. Обновляем остальные текстовые поля
        userEntity.FirstName = model.FirstName;
        userEntity.LastName = model.LastName;

        // 4. Проверяем, изменилось ли что-то вообще в контексте EF
        if (!_context.ChangeTracker.HasChanges())
        {
            return model; // Данные те же, сохранять нечего, но обновление "успешно"
        }

        // 5. Сохраняем изменения
        await _context.SaveChangesAsync();
        return model;
    }
    public async Task<bool> UpdateAsync(User model) =>
        await UpdateAndResultAsync(model) != null;
}
