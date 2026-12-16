using ArenaHub.Business.Servisler;
using ArenaHub.Entities;
using ArenaHub.UI.Yardimcilar;
using DevExpress.Data;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using DevExpress.XtraEditors.Repository;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Grid;

namespace ArenaHub.UI.Formlar;

/// <summary>
/// Bir turnuvanın fikstür ekranı: üstte turnuva bilgileri, solda turlara göre gruplanmış maçlar,
/// sağda tohum sırasıyla katılımcılar. Her turnuva kendi sekmesinde açılır.
/// </summary>
public class FiksturFormu : XtraForm, IYenilenebilir
{
    private const int RozetBoyutu = 24;

    private readonly TurnuvaServisi _servis = new();
    private readonly int _turnuvaId;
    private readonly PanelControl _ust = new() { Dock = DockStyle.Top, BorderStyle = BorderStyles.NoBorder };
    private readonly LabelControl _lblBaslik = new();
    private readonly LabelControl _lblBilgi = new();
    private readonly GridControl _izgaraMaclar = new() { Dock = DockStyle.Fill };
    private readonly GridView _gvMaclar;
    private readonly GridControl _izgaraTakimlar = new() { Dock = DockStyle.Fill };
    private readonly GridView _gvTakimlar;
    private Turnuva? _turnuva;

    private FiksturFormu(int turnuvaId)
    {
        _turnuvaId = turnuvaId;
        Text = "Fikstür";
        Size = new Size(1100, 680);

        _gvMaclar = new GridView(_izgaraMaclar);
        _izgaraMaclar.MainView = _gvMaclar;
        _gvTakimlar = new GridView(_izgaraTakimlar);
        _izgaraTakimlar.MainView = _gvTakimlar;

        MacTablosunuHazirla();
        TakimTablosunuHazirla();

        _lblBaslik.Appearance.Font = new Font("Segoe UI Semibold", 15f);
        _lblBilgi.AllowHtmlString = true;
        _ust.Controls.Add(_lblBaslik);
        _ust.Controls.Add(_lblBilgi);
        BasligiYerlestir();

        var maclarGrubu = new GroupControl { Text = "Maçlar", Dock = DockStyle.Fill };
        maclarGrubu.Controls.Add(_izgaraMaclar);
        var takimlarGrubu = new GroupControl { Text = "Katılımcılar (tohum sırası)", Dock = DockStyle.Fill };
        takimlarGrubu.Controls.Add(_izgaraTakimlar);

        var bolme = new SplitContainerControl { Dock = DockStyle.Fill, FixedPanel = SplitFixedPanel.Panel2 };
        bolme.Panel1.Controls.Add(maclarGrubu);
        bolme.Panel2.Controls.Add(takimlarGrubu);

        Controls.Add(bolme);
        Controls.Add(_ust);

        Load += (_, _) =>
        {
            bolme.SplitterPosition = 360;
            Guvenli(VerileriYenile);
        };
    }

    public int TurnuvaId => _turnuvaId;

    /// <summary>Turnuvanın fikstür sekmesini açar; zaten açıksa ona geçer.</summary>
    public static void Ac(Form? anaForm, int turnuvaId)
    {
        var acik = anaForm?.MdiChildren.OfType<FiksturFormu>().FirstOrDefault(f => f.TurnuvaId == turnuvaId);
        if (acik is not null)
        {
            acik.Activate();
            return;
        }

        new FiksturFormu(turnuvaId) { MdiParent = anaForm }.Show();
    }

    public void VerileriYenile()
    {
        _turnuva = _servis.DetayGetir(_turnuvaId);
        if (_turnuva is null)
        {
            // Turnuva başka bir ekrandan silindiyse sekme kapanır.
            Close();
            return;
        }

        var t = _turnuva;
        Text = $"Fikstür: {t.Ad}";
        _lblBaslik.Text = t.Ad;

        int oynanan = t.Maclar.Count(m => m.Durum == MacDurumu.Oynandi);
        _lblBilgi.Text =
            $"<b>{t.Oyun.Ad}</b>  •  {t.FormatAdi}  •  {t.Katilimcilar.Count} takım  •  " +
            $"{t.BaslangicTarihi:dd MMMM yyyy}  •  Ödül: {t.OdulHavuzu.ToString(Metinler.ParaBicimi)}  •  " +
            $"{Metinler.Durum(t.Durum)}  •  Oynanan maç: {oynanan} / {t.Maclar.Count}";
        BasligiYerlestir();

        _izgaraMaclar.DataSource = t.Maclar
            .OrderBy(m => m.Tur).ThenBy(m => m.EslesmeNo)
            .Select(m => new MacSatiri(
                m.Id,
                m.Tur,
                m.EslesmeNo,
                m.Tarih,
                RozetCizici.TakimLogosu(m.Takim1, RozetBoyutu),
                m.Takim1.Ad,
                m.Durum == MacDurumu.Oynandi ? $"{m.Skor1} - {m.Skor2}" : "vs",
                m.Takim2.Ad,
                RozetCizici.TakimLogosu(m.Takim2, RozetBoyutu),
                Metinler.Durum(m.Durum)))
            .ToList();
        _gvMaclar.ExpandAllGroups();

        _izgaraTakimlar.DataSource = t.Katilimcilar
            .OrderBy(k => k.Sira)
            .Select(k => new KatilimciSatiri(k.Sira, RozetCizici.TakimLogosu(k.Takim, RozetBoyutu), k.Takim.Ad, k.Takim.Kisaltma))
            .ToList();
    }

