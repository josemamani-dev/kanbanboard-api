using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.Interfaces
{
    public interface ICardRepository
    {
        Task<List<Card>> GetByColumnIdAsync(int columnId);
        Task<Card?> GetByIdAsync(int id);
        Task<Card> CreateAsync(Card card);
        Task<Card> UpdateAsync(Card card);
        Task DeleteAsync(Card card);
        Task UpdatePositionsAsync(List<Card> cards);
    }
}