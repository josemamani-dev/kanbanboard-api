using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;
using KanbanBoard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KanbanBoard.Infrastructure.Repositories
{
    public class BoardRepository : IBoardRepository
    {
        private readonly KanbanDbContext _context;

        public BoardRepository(KanbanDbContext context)
        {
            _context = context;
        }

        public async Task<List<Board>> GetByUserIdAsync(int userId)
        {
            return await _context.Boards
                .Include(b => b.Columns)
                .ThenInclude(c => c.Cards)
                .Where(b => b.UserId == userId)
                .ToListAsync();
        }

        public async Task<Board?> GetByIdAsync(int id, int userId)
        {
            return await _context.Boards
                .Include(b => b.Columns)
                .ThenInclude(c => c.Cards)
                .FirstOrDefaultAsync(b => b.Id == id && b.UserId == userId);
        }

        public async Task<Board> CreateAsync(Board board)
        {
            _context.Boards.Add(board);
            await _context.SaveChangesAsync();
            return board;
        }

        public async Task<Board> UpdateAsync(Board board)
        {
            _context.Boards.Update(board);
            await _context.SaveChangesAsync();
            return board;
        }

        public async Task DeleteAsync(Board board)
        {
            _context.Boards.Remove(board);
            await _context.SaveChangesAsync();
        }
    }
}