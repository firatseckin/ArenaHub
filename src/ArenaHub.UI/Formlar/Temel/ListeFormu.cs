using ArenaHub.Entities;
using ArenaHub.UI.Yardimcilar;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Views.Grid;

namespace ArenaHub.UI.Formlar;

/// <summary>
/// Kayıt listeleyen ekranların ortak atası: üstte Yeni / Düzenle / Sil / Yenile butonları,
/// altında arama panelli DevExpress tablosu. Türeyen formlar yalnızca sütunlarını ve
/// Yukle / YeniKayit / SeciliyiDuzenle / SeciliyiSil metotlarını yazar.
/// </summary>
public class ListeFormu : XtraForm
{
    public ListeFormu()
    {
        Size = new Size(1000, 640);

        Izgara = new GridControl { Dock = DockStyle.Fill };
        Gorunum = new GridView(Izgara);
        Izgara.MainView = Gorunum;

        Gorunum.OptionsBehavior.Editable = false;
        Gorunum.OptionsFind.AlwaysVisible = true;
        Gorunum.OptionsFind.FindNullPrompt = "Ara...";
        Gorunum.OptionsView.ShowGroupPanel = false;
        Gorunum.OptionsView.ShowIndicator = false;
        Gorunum.OptionsDetail.EnableMasterViewMode = false;
        Gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        Gorunum.FocusRectStyle = DrawFocusRectStyle.RowFocus;

        Gorunum.DoubleClick += (_, _) =>
        {
            var vurus = Gorunum.CalcHitInfo(Izgara.PointToClient(MousePosition));
            if (vurus.InRow && Gorunum.IsDataRow(vurus.RowHandle))
                Guvenli(SeciliyiDuzenle);
        };
        Gorunum.KeyDown += (_, e) =>
        {
            if (e.KeyCode == Keys.Delete)
                Guvenli(SeciliyiSil);
            else if (e.KeyCode == Keys.Enter)
                Guvenli(SeciliyiDuzenle);
        };

        var ustPanel = new PanelControl { Dock = DockStyle.Top, Height = 52, BorderStyle = BorderStyles.NoBorder };
        int x = 8;
        BtnYeni = Buton(ustPanel, "Yeni", Simgeler.Ekle, ref x);
        BtnDuzenle = Buton(ustPanel, "Düzenle", Simgeler.Duzenle, ref x);
        BtnSil = Buton(ustPanel, "Sil", Simgeler.Sil, ref x);
        BtnYenile = Buton(ustPanel, "Yenile", Simgeler.Yenile, ref x);

        BtnYeni.Click += (_, _) => Guvenli(YeniKayit);
        BtnDuzenle.Click += (_, _) => Guvenli(SeciliyiDuzenle);
        BtnSil.Click += (_, _) => Guvenli(SeciliyiSil);
        BtnYenile.Click += (_, _) => Guvenli(VerileriYenile);

        // Sıra önemli: önce Fill, sonra Top eklenir ki üst panel tablonun üstüne yerleşsin.
        Controls.Add(Izgara);
        Controls.Add(ustPanel);

        Load += (_, _) => Guvenli(VerileriYenile);
    }

    /// <summary>Bu ekranda kayıt eklenince, değişince ya da silinince tetiklenir.</summary>
    public event EventHandler? VeriDegisti;

    protected GridControl Izgara { get; }

    protected GridView Gorunum { get; }

    protected SimpleButton BtnYeni { get; }

    protected SimpleButton BtnDuzenle { get; }

    protected SimpleButton BtnSil { get; }

    protected SimpleButton BtnYenile { get; }

    /// <summary>Verileri yeniden yükler, seçili kaydı korur.</summary>
    public void VerileriYenile()
    {
        int? seciliId = (Gorunum.GetFocusedRow() as BaseEntity)?.Id;

        Yukle();
        Gorunum.ExpandAllGroups();

        if (seciliId is int id)
            KaydaOdaklan(id);
    }

    protected virtual void Yukle()
    {
    }

    protected virtual void YeniKayit()
    {
    }

    protected virtual void SeciliyiDuzenle()
    {
    }

    protected virtual void SeciliyiSil()
    {
    }

    /// <summary>Odaktaki satırın kaydı; grup satırı ya da boş tabloda kullanıcıyı uyarıp null döner.</summary>
    protected T? SeciliKayit<T>() where T : class
    {
        if (Gorunum.GetFocusedRow() is T kayit)
            return kayit;

        XtraMessageBox.Show(this, "Önce listeden bir kayıt seçin.", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
        return null;
    }

    protected void KaydaOdaklan(int id)
    {
        for (int i = 0; i < Gorunum.DataRowCount; i++)
        {
            if ((Gorunum.GetRow(i) as BaseEntity)?.Id == id)
            {
                Gorunum.FocusedRowHandle = i;
                Gorunum.MakeRowVisible(i);
                return;
            }
        }
    }

    protected bool Onayla(string mesaj) =>
        XtraMessageBox.Show(this, mesaj, "Onay", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

    protected void VeriDegistiBildir() => VeriDegisti?.Invoke(this, EventArgs.Empty);

    /// <summary>
    /// Bir işlemi çalıştırır; kural ihlallerini uyarı, beklenmeyen hataları hata mesajı olarak gösterir.
    /// </summary>
    protected void Guvenli(Action islem)
    {
        try
        {
            islem();
        }
        catch (DogrulamaHatasi ex)
        {
            XtraMessageBox.Show(this, ex.Message, "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(this, "Beklenmeyen bir hata oluştu:\n\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private static SimpleButton Buton(Control ebeveyn, string yazi, string simge, ref int x)
    {
        var buton = new SimpleButton
        {
            Text = yazi,
            Location = new Point(x, 10),
            Size = new Size(110, 32)
        };
        buton.ImageOptions.SvgImage = Simgeler.Getir(simge);
        buton.ImageOptions.SvgImageSize = new Size(16, 16);
        ebeveyn.Controls.Add(buton);
        x += buton.Width + 8;
        return buton;
    }
}
