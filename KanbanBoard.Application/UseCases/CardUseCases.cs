using KanbanBoard.Application.DTOs;
using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.UseCases
{
    public class CardUseCases
    {
        private readonly ICardRepository _cardRepository;

        public CardUseCases(ICardRepository cardRepository)
        {
            _cardRepository = cardRepository;
        }

        public async Task<CardResponseDto> CreateCardAsync(int columnId, CardCreateDto dto)
        {
            var existing = await _cardRepository.GetByColumnIdAsync(columnId);
            var position = existing.Count;

            var card = new Card
            {
                ColumnId = columnId,
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                Position = position
            };

            var created = await _cardRepository.CreateAsync(card);
            return new CardResponseDto
            {
                Id = created.Id,
                Title = created.Title,
                Description = created.Description,
                Priority = created.Priority,
                Position = created.Position,
                DueDate = created.DueDate,
                ColumnId = created.ColumnId
            };
        }

        public async Task<CardResponseDto?> UpdateCardAsync(int id, CardUpdateDto dto)
        {
            var card = await _cardRepository.GetByIdAsync(id);
            if (card == null) return null;

            card.Title = dto.Title;
            card.Description = dto.Description;
            card.Priority = dto.Priority;
            card.DueDate = dto.DueDate;

            var updated = await _cardRepository.UpdateAsync(card);
            return new CardResponseDto
            {
                Id = updated.Id,
                Title = updated.Title,
                Description = updated.Description,
                Priority = updated.Priority,
                Position = updated.Position,
                DueDate = updated.DueDate,
                ColumnId = updated.ColumnId
            };
        }

        public async Task<bool> DeleteCardAsync(int id)
        {
            var card = await _cardRepository.GetByIdAsync(id);
            if (card == null) return false;

            await _cardRepository.DeleteAsync(card);
            return true;
        }

        public async Task MoveCardAsync(int id, CardMoveDto dto)
        {
            var card = await _cardRepository.GetByIdAsync(id);
            if (card == null) return;

            card.ColumnId = dto.ColumnId;
            card.Position = dto.Position;
            await _cardRepository.UpdateAsync(card);
        }

        public async Task UpdatePositionsAsync(List<CardPositionDto> dtos)
        {
            var cards = new List<Card>();
            foreach (var dto in dtos)
            {
                var card = await _cardRepository.GetByIdAsync(dto.Id);
                if (card != null)
                {
                    card.ColumnId = dto.ColumnId;
                    card.Position = dto.Position;
                    cards.Add(card);
                }
            }
            await _cardRepository.UpdatePositionsAsync(cards);
        }
    }
}