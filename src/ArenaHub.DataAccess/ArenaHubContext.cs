using ArenaHub.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArenaHub.DataAccess;

/// <summary>
/// Uygulamanın SQLite veritabanıyla konuşan EF Core bağlamı.
/// Tablo ayarları Yapilandirmalar klasöründeki sınıflardan (Fluent API) okunur.
/// </summary>
public class ArenaHubContext : DbContext
{
    private readonly string _veritabaniYolu;

    public ArenaHubContext() : this(VeritabaniYolu.Varsayilan)
    {
    }

    public ArenaHubContext(string veritabaniYolu)
    {
        _veritabaniYolu = veritabaniYolu;
    }

    public DbSet<Oyun> Oyunlar => Set<Oyun>();

    public DbSet<Takim> Takimlar => Set<Takim>();

    public DbSet<Oyuncu> Oyuncular => Set<Oyuncu>();

    public DbSet<Turnuva> Turnuvalar => Set<Turnuva>();

    public DbSet<TurnuvaTakim> TurnuvaTakimlari => Set<TurnuvaTakim>();

    public DbSet<Mac> Maclar => Set<Mac>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
            optionsBuilder.UseSqlite($"Data Source={_veritabaniYolu}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ArenaHubContext).Assembly);
    }
}
