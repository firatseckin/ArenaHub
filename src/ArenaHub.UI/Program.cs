using DevExpress.LookAndFeel;

namespace ArenaHub.UI;

static class Program
{
    /// <summary>
    ///  Uygulamanın giriş noktası.
    /// </summary>
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Varsayılan tema: WXI - Darkness (koyu, e-spor havasına uygun).
        // Kullanıcı Ribbon'daki "Görünüm" sekmesinden temayı değiştirebilir.
        UserLookAndFeel.Default.SetSkinStyle(SkinStyle.WXI, SkinSvgPalette.WXI.Darkness);

        Application.Run(new AnaForm());
    }
}
