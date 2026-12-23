using DevExpress.LookAndFeel;
using DevExpress.XtraCharts;
using DevExpress.XtraEditors;
using DevExpress.XtraEditors.Controls;
using SuSporKiralama.Business.Raporlar;
using SuSporKiralama.Entities;
using SuSporKiralama.UI.Altyapi;

namespace SuSporKiralama.UI.Ekranlar;

/// <summary>
/// Yönetici özeti: altı kutucuk ve dört grafik. Tüm sayılar IRaporServisi'nden hazır gelir, ekran yalnızca
/// gösterir. Kutucuk tıklaması olayla bildirilir; hangi ekranın açılacağını ana form bilir.
/// </summary>
public partial class DashboardEkrani : XtraUserControl, IKayitEkrani
{
    private const int OzelAralik = 5; // rgAralik'in son seçeneği; ilk beşi HizliAralik ile aynı sırada

    private readonly FormAcici _formAcici;
    private readonly TimeProvider _zaman;

    // Ekranda görünen verinin aralığı ve kutucukları; PDF ekranla aynı değerleri yazar.
    private TarihAraligi? _aralik;
    private List<(string Baslik, string Deger)> _kutucuklar = [];

    public event Action<KiralamaFiltresi>? KiralamalarIstendi;
    public event Action<EkipmanDurumu>? EkipmanlarIstendi;

    public DashboardEkrani(FormAcici formAcici, TimeProvider zaman)
    {
        _formAcici = formAcici;
        _zaman = zaman;
        InitializeComponent();
        Text = "Dashboard";
        spnYil.Value = _zaman.GetLocalNow().Year;

        // Tema paletinden gelen renkler; Designer bu özel renkleri saklayamaz (bkz. EkipmanEkrani).
        foreach (var kutu in new[] { btnGelir, btnAktif, btnRezervasyon })
            kutu.Appearance.BackColor = DXSkinColors.FillColors.Primary;
        btnGecikmis.Appearance.BackColor = DXSkinColors.FillColors.Danger;
        btnBakimda.Appearance.BackColor = DXSkinColors.FillColors.Warning;
        btnMusait.Appearance.BackColor = DXSkinColors.FillColors.Success;
    }

    public bool IslemGorunur(KayitIslemi islem) => islem is KayitIslemi.Yenile or KayitIslemi.GrafikAktar or KayitIslemi.PdfAktar;

    public void Calistir(KayitIslemi islem)
    {
        switch (islem)
        {
            case KayitIslemi.Yenile: Yenile(); break;
            case KayitIslemi.GrafikAktar: GrafikAktar(); break;
            case KayitIslemi.PdfAktar: PdfAktar(); break;
        }
    }

    /// <summary>Sekme her öne geldiğinde (ilk açılış dahil) veriler yeniden okunur: başka ekranda işlem yapılmış olabilir.</summary>
    public void EkranaDonuldu() => Yenile();

    // --- Veriler ---

    /// <summary>
    /// Hızlı aralık her yenilemede bugüne göre yeniden hesaplanır (ekran gece yarısından sonra da açık kalabilir);
    /// özel aralık tarih kutularından okunur.
    /// </summary>
    private TarihAraligi SeciliAralik() => rgAralik.SelectedIndex == OzelAralik
        ? new TarihAraligi(DateOnly.FromDateTime(dtBaslangic.DateTime), DateOnly.FromDateTime(dtBitis.DateTime))
        : TarihAraligi.Olustur((HizliAralik)rgAralik.SelectedIndex, DateOnly.FromDateTime(_zaman.GetLocalNow().Date));

    // Raporların hepsi okunduktan sonra ekrana basılır; aralık geçersizse eski görünüm bozulmaz.
    private void Yenile() => EkranYardimcisi.Dene(() =>
    {
        var aralik = SeciliAralik();
        var yil = (int)spnYil.Value;
        var (ozet, gunluk, aylik, enCok, doluluk) = _formAcici.Getir((IRaporServisi s) => (
            s.DashboardOzeti(),
            s.GunlukGelirler(aralik.Baslangic, aralik.Bitis),
            s.AylikGelirler(yil),
            s.EnCokKiralananlar(aralik.BaslangicZamani, aralik.BitisZamani, 10),
            s.DolulukOranlari(aralik.Baslangic, aralik.Bitis)));

        dtBaslangic.DateTime = aralik.BaslangicZamani;
        dtBitis.DateTime = aralik.Bitis.ToDateTime(TimeOnly.MinValue);

        _aralik = aralik;
        _kutucuklar = [];
        Kutucuk(btnGelir, "Bugünkü gelir", ozet.BugunkuGelir.ToString("c2"));
        Kutucuk(btnAktif, "Aktif kiralama", ozet.AktifKiralamaSayisi.ToString());
        Kutucuk(btnGecikmis, "Gecikmiş kiralama", ozet.GecikmisKiralamaSayisi.ToString());
        Kutucuk(btnRezervasyon, "Bugünkü rezervasyon", ozet.BugunkuRezervasyonSayisi.ToString());
        Kutucuk(btnBakimda, "Bakımdaki ekipman", ozet.BakimdakiEkipmanSayisi.ToString());
        Kutucuk(btnMusait, "Müsait ekipman", ozet.MusaitEkipmanSayisi.ToString());

        // Gelir ve doluluk raporları boş aralıkta da 0'lı satırlar döndürür; hepsi 0 ise veri yok sayılır.
        Bagla(chartGunluk, gunluk.ConvertAll(GunlukGelirSatiri.Olustur), g => g.Tutar > 0);
        Bagla(chartAylik, aylik.ConvertAll(AylikGelirSatiri.Olustur), a => a.Tutar > 0);
        Bagla(chartEnCok, enCok.ConvertAll(EnCokKiralananSatiri.Olustur), _ => true);
        Bagla(chartDoluluk, doluluk.ConvertAll(DolulukSatiri.Olustur), d => d.Oran > 0);
    });

