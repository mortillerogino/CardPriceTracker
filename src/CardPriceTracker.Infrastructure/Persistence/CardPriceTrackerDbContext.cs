using CardPriceTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace CardPriceTracker.Infrastructure.Persistence;

public class CardPriceTrackerDbContext : DbContext
{
    public CardPriceTrackerDbContext(DbContextOptions<CardPriceTrackerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Card> Cards => Set<Card>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CardPriceTrackerDbContext).Assembly);
    }
}
