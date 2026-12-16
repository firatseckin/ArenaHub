using ArenaHub.DataAccess;
using ArenaHub.DataAccess.Depolar;
using ArenaHub.Entities;
using Microsoft.EntityFrameworkCore;

namespace ArenaHub.Business.Servisler;

/// <summary>
/// Listeleme, kaydetme ve silme akışını tek yerde tanımlayan soyut servis (şablon metot).
/// Her varlığın servisi yalnızca kendi sorgusunu ve kurallarını yazar;
/// kurala aykırı durumda <see cref="DogrulamaHatasi"/> fırlatır.
/// </summary>
public abstract class CrudServisi<T> where T : BaseEntity
{
    public List<T> Listele()
    {
        using var db = new ArenaHubContext();
        return ListeSorgusu(db).AsNoTracking().ToList();
    }

    public T? Getir(int id)
    {
        using var db = new ArenaHubContext();
        return ListeSorgusu(db).AsNoTracking().FirstOrDefault(x => x.Id == id);
    }

    /// <summary>Id'si 0 olan kaydı ekler, diğerini günceller.</summary>
    public void Kaydet(T varlik)
    {
        using var db = new ArenaHubContext();
        var depo = new Repository<T>(db);

        // Güncellemede önce kaydın kendisine özel kurallar (örn. turnuvadaki takımın oyunu değişemez),
        // sonra ekleme ve güncellemede ortak kurallar (örn. aynı ad iki kez olamaz) denetlenir.
        T? mevcut = null;
        if (varlik.Id != 0)
        {
            mevcut = depo.IdIleGetir(varlik.Id)
                ?? throw new DogrulamaHatasi("Kayıt bulunamadı; silinmiş olabilir. Listeyi yenileyin.");
            GuncellemedenOnceKontrol(db, mevcut, varlik);
        }

        KaydetmedenOnceKontrol(db, varlik);

        if (mevcut is null)
        {
            depo.Ekle(varlik);
            return;
        }

        // Yalnızca kendi sütunlarını kopyala; ilişkili nesneler (Oyun, Takım...) olduğu gibi kalır.
        db.Entry(mevcut).CurrentValues.SetValues(varlik);
        db.SaveChanges();
    }

    public void Sil(int id)
    {
        using var db = new ArenaHubContext();
        var depo = new Repository<T>(db);
        var varlik = depo.IdIleGetir(id)
            ?? throw new DogrulamaHatasi("Kayıt bulunamadı; zaten silinmiş olabilir.");

        SilmedenOnceKontrol(db, varlik);
        depo.Sil(varlik);
    }

    /// <summary>Listede gösterilecek verinin sorgusu (gerekli Include'larla).</summary>
    protected abstract IQueryable<T> ListeSorgusu(ArenaHubContext db);

    protected virtual void KaydetmedenOnceKontrol(ArenaHubContext db, T varlik)
    {
    }

    protected virtual void GuncellemedenOnceKontrol(ArenaHubContext db, T mevcut, T yeni)
    {
    }

    protected virtual void SilmedenOnceKontrol(ArenaHubContext db, T varlik)
    {
    }
}
