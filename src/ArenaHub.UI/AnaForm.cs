using ArenaHub.Business;
using ArenaHub.UI.Formlar;
using ArenaHub.UI.Yardimcilar;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraEditors;

namespace ArenaHub.UI;

/// <summary>
/// Uygulamanın ana penceresi. Ribbon menüsünden açılan ekranlar,
/// XtraTabbedMdiManager sayesinde sekmeler halinde gösterilir.
/// </summary>
public partial class AnaForm : RibbonForm
{
    public AnaForm()
    {
        InitializeComponent();
        bsiTarih.Caption = DateTime.Now.ToString("dd MMMM yyyy, dddd");
        SimgeleriYukle();
    }

    /// <summary>Durum çubuğunda veritabanındaki kayıt sayılarını gösterir.</summary>
    public void VeritabaniDurumunuGoster(VeritabaniOzeti ozet)
    {
        bsiDurum.Caption =
            $"Hazır  •  {ozet.OyunSayisi} oyun, {ozet.TakimSayisi} takım, " +
            $"{ozet.OyuncuSayisi} oyuncu, {ozet.TurnuvaSayisi} turnuva";

        if (ozet.OrnekVeriEklendi)
            bsiDurum.Caption += "  •  örnek veri eklendi";
    }

    /// <summary>
    /// Ribbon butonlarına DevExpress'in hazır SVG simgelerini atar.
    /// </summary>
    private void SimgeleriYukle()
    {
        SimgeAta(bbiOyunlar, "icon builder/electronics_desktopwindows.svg");
        SimgeAta(bbiTakimlar, "outlook inspired/customers.svg");
        SimgeAta(bbiOyuncular, "business objects/bo_employee.svg");
        SimgeAta(bbiTurnuvalar, "outlook inspired/employeequickaward.svg");
        SimgeAta(bbiMaclar, "icon builder/actions_calendar.svg");
        SimgeAta(bbiPuanTablosu, "outlook inspired/listnumbers.svg");
        SimgeAta(bbiAiSpiker, "icon builder/electronics_microphone.svg");
        SimgeAta(bbiRaporlar, "business objects/bo_report.svg");
    }

    private static void SimgeAta(BarItem item, string yol) => item.ImageOptions.SvgImage = Simgeler.Getir(yol);

    private void bbiOyunlar_ItemClick(object sender, ItemClickEventArgs e) => FormuAc<OyunlarFormu>();

    private void bbiTakimlar_ItemClick(object sender, ItemClickEventArgs e) => FormuAc<TakimlarFormu>();

    private void bbiOyuncular_ItemClick(object sender, ItemClickEventArgs e) => FormuAc<OyuncularFormu>();

    /// <summary>
    /// Bir liste ekranını sekme olarak açar; zaten açıksa ona geçer. Ekrandaki bir değişiklik
    /// durum çubuğunu ve açık diğer ekranları günceller (örn. takım silinince Oyuncular listesi).
    /// </summary>
    private void FormuAc<TForm>() where TForm : ListeFormu, new()
    {
        var acik = MdiChildren.OfType<TForm>().FirstOrDefault();
        if (acik is not null)
        {
            acik.Activate();
            return;
        }

        var form = new TForm { MdiParent = this };
        form.VeriDegisti += (gonderen, _) =>
        {
            VeritabaniDurumunuGoster(VeritabaniServisi.Ozet());
            foreach (var diger in MdiChildren.OfType<ListeFormu>().Where(f => f != gonderen))
                diger.VerileriYenile();
        };
        form.Show();
    }

    /// <summary>
    /// Henüz yazılmamış ekranlar için geçici bilgilendirme.
    /// </summary>
    private void HenuzHazirDegil(object sender, ItemClickEventArgs e)
    {
        XtraMessageBox.Show($"\"{e.Item.Caption}\" ekranı yakında eklenecek.", "ArenaHub",
            MessageBoxButtons.OK, MessageBoxIcon.Information);
    }
}
