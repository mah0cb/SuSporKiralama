using DevExpress.LookAndFeel;
using DevExpress.Utils;
using DevExpress.XtraEditors;
using DevExpress.XtraGrid;
using DevExpress.XtraGrid.Columns;
using DevExpress.XtraGrid.Views.Base;
using SuSporKiralama.Business.Guvenlik;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.Entities;
using SuSporKiralama.UI.Altyapi;
using SuSporKiralama.UI.Formlar;

namespace SuSporKiralama.UI.Ekranlar;

/// <summary>Listenin hızlı filtresi; sıra, rgFiltre'deki seçeneklerin sırasıyla aynıdır.</summary>
public enum KiralamaFiltresi { Aktif, Gecikmis, BugunkuRezervasyonlar, Rezerve, Tamamlanan, Tumu, BugunOdenen }

/// <summary>
/// Kiralama listesi. Filtreler Business sorgularını çağırır; alt panelde seçili kiralamanın ekipmanları,
/// hasarları ve ödemeleri görünür. İşlemler seçili kiralamanın durumuna göre etkinleşir (IslemEtkin);
/// kuralların kendisi yine Business'ta denetlenir.
/// </summary>
public partial class KiralamaEkrani : XtraUserControl, IKayitEkrani
{
    private readonly FormAcici _formAcici;
    private readonly IYetkiServisi _yetki;
    private readonly TimeProvider _zaman;

    public event EventHandler? IslemlerDegisti;

    public KiralamaEkrani(FormAcici formAcici, IYetkiServisi yetki, TimeProvider zaman)
    {
        _formAcici = formAcici;
        _yetki = yetki;
        _zaman = zaman;
        InitializeComponent();
        Text = "Kiralamalar";

        EkranYardimcisi.ListeHazirla(gridView, DurumaGoreIslem);
        EkranYardimcisi.ListeHazirla(viewEkipmanlar, () => { });
        EkranYardimcisi.ListeHazirla(viewHasarlar, () => { });
        EkranYardimcisi.ListeHazirla(viewOdemeler, () => { });
        RenkleriEkle();

        var bugun = _zaman.GetLocalNow().Date;
        dtBaslangic.DateTime = bugun.AddDays(-30);
        dtBitis.DateTime = bugun;
    }

    public bool IslemGorunur(KayitIslemi islem) => islem switch
    {
        KayitIslemi.YeniKiralama or KayitIslemi.Rezervasyon or KayitIslemi.TeslimEt or KayitIslemi.IadeAl
            or KayitIslemi.IptalEt or KayitIslemi.Fis => _yetki.YetkisiVarMi(Islem.KiralamaIslemleri),
        KayitIslemi.OdemeAl => _yetki.YetkisiVarMi(Islem.OdemeAlma),
        KayitIslemi.Yenile or KayitIslemi.ExcelAktar => true,
        _ => false
    };

    /// <summary>Seçili kiralamanın durumuna uymayan işlemin butonu pasif görünür.</summary>
    public bool IslemEtkin(KayitIslemi islem) => islem switch
    {
        KayitIslemi.TeslimEt or KayitIslemi.IptalEt => Secili?.DurumDegeri == KiralamaDurumu.Rezerve,
        KayitIslemi.IadeAl => Secili?.DurumDegeri == KiralamaDurumu.Aktif,
        KayitIslemi.OdemeAl => Secili?.KalanBorc > 0, // borç yalnızca iadeden sonra oluşur
        KayitIslemi.Fis => Secili is { DurumDegeri: not KiralamaDurumu.IptalEdildi },
        _ => true
    };

    public void Calistir(KayitIslemi islem)
    {
        switch (islem)
        {
            case KayitIslemi.YeniKiralama: KiralamaFormuAc(KiralamaModu.YeniKiralama); break;
            case KayitIslemi.Rezervasyon: KiralamaFormuAc(KiralamaModu.Rezervasyon); break;
            case KayitIslemi.TeslimEt: TeslimEt(); break;
            case KayitIslemi.IadeAl: IadeAl(); break;
            case KayitIslemi.OdemeAl: OdemeAl(); break;
            case KayitIslemi.IptalEt: IptalEt(); break;
            case KayitIslemi.Fis: if (Secili is { } satir) FisGoster(satir.Id); break;
            case KayitIslemi.Yenile: Yenile(); break;
            case KayitIslemi.ExcelAktar: EkranYardimcisi.ExcelAktar(gridControl, "Kiralamalar"); break;
        }
    }

    /// <summary>Verilen filtreyi seçer ve listeyi yeniler; seciliId verilirse o kiralama seçili gelir.</summary>
    public void Goster(KiralamaFiltresi filtre, int? seciliId = null)
    {
        if (rgFiltre.SelectedIndex == (int)filtre)
        {
            Yenile(seciliId);
            return;
        }
        rgFiltre.SelectedIndex = (int)filtre; // değişince liste yenilenir
        if (seciliId is not null)
            Yenile(seciliId);
    }

