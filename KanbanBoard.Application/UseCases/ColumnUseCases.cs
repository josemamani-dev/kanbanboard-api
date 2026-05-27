using KanbanBoard.Application.DTOs;
using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.UseCases
{
    public class ColumnUseCases
    {
        private readonly IColumnRepository _columnRepository;

        public ColumnUseCases(IColumnRepository columnRepository)
        {
            _columnRepository = columnRepository;
        }

        public async Task<List<ColumnResponseDto>> GetColumnsAsync(int boardId)
        {
            var columns = await _columnRepository.GetByBoardIdAsync(boardId);
            return columns.Select(c => new ColumnResponseDto
            {
                Id = c.Id,
                Name = c.Name,
                Color = c.Color,
                Position = c.Position,
                Cards = c.Cards.OrderBy(card => card.Position).Select(card => new CardResponseDto
                {
                    Id = card.Id,
                    Title = card.Title,
                    Description = card.Description,
                    Priority = card.Priority,
                    Position = card.Position,
                    DueDate = card.DueDate,
                    ColumnId = card.ColumnId
                }).ToList()
            }).OrderBy(c => c.Position).ToList();
        }

        public async Task<ColumnResponseDto> CreateColumnAsync(int boardId, ColumnCreateDto dto)
        {
            var existing = await _columnRepository.GetByBoardIdAsync(boardId);
            var position = existing.Count;

            var column = new Column
            {
                BoardId = boardId,
                Name = dto.Name,
                Color = dto.Color,
                Position = position
            };

            var created = await _columnRepository.CreateAsync(column);
            return new ColumnResponseDto
            {
                Id = created.Id,
                Name = created.Name,
                Color = created.Color,
                Position = created.Position
            };
        }

        public async Task<ColumnResponseDto?> UpdateColumnAsync(int id, ColumnUpdateDto dto)
        {
            var column = await _columnRepository.GetByIdAsync(id);
            if (column == null) return null;

            column.Name = dto.Name;
            column.Color = dto.Color;

            var updated = await _columnRepository.UpdateAsync(column);
            return new ColumnResponseDto
            {
                Id = updated.Id,
                Name = updated.Name,
                Color = updated.Color,
                Position = updated.Position
            };
        }

        public async Task<bool> DeleteColumnAsync(int id)
        {
            var column = await _columnRepository.GetByIdAsync(id);
            if (column == null) return false;

            await _columnRepository.DeleteAsync(column);
            return true;
        }

        public async Task UpdatePositionsAsync(List<ColumnPositionDto> dtos)
        {
            var columns = new List<Column>();
            foreach (var dto in dtos)
            {
                var column = await _columnRepository.GetByIdAsync(dto.Id);
                if (column != null)
                {
                    column.Position = dto.Position;
                    columns.Add(column);
                }
            }
            await _columnRepository.UpdatePositionsAsync(columns);
        }
    }
}