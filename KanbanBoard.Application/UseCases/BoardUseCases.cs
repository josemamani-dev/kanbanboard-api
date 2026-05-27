using KanbanBoard.Application.DTOs;
using KanbanBoard.Application.Interfaces;
using KanbanBoard.Domain.Entities;

namespace KanbanBoard.Application.UseCases
{
    public class BoardUseCases
    {
        private readonly IBoardRepository _boardRepository;

        public BoardUseCases(IBoardRepository boardRepository)
        {
            _boardRepository = boardRepository;
        }

        public async Task<List<BoardResponseDto>> GetBoardsAsync(int userId)
        {
            var boards = await _boardRepository.GetByUserIdAsync(userId);
            return boards.Select(b => new BoardResponseDto
            {
                Id = b.Id,
                Name = b.Name,
                CreatedAt = b.CreatedAt,
                ColumnCount = b.Columns.Count,
                CardCount = b.Columns.Sum(c => c.Cards.Count)
            }).ToList();
        }

        public async Task<BoardResponseDto?> GetBoardAsync(int id, int userId)
        {
            var board = await _boardRepository.GetByIdAsync(id, userId);
            if (board == null) return null;

            return new BoardResponseDto
            {
                Id = board.Id,
                Name = board.Name,
                CreatedAt = board.CreatedAt,
                ColumnCount = board.Columns.Count,
                CardCount = board.Columns.Sum(c => c.Cards.Count)
            };
        }

        public async Task<BoardResponseDto> CreateBoardAsync(int userId, BoardCreateDto dto)
        {
            var board = new Board
            {
                UserId = userId,
                Name = dto.Name
            };

            var created = await _boardRepository.CreateAsync(board);
            return new BoardResponseDto
            {
                Id = created.Id,
                Name = created.Name,
                CreatedAt = created.CreatedAt
            };
        }

        public async Task<BoardResponseDto?> UpdateBoardAsync(int id, int userId, BoardUpdateDto dto)
        {
            var board = await _boardRepository.GetByIdAsync(id, userId);
            if (board == null) return null;

            board.Name = dto.Name;
            var updated = await _boardRepository.UpdateAsync(board);
            return new BoardResponseDto
            {
                Id = updated.Id,
                Name = updated.Name,
                CreatedAt = updated.CreatedAt
            };
        }

        public async Task<bool> DeleteBoardAsync(int id, int userId)
        {
            var board = await _boardRepository.GetByIdAsync(id, userId);
            if (board == null) return false;

            await _boardRepository.DeleteAsync(board);
            return true;
        }
    }
}