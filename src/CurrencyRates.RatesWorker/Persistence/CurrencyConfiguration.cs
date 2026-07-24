using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CurrencyRates.RatesWorker.Persistence;

/// <summary>
/// Конфигурация EF Core для сущности <see cref="Currency"/>.
/// </summary>
public sealed class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    /// <summary>
    /// Настраивает маппинг сущности на таблицу <c>currency</c>.
    /// </summary>
    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.ToTable("currency");

        builder.HasKey(currency => currency.Id);

        builder.Property(currency => currency.Id)
            .HasColumnName("id")
            .HasMaxLength(16);

        builder.Property(currency => currency.Name)
            .HasColumnName("name")
            .HasMaxLength(128)
            .IsRequired();

        builder.Property(currency => currency.Rate)
            .HasColumnName("rate")
            .HasPrecision(18, 6)
            .IsRequired();
    }
}