    private void KiralamaEkrani_Load(object sender, EventArgs e) => Yenile();

    // --- Liste ---

    private KiralamaFiltresi Filtre => (KiralamaFiltresi)rgFiltre.SelectedIndex;

    private KiralamaSatiri? Secili => gridView.GetFocusedRow() as KiralamaSatiri;

    private void Yenile(int? seciliId = null) => EkranYardimcisi.Dene(() =>
    {
        var simdi = _zaman.GetLocalNow().DateTime;
        var satirlar = _formAcici.Getir((IKiralamaServisi s) =>
            FiltreyeGoreGetir(s).ConvertAll(k => KiralamaSatiri.Olustur(k, simdi)));
        EkranYardimcisi.Yukle(gridView, satirlar, seciliId);
        SeciliDegisti();
    });

    private List<Kiralama> FiltreyeGoreGetir(IKiralamaServisi servis) => Filtre switch
    {
        KiralamaFiltresi.Aktif => servis.AktifKiralamalar(),
        KiralamaFiltresi.Gecikmis => servis.GecikmisKiralamalar(),
        KiralamaFiltresi.BugunkuRezervasyonlar => servis.BugunkuRezervasyonlar(),
        KiralamaFiltresi.Rezerve => servis.RezerveKiralamalar(),
        KiralamaFiltresi.Tamamlanan => servis.TamamlananKiralamalar(
            DateOnly.FromDateTime(dtBaslangic.DateTime), DateOnly.FromDateTime(dtBitis.DateTime)),
        KiralamaFiltresi.BugunOdenen => servis.BugunOdemeAlinanlar(),
        _ => servis.TumKiralamalar()
    };

    private void rgFiltre_SelectedIndexChanged(object sender, EventArgs e)
    {
        // Tarih aralığı yalnızca "Tamamlanan" filtresinde kullanılır.
        dtBaslangic.Visible = lblTire.Visible = dtBitis.Visible = Filtre == KiralamaFiltresi.Tamamlanan;
        Yenile();
    }

    private void Tarih_EditValueChanged(object sender, EventArgs e)
    {
        if (dtBitis.Visible) // kurucudaki ilk değer atamasında liste yüklenmez
            Yenile();
    }

    private void gridView_FocusedRowObjectChanged(object sender, FocusedRowObjectChangedEventArgs e) => SeciliDegisti();

    /// <summary>Alt paneli seçili kiralamayla doldurur ve ana forma butonları güncellemesini bildirir.</summary>
    private void SeciliDegisti()
    {
        var satir = Secili;
        gridEkipmanlar.DataSource = satir?.Detaylar;
        gridHasarlar.DataSource = satir?.Hasarlar;
        gridOdemeler.DataSource = satir?.Odemeler;
        tpHasarlar.Text = satir?.Hasarlar.Count > 0 ? $"Hasar Kayıtları ({satir.Hasarlar.Count})" : "Hasar Kayıtları";
        tpOdemeler.Text = satir?.Odemeler.Count > 0 ? $"Ödemeler ({satir.Odemeler.Count})" : "Ödemeler";
        IslemlerDegisti?.Invoke(this, EventArgs.Empty);
    }

    /// <summary>Durum ve kalan borç hücrelerinin renkleri; seçili temanın paletinden gelir (bkz. EkipmanEkrani).</summary>
    private void RenkleriEkle()
    {
        RenkKurali(colDurum, FormatCondition.Equal, Metinler.Ad(KiralamaDurumu.Rezerve), DXSkinColors.FillColors.Primary);
        RenkKurali(colDurum, FormatCondition.Equal, Metinler.Ad(KiralamaDurumu.Aktif), DXSkinColors.FillColors.Success);
        RenkKurali(colDurum, FormatCondition.Equal, KiralamaSatiri.Gecikmis, DXSkinColors.FillColors.Danger);
        RenkKurali(colKalanBorc, FormatCondition.Greater, 0m, DXSkinColors.FillColors.Warning);
    }

    private void RenkKurali(GridColumn sutun, FormatCondition kosul, object deger, Color renk)
    {
        var kural = new FormatConditionRuleValue { Condition = kosul, Value1 = deger };
        kural.Appearance.BackColor = renk;
        kural.Appearance.ForeColor = Color.White;
        kural.Appearance.Options.UseBackColor = true;
        kural.Appearance.Options.UseForeColor = true;
        kural.Appearance.Options.HighPriority = true; // seçili satırın rengi uyarıyı örtmesin
        gridView.FormatRules.Add(new GridFormatRule(kural) { Column = sutun });
    }

    // --- İşlemler ---

