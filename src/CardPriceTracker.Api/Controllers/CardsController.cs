using CardPriceTracker.Application.Features.Cards.DTOs;
using CardPriceTracker.Application.Features.Cards.Services;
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
    private readonly IValidator<AddFromCatalogDto> _addFromCatalogValidator;

    public CardsController(
        CardService cardService,
        IValidator<CreateCardDto> createValidator,
        IValidator<UpdateCardDto> updateValidator,
        IValidator<AddFromCatalogDto> addFromCatalogValidator)
    {
        _cardService = cardService;
        _createValidator = createValidator;
        _updateValidator = updateValidator;
        _addFromCatalogValidator = addFromCatalogValidator;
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

    [HttpGet("catalog-sets")]
    public async Task<ActionResult<IReadOnlyList<CatalogSetDto>>> CatalogSets(CancellationToken cancellationToken)
    {
        var sets = await _cardService.GetCatalogSetsAsync(cancellationToken);
        return Ok(sets);
    }

    [HttpGet("catalog-search")]
    public async Task<ActionResult<IReadOnlyList<CatalogSearchResultDto>>> CatalogSearch([FromQuery] string query, [FromQuery] string setId, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(query) || string.IsNullOrWhiteSpace(setId))
            return Ok(Array.Empty<CatalogSearchResultDto>());

        var results = await _cardService.CatalogSearchAsync(query, setId, cancellationToken);
        return Ok(results);
    }

    [HttpPost("catalog-search/add")]
    public async Task<ActionResult<CardDto>> AddFromCatalog(AddFromCatalogDto dto, CancellationToken cancellationToken)
    {
        await _addFromCatalogValidator.ValidateAndThrowAsync(dto, cancellationToken);
        var card = await _cardService.AddOrIncrementAsync(dto, cancellationToken);
        return Ok(card);
    }

    [HttpPost("refresh-prices")]
    public async Task<ActionResult<int>> RefreshPrices(CancellationToken cancellationToken)
    {
        var updatedCount = await _cardService.RefreshPricesAsync(cancellationToken);
        return Ok(updatedCount);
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
