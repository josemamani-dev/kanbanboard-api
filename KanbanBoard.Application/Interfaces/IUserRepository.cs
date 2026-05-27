using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Interfaces
{
    public interface IUserRepository
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> ExistsAsync(string email);
        Task<User> CreateAsync(User user);
    }
}