    private void Kutucuk(SimpleButton kutu, string baslik, string deger)
    {
        kutu.Text = $"<size=+8><b>{deger}</b></size><br>{baslik}";
        kutu.AccessibleName = $"{baslik}: {deger}"; // ekran okuyucu HTML etiketlerini okumasın
        _kutucuklar.Add((baslik, deger));
    }

    // Görünür serisi olmayan ChartControl, boş eksenler yerine Designer'daki EmptyChartText'i gösterir.
    private static void Bagla<T>(ChartControl grafik, List<T> satirlar, Predicate<T> veriVar)
    {
        grafik.DataSource = satirlar;
        grafik.Series[0].Visible = satirlar.Exists(veriVar);
    }

    private void rgAralik_SelectedIndexChanged(object sender, EventArgs e)
    {
        dtBaslangic.Enabled = dtBitis.Enabled = rgAralik.SelectedIndex == OzelAralik;
        Yenile();
    }

    private void Tarih_EditValueChanged(object sender, EventArgs e)
    {
        if (dtBaslangic.Enabled) // hızlı aralıkta kutuları Yenile doldurur
            Yenile();
    }

    private void spnYil_EditValueChanged(object sender, EventArgs e)
    {
        if (IsHandleCreated) // kurucudaki ilk atamada veri okunmaz
            Yenile();
    }

    // --- Dışa aktarma ---

    private ChartControl[] Grafikler => [chartGunluk, chartAylik, chartEnCok, chartDoluluk];

    private void GrafikAktar()
    {
        var grafikler = Grafikler;
        var editor = new ImageComboBoxEdit();
        for (var i = 0; i < grafikler.Length; i++)
            editor.Properties.Items.Add(new ImageComboBoxItem(grafikler[i].Titles[0].Text, (object)i)); // object: (metin, ikon sırası) ile karışmasın
        var cevap = XtraInputBox.Show(new XtraInputBoxArgs(FindForm(),
            "Kaydedilecek grafik:", "Grafiği PNG Kaydet", 0) { Editor = editor });
        if (cevap is not int secilen)
            return; // vazgeçildi

        EkranYardimcisi.DosyayaKaydet("Grafiği PNG Kaydet", "PNG görüntüsü (*.png)|*.png", grafikler[secilen].Titles[0].Text,
            dosya => DashboardCiktisi.PngKaydet(dosya, grafikler[secilen]));
    }

    private void PdfAktar()
    {
        if (_aralik is not { } aralik)
            return; // veriler hiç okunamadı

        EkranYardimcisi.DosyayaKaydet("Dashboard'u PDF Kaydet", "PDF dosyası (*.pdf)|*.pdf", "Dashboard", dosya =>
            DashboardCiktisi.PdfKaydet(dosya, $"Su Sporları Kiralama – Dashboard ({aralik.Baslangic:d} – {aralik.Bitis:d})",
                _kutucuklar, Grafikler));
    }

    // --- Kutucuklar ---

    private void btnGelir_Click(object sender, EventArgs e) => KiralamalarIstendi?.Invoke(KiralamaFiltresi.BugunOdenen);

    private void btnAktif_Click(object sender, EventArgs e) => KiralamalarIstendi?.Invoke(KiralamaFiltresi.Aktif);

    private void btnGecikmis_Click(object sender, EventArgs e) => KiralamalarIstendi?.Invoke(KiralamaFiltresi.Gecikmis);

    private void btnRezervasyon_Click(object sender, EventArgs e) =>
        KiralamalarIstendi?.Invoke(KiralamaFiltresi.BugunkuRezervasyonlar);

    private void btnBakimda_Click(object sender, EventArgs e) => EkipmanlarIstendi?.Invoke(EkipmanDurumu.Bakimda);

    private void btnMusait_Click(object sender, EventArgs e) => EkipmanlarIstendi?.Invoke(EkipmanDurumu.Musait);
}
