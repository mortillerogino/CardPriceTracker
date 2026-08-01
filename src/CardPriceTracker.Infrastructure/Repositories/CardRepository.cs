using CardPriceTracker.Application.Features.Cards.Interfaces;
using CardPriceTracker.Domain.Entities;
using CardPriceTracker.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace CardPriceTracker.Infrastructure.Repositories;

public class CardRepository : ICardRepository
{
    private readonly CardPriceTrackerDbContext _dbContext;

    public CardRepository(CardPriceTrackerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Card?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default) =>
        _dbContext.Cards.FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

    public async Task<IReadOnlyList<Card>> SearchAsync(string? searchTerm, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        var query = _dbContext.Cards.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(searchTerm))
        {
            query = query.Where(c => EF.Functions.ILike(c.Name, $"%{searchTerm}%"));
        }

        return await query
            .OrderBy(c => c.Name)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);
    }

    public async Task<IReadOnlyList<Card>> GetOwnedAsync(CancellationToken cancellationToken = default)
    {
        return await _dbContext.Cards
            .AsNoTracking()
            .Where(c => c.Quantity > 0)
            .OrderBy(c => c.Name)
            .ToListAsync(cancellationToken);
    }

    public Task<Card?> FindByDetailsAsync(string name, string setName, string cardNumber, CancellationToken cancellationToken = default) =>
        _dbContext.Cards.FirstOrDefaultAsync(
            c => c.Name == name && c.SetName == setName && c.CardNumber == cardNumber,
            cancellationToken);

    public Task AddAsync(Card card, CancellationToken cancellationToken = default)
    {
        _dbContext.Cards.Add(card);
        return Task.CompletedTask;
    }

    public void Update(Card card) => _dbContext.Cards.Update(card);

    public void Remove(Card card) => _dbContext.Cards.Remove(card);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) =>
        _dbContext.SaveChangesAsync(cancellationToken);
}
