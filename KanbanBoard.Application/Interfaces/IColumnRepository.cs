using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Interfaces
{
    public interface IColumnRepository
    {
        Task<List<Column>> GetByBoardIdAsync(int boardId);
        Task<Column?> GetByIdAsync(int id);
        Task<Column> CreateAsync(Column column);
        Task<Column> UpdateAsync(Column column);
        Task DeleteAsync(Column column);
        Task UpdatePositionsAsync(List<Column> columns);
    }
}