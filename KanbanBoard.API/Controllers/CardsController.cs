using KanbanBoard.Application.DTOs;
using KanbanBoard.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace KanbanBoard.API.Controllers
{
    [ApiController]
    [Route("api/columns/{columnId}/cards")]
    [Authorize]
    public class CardsController : ControllerBase
    {
        private readonly CardUseCases _cardUseCases;

        public CardsController(CardUseCases cardUseCases)
        {
            _cardUseCases = cardUseCases;
        }

        [HttpPost]
        public async Task<IActionResult> CreateCard(int columnId, CardCreateDto dto)
        {
            var card = await _cardUseCases.CreateCardAsync(columnId, dto);
            return Ok(card);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCard(int columnId, int id, CardUpdateDto dto)
        {
            var card = await _cardUseCases.UpdateCardAsync(id, dto);
            if (card == null) return NotFound();
            return Ok(card);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCard(int columnId, int id)
        {
            var result = await _cardUseCases.DeleteCardAsync(id);
            if (!result) return NotFound();
            return NoContent();
        }

        [HttpPatch("{id}/move")]
        public async Task<IActionResult> MoveCard(int columnId, int id, CardMoveDto dto)
        {
            await _cardUseCases.MoveCardAsync(id, dto);
            return NoContent();
        }

        [HttpPatch("positions")]
        public async Task<IActionResult> UpdatePositions(int columnId, List<CardPositionDto> dtos)
        {
            await _cardUseCases.UpdatePositionsAsync(dtos);
            return NoContent();
        }
    }
}