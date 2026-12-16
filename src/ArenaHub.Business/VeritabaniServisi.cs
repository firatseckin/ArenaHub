using ArenaHub.DataAccess;
using ArenaHub.DataAccess.Tohumlama;
using Microsoft.EntityFrameworkCore;

namespace ArenaHub.Business;

/// <summary>Veritabanındaki kayıt sayılarının özeti.</summary>
public record VeritabaniOzeti(int OyunSayisi, int TakimSayisi, int OyuncuSayisi, int TurnuvaSayisi, bool OrnekVeriEklendi);

public static class VeritabaniServisi
{
    /// <summary>
    /// Uygulama açılırken çağrılır: veritabanını en son şemaya getirir (migration),
    /// boşsa örnek veriyi ekler ve kayıt sayılarını döndürür.
    /// </summary>
    public static VeritabaniOzeti Hazirla()
    {
        using var db = new ArenaHubContext();
        db.Database.Migrate();
        bool eklendi = OrnekVeri.Ekle(db);
        return OzetOlustur(db, eklendi);
    }

    /// <summary>Güncel kayıt sayıları (ekranlarda değişiklik olunca durum çubuğu için).</summary>
    public static VeritabaniOzeti Ozet()
    {
        using var db = new ArenaHubContext();
        return OzetOlustur(db, false);
    }

    private static VeritabaniOzeti OzetOlustur(ArenaHubContext db, bool ornekVeriEklendi) => new(
        db.Oyunlar.Count(),
        db.Takimlar.Count(),
        db.Oyuncular.Count(),
        db.Turnuvalar.Count(),
        ornekVeriEklendi);
}