    /// <summary>Başlık ve bilgi satırını alt alta dizer; yazı tipi ve ekran ölçeği ne olursa olsun çakışmazlar.</summary>
    private void BasligiYerlestir()
    {
        _lblBaslik.Location = new Point(14, 8);
        _lblBilgi.Location = new Point(16, _lblBaslik.Bottom + 6);
        _ust.Height = _lblBilgi.Bottom + 12;
    }

    private void MacTablosunuHazirla()
    {
        TabloAyarlari(_gvMaclar);
        var resim = ResimEditoru(_izgaraMaclar);

        var tur = _gvMaclar.Columns.AddField(nameof(MacSatiri.Tur));
        tur.GroupIndex = 0;
        _gvMaclar.GroupFormat = "{1}";

        var eslesme = _gvMaclar.Columns.AddField(nameof(MacSatiri.EslesmeNo));
        eslesme.SortOrder = ColumnSortOrder.Ascending;

        // Gün grup satırında yazdığı için burada yalnızca saat gösterilir.
        var tarih = _gvMaclar.Columns.AddVisible(nameof(MacSatiri.Tarih), "Saat");
        tarih.DisplayFormat.FormatType = FormatType.DateTime;
        tarih.DisplayFormat.FormatString = "HH:mm";
        tarih.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        tarih.Width = 70;
        tarih.OptionsColumn.FixedWidth = true;

        var takim1 = _gvMaclar.Columns.AddVisible(nameof(MacSatiri.Takim1), "Takım 1");
        takim1.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Far;
        takim1.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Far;
        ResimSutunu(_gvMaclar, nameof(MacSatiri.Rozet1), resim);

        var skor = _gvMaclar.Columns.AddVisible(nameof(MacSatiri.Skor), "Skor");
        skor.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        skor.AppearanceHeader.TextOptions.HAlignment = HorzAlignment.Center;
        skor.AppearanceCell.Font = new Font("Segoe UI Semibold", 10f);
        skor.Width = 70;

        ResimSutunu(_gvMaclar, nameof(MacSatiri.Rozet2), resim);
        _gvMaclar.Columns.AddVisible(nameof(MacSatiri.Takim2), "Takım 2");

        var durum = _gvMaclar.Columns.AddVisible(nameof(MacSatiri.Durum), "Durum");
        durum.Width = 90;

        // Grup satırında tur numarası yerine turun adı ve günü yazar: "3. Hafta • 18 Aralık Cuma".
        _gvMaclar.CustomColumnDisplayText += (_, e) =>
        {
            if (e.Column.FieldName != nameof(MacSatiri.Tur) || e.Value is not int no || _turnuva is null)
                return;

            var gun = _turnuva.Maclar.FirstOrDefault(m => m.Tur == no)?.Tarih;
            e.DisplayText = gun is null ? _turnuva.TurAdi(no) : $"{_turnuva.TurAdi(no)}  •  {gun:dd MMMM dddd}";
        };
    }

    private void TakimTablosunuHazirla()
    {
        TabloAyarlari(_gvTakimlar);
        var resim = ResimEditoru(_izgaraTakimlar);

        var sira = _gvTakimlar.Columns.AddVisible(nameof(KatilimciSatiri.Sira), "#");
        sira.AppearanceCell.TextOptions.HAlignment = HorzAlignment.Center;
        sira.Width = 36;
        ResimSutunu(_gvTakimlar, nameof(KatilimciSatiri.Rozet), resim);
        _gvTakimlar.Columns.AddVisible(nameof(KatilimciSatiri.Takim), "Takım");
        var kisaltma = _gvTakimlar.Columns.AddVisible(nameof(KatilimciSatiri.Kisaltma), "Kısa");
        kisaltma.Width = 60;
    }

    private static void TabloAyarlari(GridView gorunum)
    {
        gorunum.OptionsBehavior.Editable = false;
        gorunum.OptionsView.ShowGroupPanel = false;
        gorunum.OptionsView.ShowIndicator = false;
        gorunum.OptionsView.ShowVerticalLines = DefaultBoolean.False;
        gorunum.OptionsCustomization.AllowGroup = false;
        gorunum.OptionsSelection.EnableAppearanceFocusedCell = false;
        gorunum.FocusRectStyle = DrawFocusRectStyle.RowFocus;
        gorunum.RowHeight = RozetBoyutu + 8;
    }

    private static RepositoryItemPictureEdit ResimEditoru(GridControl izgara)
    {
        var resim = new RepositoryItemPictureEdit { SizeMode = PictureSizeMode.Squeeze, ShowMenu = false };
        izgara.RepositoryItems.Add(resim);
        return resim;
    }

    private static void ResimSutunu(GridView gorunum, string alan, RepositoryItemPictureEdit resim)
    {
        GridColumn sutun = gorunum.Columns.AddVisible(alan, " ");
        sutun.ColumnEdit = resim;
        sutun.Width = RozetBoyutu + 14;
        sutun.OptionsColumn.FixedWidth = true;
        sutun.OptionsColumn.AllowSort = DefaultBoolean.False;
        sutun.OptionsFilter.AllowFilter = false;
    }

    private void Guvenli(Action islem)
    {
        try
        {
            islem();
        }
        catch (Exception ex)
        {
            XtraMessageBox.Show(this, "Fikstür yüklenemedi:\n\n" + ex.Message, "Hata",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    public sealed record MacSatiri(
        int Id, int Tur, int EslesmeNo, DateTime? Tarih,
        Image Rozet1, string Takim1, string Skor, string Takim2, Image Rozet2, string Durum);

    public sealed record KatilimciSatiri(int Sira, Image Rozet, string Takim, string Kisaltma);
}
