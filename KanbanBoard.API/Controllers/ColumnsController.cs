using KanbanBoard.Application.DTOs;
using KanbanBoard.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanbanBoard.API.Controllers
{
    [ApiController]
    [Route("api/boards/{boardId}/columns")]
    [Authorize]
    public class ColumnsController : ControllerBase
    {
        private readonly ColumnUseCases _columnUseCases;

        public ColumnsController(ColumnUseCases columnUseCases)
        {
            _columnUseCases = columnUseCases;
        }

        [HttpGet]
        public async Task<IActionResult> GetColumns(int boardId)
        {
            var columns = await _columnUseCases.GetColumnsAsync(boardId);
            return Ok(columns);
        }

        [HttpPost]
        public async Task<IActionResult> CreateColumn(int boardId, ColumnCreateDto dto)
        {
            var column = await _columnUseCases.CreateColumnAsync(boardId, dto);
            return Ok(column);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateColumn(int boardId, int id, ColumnUpdateDto dto)
        {
            var column = await _columnUseCases.UpdateColumnAsync(id, dto);
            if (column == null) return NotFound();
            return Ok(column);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteColumn(int boardId, int id)
        {
            var result = await _columnUseCases.DeleteColumnAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPatch("positions")]
        public async Task<IActionResult> UpdatePositions(int boardId, List<ColumnPositionDto> dtos)
        {
            await _columnUseCases.UpdatePositionsAsync(dtos);
            return NoContent();
        }
    }
}