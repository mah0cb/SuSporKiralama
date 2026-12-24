using DevExpress.XtraReports.UI;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.Entities;

namespace SuSporKiralama.UI.Raporlar;

/// <summary>
/// Kiralama fişi (A4). Rezervasyon belgesi, teslim fişi ve iade fişi aynı rapordur: ortak bölümler bir kez
/// tasarlanır, duruma özel bantlar burada açılıp kapatılır. Rapor hesap yapmaz, tutarlar hazır gelir.
/// Renkler tasarımda sabittir; koyu temada da çıktı beyaz zeminlidir.
/// </summary>
public partial class KiralamaFisiRaporu : XtraReport
{
    public KiralamaFisiRaporu() => InitializeComponent();

    public void Yukle(KiralamaFisi fis)
    {
        var gorunum = FisGorunumu.Olustur(fis);
        objectDataSource.DataSource = gorunum;
        DisplayName = $"{gorunum.Baslik} {gorunum.FisNo}"; // PDF başlığı ve yazdırma kuyruğundaki ad

        // Hangi bölüm hangi belgede: duruma göre görünürlük yalnızca burada belirlenir.
        var iade = fis.Durum == KiralamaDurumu.Tamamlandi;
        sbGecikme.Visible = fis.Gecikme > TimeSpan.Zero;
        drHasar.Visible = fis.Hasarlar.Count > 0;
        drOdeme.Visible = fis.Odemeler.Count > 0;
        sbTahmini.Visible = fis.UcretTahmini;
        sbIade.Visible = iade;
        sbKurallar.Visible = sbImza.Visible = fis.Durum == KiralamaDurumu.Aktif;
    }
}
