using CardPriceTracker.Application.DTOs;
using CardPriceTracker.Application.Services;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace CardPriceTracker.Api.Controllers;

[ApiController]
[Route("api/cards")]
public class CardsController : ControllerBase
{
    private readonly CardService _cardService;
    private readonly IValidator<CreateCardDto> _createValidator;
    private readonly IValidator<UpdateCardDto> _updateValidator;

    public CardsController(CardService cardService, IValidator<CreateCardDto> createValidator, IValidator<UpdateCardDto> updateValidator)
    {
        _cardService = cardService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CardDto>>> Search(
        [FromQuery] string? searchTerm,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken cancellationToken = default)
    {
        var cards = await _cardService.SearchAsync(searchTerm, page, pageSize, cancellationToken);
        return Ok(cards);
    }

    [HttpGet("owned")]
    public async Task<ActionResult<IReadOnlyList<CardDto>>> GetOwned(CancellationToken cancellationToken)
    {
        var cards = await _cardService.GetOwnedAsync(cancellationToken);
        return Ok(cards);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<CardDto>> GetById(Guid id, CancellationToken cancellationToken)
    {
        var card = await _cardService.GetByIdAsync(id, cancellationToken);
        return card is null ? NotFound() : Ok(card);
    }

    [HttpPost]
    public async Task<ActionResult<CardDto>> Create(CreateCardDto dto, CancellationToken cancellationToken)
    {
        await _createValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var card = await _cardService.CreateAsync(dto, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = card.Id }, card);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateCardDto dto, CancellationToken cancellationToken)
    {
        await _updateValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var updated = await _cardService.UpdateAsync(id, dto, cancellationToken);
        return updated ? NoContent() : NotFound();
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken cancellationToken)
    {
        var deleted = await _cardService.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }

    [HttpPost("{id:guid}/increment-quantity")]
    public async Task<ActionResult<CardDto>> IncrementQuantity(Guid id, CancellationToken cancellationToken)
    {
        var card = await _cardService.IncrementQuantityAsync(id, cancellationToken);
        return card is null ? NotFound() : Ok(card);
    }

    [HttpPost("{id:guid}/decrement-quantity")]
    public async Task<ActionResult<CardDto>> DecrementQuantity(Guid id, CancellationToken cancellationToken)
    {
        var card = await _cardService.DecrementQuantityAsync(id, cancellationToken);
        return card is null ? NotFound() : Ok(card);
    }
}
