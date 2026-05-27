using KanbanBoard.Application.DTOs;
using KanbanBoard.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace KanbanBoard.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class BoardsController : ControllerBase
    {
        private readonly BoardUseCases _boardUseCases;

        public BoardsController(BoardUseCases boardUseCases)
        {
            _boardUseCases = boardUseCases;
        }

        private int GetUserId() =>
            int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        [HttpGet]
        public async Task<IActionResult> GetBoards()
        {
            var boards = await _boardUseCases.GetBoardsAsync(GetUserId());
            return Ok(boards);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetBoard(int id)
        {
            var board = await _boardUseCases.GetBoardAsync(id, GetUserId());
            if (board == null) return NotFound();
            return Ok(board);
        }

        [HttpPost]
        public async Task<IActionResult> CreateBoard(BoardCreateDto dto)
        {
            var board = await _boardUseCases.CreateBoardAsync(GetUserId(), dto);
            return CreatedAtAction(nameof(GetBoard), new { id = board.Id }, board);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateBoard(int id, BoardUpdateDto dto)
        {
            var board = await _boardUseCases.UpdateBoardAsync(id, GetUserId(), dto);
            if (board == null) return NotFound();
            return Ok(board);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteBoard(int id)
        {
            var result = await _boardUseCases.DeleteBoardAsync(id, GetUserId());
            if (!result) return NotFound();
            return NoContent();
        }
    }
}