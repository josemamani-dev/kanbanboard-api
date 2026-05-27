using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;
using KanbanBoard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KanbanBoard.Infrastructure.Repositories
{
    public class ColumnRepository : IColumnRepository
    {
        private readonly KanbanDbContext _context;

        public ColumnRepository(KanbanDbContext context)
        {
            _context = context;
        }

        public async Task<List<Column>> GetByBoardIdAsync(int boardId)
        {
            return await _context.Columns
                .Include(c => c.Cards)
                .Where(c => c.BoardId == boardId)
                .OrderBy(c => c.Position)
                .ToListAsync();
        }

        public async Task<Column?> GetByIdAsync(int id)
        {
            return await _context.Columns
                .Include(c => c.Cards)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Column> CreateAsync(Column column)
        {
            _context.Columns.Add(column);
            await _context.SaveChangesAsync();
            return column;
        }

        public async Task<Column> UpdateAsync(Column column)
        {
            _context.Columns.Update(column);
            await _context.SaveChangesAsync();
            return column;
        }

        public async Task DeleteAsync(Column column)
        {
            _context.Columns.Remove(column);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePositionsAsync(List<Column> columns)
        {
            _context.Columns.UpdateRange(columns);
            await _context.SaveChangesAsync();
        }
    }
}