    // Çift tıklama: kiralamanın durumuna göre sıradaki işlem.
    private void DurumaGoreIslem()
    {
        KayitIslemi[] siradakiler = [KayitIslemi.TeslimEt, KayitIslemi.IadeAl, KayitIslemi.OdemeAl];
        foreach (var islem in siradakiler)
        {
            if (!IslemGorunur(islem) || !IslemEtkin(islem))
                continue;
            Calistir(islem);
            return;
        }
    }

    /// <summary>Kiralama formunu (verilirse dolu) açar. Kaydedilmeden kapatılırsa false döner.</summary>
    public bool KiralamaFormuAc(KiralamaModu mod, KiralamaOnDoldurma? onDoldurma = null)
    {
        using var form = _formAcici.Olustur<KiralamaFormu>();
        form.Yukle(mod, onDoldurma);
        // Yeni kayıt hangi filtrede görünecekse o açılır ve kayıt seçili gelir.
        if (form.ShowDialog(this) != DialogResult.OK)
            return false;
        Goster(mod == KiralamaModu.Rezervasyon ? KiralamaFiltresi.Rezerve : KiralamaFiltresi.Aktif, form.KayitId);
        FisSor(form.KayitId);
        return true;
    }

    private void TeslimEt()
    {
        if (Secili is not { } satir)
            return;

        // Depozito, teslim anında alınacak güncel tutardır; aynı hesabı TeslimEt de kullanır.
        var depozito = _formAcici.Getir((IKiralamaServisi s) => s.IdIleGetir(satir.Id).AlinacakDepozito);
        if (EkranYardimcisi.Onayla($"{Ozet(satir)}\nAlınacak depozito: {depozito:c2}\n\nEkipmanlar müşteriye teslim edilsin mi?")
            && EkranYardimcisi.Dene(() => _formAcici.Calistir((IKiralamaServisi s) => s.TeslimEt(satir.Id))))
        {
            Yenile();
            FisSor(satir.Id);
        }
    }

    private void IadeAl()
    {
        if (Secili is not { } satir)
            return;

        using var form = _formAcici.Olustur<IadeFormu>();
        if (!EkranYardimcisi.Dene(() => form.Yukle(satir.Id)) || form.ShowDialog(this) != DialogResult.OK)
            return;

        var (iadeEdilen, kalanBorc) = _formAcici.Getir((IKiralamaServisi s) =>
        {
            var kiralama = s.IdIleGetir(satir.Id);
            return (kiralama.IadeEdilenDepozito, kiralama.KalanBorc);
        });
        var sonuc = $"İade alındı.\n\nMüşteriye verilecek depozito: {iadeEdilen:c2}\nKalan borç: {kalanBorc:c2}";
        if (kalanBorc > 0 && IslemGorunur(KayitIslemi.OdemeAl))
        {
            if (EkranYardimcisi.Onayla($"{sonuc}\n\nŞimdi ödeme almak ister misiniz?"))
                OdemeFormuAc(satir.Id);
        }
        else
        {
            XtraMessageBox.Show(this, sonuc, "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        Yenile();
        FisSor(satir.Id); // ödemeden sonra sorulur, alınan ödeme de fişte görünür
    }

    private void OdemeAl()
    {
        if (Secili is { } satir && OdemeFormuAc(satir.Id))
            Yenile();
    }

    private bool OdemeFormuAc(int kiralamaId)
    {
        using var form = _formAcici.Olustur<OdemeFormu>();
        return EkranYardimcisi.Dene(() => form.Yukle(kiralamaId)) && form.ShowDialog(this) == DialogResult.OK;
    }

    private void IptalEt()
    {
        if (Secili is { } satir
            && EkranYardimcisi.Onayla($"{Ozet(satir)}\n\nBu rezervasyon iptal edilsin mi?")
            && EkranYardimcisi.Dene(() => _formAcici.Calistir((IKiralamaServisi s) => s.IptalEt(satir.Id))))
            Yenile();
    }

    // Kiralama, rezervasyon, teslim ve iade başarıyla bitince sorulur.
    private void FisSor(int kiralamaId)
    {
        if (EkranYardimcisi.Onayla("Fiş yazdırılsın mı?"))
            FisGoster(kiralamaId);
    }

    private void FisGoster(int kiralamaId)
    {
        using var form = _formAcici.Olustur<FisOnizlemeFormu>();
        if (EkranYardimcisi.Dene(() => form.Yukle(kiralamaId)))
            form.ShowDialog(this);
    }

    private static string Ozet(KiralamaSatiri satir) =>
        $"Müşteri: {satir.Musteri}\nEkipmanlar: {satir.Ekipmanlar}\n" +
        $"Planlanan aralık: {satir.Baslangic:g} – {satir.PlanlananBitis:g}";
}
