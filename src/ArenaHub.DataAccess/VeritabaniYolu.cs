using Microsoft.EntityFrameworkCore.Design;

namespace ArenaHub.DataAccess;

public static class VeritabaniYolu
{
    /// <summary>Uygulamanın çalıştığı klasördeki arenahub.db dosyası (repoya yüklenmez).</summary>
    public static string Varsayilan => Path.Combine(AppContext.BaseDirectory, "arenahub.db");
}

/// <summary>
/// "dotnet ef migrations" komutlarının bağlamı oluşturabilmesi için tasarım zamanı fabrikası.
/// </summary>
public class ArenaHubContextFactory : IDesignTimeDbContextFactory<ArenaHubContext>
{
    public ArenaHubContext CreateDbContext(string[] args) =>
        new(Path.Combine(AppContext.BaseDirectory, "tasarim.db"));
}
