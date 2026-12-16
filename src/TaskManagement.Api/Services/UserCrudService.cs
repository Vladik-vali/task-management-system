using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Contracts;
using TaskManagement.Contracts.Entities;
using BCrypt.Net;

namespace TaskManagement.Api.Services;

public class UserCrudService : IUserCrudService
{
    private readonly AppDbContext _context;

    public UserCrudService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<User>> GetUsersAsync()
    {
        return await _context.Users
            .Select(u => new User
            {
                Id = u.Id,
                Name = u.Name,
                Email = u.Email,
                Role = u.Role
            })
            .ToListAsync();
    }

    public async Task<User?> GetUserByIdAsync(Guid id)
    {
        return await _context.Users.FindAsync(id);
    }

    public async Task<User> CreateUserAsync(User user)
    {
        if (await _context.Users.AnyAsync(u => u.Name == user.Name))
            throw new InvalidOperationException("Пользователь с таким логином уже существует.");

        user.Id = Guid.NewGuid();
        user.Role = "User";
        user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);

        _context.Users.Add(user);
        await _context.SaveChangesAsync();
        return user;
    }

    public async Task<bool> DeleteUserAsync(Guid id)
    {
        var user = await _context.Users.FindAsync(id);
        if (user == null) return false;
        if (user.Role == "Admin") return false;

        // Проверка, есть ли назначенные задачи
        var hasTasks = await _context.Tasks.AnyAsync(t => t.AssigneeId == id);
        if (hasTasks)
            throw new InvalidOperationException("Нельзя удалить пользователя, у которого есть назначенные задачи.");

        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        return true;
    }
}
