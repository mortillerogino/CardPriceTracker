using CardPriceTracker.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CardPriceTracker.Infrastructure.Persistence.Configurations;

public class CardConfiguration : IEntityTypeConfiguration<Card>
{
    public void Configure(EntityTypeBuilder<Card> builder)
    {
        builder.ToTable("Cards");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.SetName)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(c => c.CardNumber)
            .IsRequired()
            .HasMaxLength(50);

        builder.Property(c => c.Quantity)
            .IsRequired();

        builder.Property(c => c.ImageUrl)
            .HasMaxLength(2048);

        builder.Property(c => c.Price)
            .HasColumnType("decimal(10,2)");

        builder.Property(c => c.ExternalPriceId)
            .HasMaxLength(300);

        builder.Property(c => c.CreatedAtUtc)
            .IsRequired();

        builder.HasIndex(c => new { c.SetName, c.CardNumber });
    }
}
