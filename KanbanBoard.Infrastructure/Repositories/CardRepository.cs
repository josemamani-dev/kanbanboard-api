using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;
using KanbanBoard.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace KanbanBoard.Infrastructure.Repositories
{
    public class CardRepository : ICardRepository
    {
        private readonly KanbanDbContext _context;

        public CardRepository(KanbanDbContext context)
        {
            _context = context;
        }

        public async Task<List<Card>> GetByColumnIdAsync(int columnId)
        {
            return await _context.Cards
                .Where(c => c.ColumnId == columnId)
                .OrderBy(c => c.Position)
                .ToListAsync();
        }

        public async Task<Card?> GetByIdAsync(int id)
        {
            return await _context.Cards.FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task<Card> CreateAsync(Card card)
        {
            _context.Cards.Add(card);
            await _context.SaveChangesAsync();
            return card;
        }

        public async Task<Card> UpdateAsync(Card card)
        {
            _context.Cards.Update(card);
            await _context.SaveChangesAsync();
            return card;
        }

        public async Task DeleteAsync(Card card)
        {
            _context.Cards.Remove(card);
            await _context.SaveChangesAsync();
        }

        public async Task UpdatePositionsAsync(List<Card> cards)
        {
            _context.Cards.UpdateRange(cards);
            await _context.SaveChangesAsync();
        }
    }
}