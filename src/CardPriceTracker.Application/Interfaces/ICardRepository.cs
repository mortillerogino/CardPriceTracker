using CardPriceTracker.Domain.Entities;

namespace CardPriceTracker.Application.Interfaces;

public interface ICardRepository
{
    Task<Card?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Card>> SearchAsync(string? searchTerm, int page, int pageSize, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<Card>> GetOwnedAsync(CancellationToken cancellationToken = default);

    Task<Card?> FindByDetailsAsync(string name, string setName, string cardNumber, CancellationToken cancellationToken = default);

    Task AddAsync(Card card, CancellationToken cancellationToken = default);

    void Update(Card card);

    void Remove(Card card);

    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
