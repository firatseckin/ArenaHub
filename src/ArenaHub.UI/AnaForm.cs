using ArenaHub.Business;
using DevExpress.Images;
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

    private static void SimgeAta(BarItem item, string yol)
    {
        try
        {
            item.ImageOptions.SvgImage =
                ImageResourceCache.Default.GetSvgImage("svgimages/" + yol)
                ?? ImageResourceCache.Default.GetSvgImage("svgimages/" + yol.Replace(" ", "%20"));
        }
        catch (Exception)
        {
            // Simge bulunamazsa buton simgesiz gösterilir; uygulamanın çalışmasını engellemez.
        }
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
