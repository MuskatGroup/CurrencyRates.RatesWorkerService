using Microsoft.EntityFrameworkCore;

namespace CurrencyRates.RatesWorker.Persistence;

/// <summary>
/// Контекст EF Core worker-сервиса для доступа к таблице <c>currency</c>.
/// </summary>
public sealed class WorkerDbContext : DbContext
{
    /// <summary>
    /// Создаёт контекст с указанными опциями подключения к PostgreSQL.
    /// </summary>
    public WorkerDbContext(DbContextOptions<WorkerDbContext> options)
        : base(options)
    {
    }

    public DbSet<Currency> Currencies => Set<Currency>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new CurrencyConfiguration());
    }
}
