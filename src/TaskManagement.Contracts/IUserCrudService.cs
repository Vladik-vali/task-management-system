using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TaskManagement.Contracts.Entities;

namespace TaskManagement.Contracts;

public interface IUserCrudService
{
    Task<IEnumerable<User>> GetUsersAsync();
    Task<User?> GetUserByIdAsync(Guid id);
    Task<User> CreateUserAsync(User user);
    Task<bool> DeleteUserAsync(Guid id);
}
