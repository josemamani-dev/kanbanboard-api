using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Interfaces
{
    public interface IBoardRepository
    {
        Task<List<Board>> GetByUserIdAsync(int userId);
        Task<Board?> GetByIdAsync(int id, int userId);
        Task<Board> CreateAsync(Board board);
        Task<Board> UpdateAsync(Board board);
        Task DeleteAsync(Board board);
    }
}