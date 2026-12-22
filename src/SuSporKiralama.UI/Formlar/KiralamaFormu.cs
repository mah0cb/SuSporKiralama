using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using DevExpress.XtraLayout.Utils;
using SuSporKiralama.Business.Guvenlik;
using SuSporKiralama.Business.Istisnalar;
using SuSporKiralama.Business.Raporlar;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.Entities.Soyut;
using SuSporKiralama.UI.Altyapi;
using SuSporKiralama.UI.Ekranlar;

namespace SuSporKiralama.UI.Formlar;

/// <summary>
/// Yeni kiralama (başlangıç şimdi) ve rezervasyon (başlangıç gelecekte) için ortak form. Müsait ekipmanlar,
/// tahmini ücret ve depozito Business'tan gelir; form yalnızca seçimi tutar ve sonucu gösterir.
/// İş kuralı hatasında form açık kalır, girilenler korunur.
/// </summary>
public partial class KiralamaFormu : XtraForm
{
    private readonly IKiralamaServisi _kiralamaServisi;
    private readonly IMusaitlikServisi _musaitlikServisi;
    private readonly IMusteriServisi _musteriServisi;
    private readonly IEkipmanServisi _ekipmanServisi;
    private readonly FormAcici _formAcici;
    private readonly IsletmeAyarlari _isletme;
    private readonly TimeProvider _zaman;

    private KiralamaModu _mod;
    private bool _yukleniyor = true; // ilk değerler atanırken liste ve özet hesaplanmaz

    /// <summary>Kaydedilen kiralamanın Id'si; liste bu kaydı seçili getirir.</summary>
    public int KayitId { get; private set; }

    public KiralamaFormu(IKiralamaServisi kiralamaServisi, IMusaitlikServisi musaitlikServisi,
        IMusteriServisi musteriServisi, IEkipmanServisi ekipmanServisi, IYetkiServisi yetki, FormAcici formAcici,
        IsletmeAyarlari isletme, TimeProvider zaman)
    {
        _kiralamaServisi = kiralamaServisi;
        _musaitlikServisi = musaitlikServisi;
        _musteriServisi = musteriServisi;
        _ekipmanServisi = ekipmanServisi;
        _formAcici = formAcici;
        _isletme = isletme;
        _zaman = zaman;
        InitializeComponent();
        lblUyari.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
        lciYeniMusteri.Visibility = yetki.YetkisiVarMi(Islem.MusteriIslemleri) ? LayoutVisibility.Always : LayoutVisibility.Never;
    }

    /// <summary>
    /// Formu verilen modda hazırlar. onDoldurma verilirse müşteri, aralık ve ekipmanlar dolu gelir
    /// (yeni kiralamada başlangıç her zaman şimdidir, verilen başlangıç kullanılmaz).
    /// </summary>
    public void Yukle(KiralamaModu mod, KiralamaOnDoldurma? onDoldurma = null)
    {
        _mod = mod;
        Text = mod == KiralamaModu.Rezervasyon ? "Yeni Rezervasyon" : "Yeni Kiralama";
        MusterileriYukle(onDoldurma?.MusteriId);

        if (mod == KiralamaModu.Rezervasyon)
        {
            var simdi = Simdi;
            dtBaslangic.DateTime = onDoldurma?.Baslangic ?? simdi.Date.AddHours(simdi.Hour + 1); // sonraki saat başı
        }
        else
        {
            dtBaslangic.Enabled = false; // boş alanda "Şimdi" yazar
        }
        dtBitis.DateTime = onDoldurma?.PlanlananBitis ?? Baslangic.AddHours(1);

        _yukleniyor = false;
        AraligiUygula(onDoldurma?.EkipmanIdleri ?? []);
    }

    // Saniyeler atılır: editörler dakikaya kadar gösterir.
    private DateTime Simdi
    {
        get
        {
            var an = _zaman.GetLocalNow().DateTime;
            return an.Date.AddHours(an.Hour).AddMinutes(an.Minute);
        }
    }

    private DateTime Baslangic => _mod == KiralamaModu.Rezervasyon ? dtBaslangic.DateTime : Simdi;

    // --- Müşteri ---

    private void MusterileriYukle(int? seciliId)
    {
        slueMusteri.Properties.DataSource = _musteriServisi.AktifMusteriler().ConvertAll(MusteriSatiri.Olustur);
        slueMusteri.EditValue = seciliId;
    }

    private void btnYeniMusteri_Click(object sender, EventArgs e)
    {
        using var form = _formAcici.Olustur<MusteriFormu>();
        form.Yukle(null);
        if (form.ShowDialog(this) == DialogResult.OK)
            MusterileriYukle(form.KayitId);
    }

    // --- Zaman ---

    private void Zaman_EditValueChanged(object sender, EventArgs e)
    {
        if (_yukleniyor)
            return;

        // Başlangıç ileri alınıp bitişi geçtiyse bitiş de birlikte kayar.
        if (sender == dtBaslangic && dtBitis.DateTime <= dtBaslangic.DateTime)
        {
            _yukleniyor = true;
            dtBitis.DateTime = dtBaslangic.DateTime.AddHours(1);
            _yukleniyor = false;
        }
        AraligiUygula(SeciliIdler());
    }

    private void btn1Saat_Click(object sender, EventArgs e) => dtBitis.DateTime = Baslangic.AddHours(1);

    private void btn2Saat_Click(object sender, EventArgs e) => dtBitis.DateTime = Baslangic.AddHours(2);

    private void btn4Saat_Click(object sender, EventArgs e) => dtBitis.DateTime = Baslangic.AddHours(4);

    private void btnGunSonu_Click(object sender, EventArgs e) => dtBitis.DateTime = GunSonu;

    private DateTime GunSonu => Baslangic.Date + _isletme.KapanisSaati.ToTimeSpan();

    // --- Ekipman seçimi ---

    private List<int> SeciliIdler() =>
        gridControl.DataSource is List<MusaitEkipmanSatiri> satirlar
            ? satirlar.FindAll(s => s.Secili).ConvertAll(s => s.Id)
            : [];

    /// <summary>
    /// Aralıkta müsait ekipmanları yükler ve verilen seçimi yeniden uygular. Artık müsait olmayanlar
    /// kullanıcıya bildirilip seçimden çıkarılır. Aralık geçersizse liste ve seçim olduğu gibi kalır.
    /// </summary>
    private void AraligiUygula(IReadOnlyCollection<int> secilecekler)
    {
        btnGunSonu.Enabled = GunSonu > Baslangic;

        List<Ekipman> musaitler;
        try
        {
            musaitler = _musaitlikServisi.MusaitEkipmanlariGetir<Ekipman>(Baslangic, dtBitis.DateTime);
        }
        catch (DogrulamaException)
        {
            OzetiGuncelle(); // aynı aralık hatasını özet alanında gösterir
            return;
        }

        var satirlar = musaitler.ConvertAll(MusaitEkipmanSatiri.Olustur);
        var cikarilanlar = new List<string>();
        foreach (var id in secilecekler)
        {
            if (satirlar.Find(s => s.Id == id) is { } satir)
                satir.Secili = true;
            else
                cikarilanlar.Add(_ekipmanServisi.IdIleGetir(id).Kod);
        }
        gridControl.DataSource = satirlar;
        OzetiGuncelle();

        if (cikarilanlar.Count > 0)
            XtraMessageBox.Show(this, $"Seçilen aralıkta müsait olmadığı için seçimden çıkarıldı: {string.Join(", ", cikarilanlar)}",
                "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
    }

    // İşaret kutusu satırın Secili alanına yazar (CheckBoxSelectorField); özet buna göre yenilenir.
    private void gridView_SelectionChanged(object sender, DevExpress.Data.SelectionChangedEventArgs e)
    {
        if (!_yukleniyor)
            OzetiGuncelle();
    }

    // --- Özet ---

    private void OzetiGuncelle()
    {
        var idler = SeciliIdler();
        lblSecilenler.Text = idler.Count == 0
            ? "Henüz ekipman seçilmedi."
            : string.Join(", ", ((List<MusaitEkipmanSatiri>)gridControl.DataSource).FindAll(s => s.Secili).ConvertAll(s => s.Kod));

        try
        {
            var onizleme = _kiralamaServisi.KiralamaOnizle(idler,
                _mod == KiralamaModu.Rezervasyon ? dtBaslangic.DateTime : null, dtBitis.DateTime);
            lblSure.Text = Metinler.Sure(dtBitis.DateTime - Baslangic);
            lblUcret.Text = onizleme.TahminiUcret.ToString("c2");
            lblDepozito.Text = onizleme.ToplamDepozito.ToString("c2");
            lblUyari.Text = onizleme.YelekYetersiz
                ? $"Seçilen tekneler en fazla {onizleme.KisiKapasitesi} kişi taşır, {onizleme.YelekSayisi} can yeleği seçildi. " +
                  "Her kişiye bir can yeleği verilmelidir."
                : "";
        }
        catch (DogrulamaException hata)
        {
            lblSure.Text = lblUcret.Text = lblDepozito.Text = "–";
            lblUyari.Text = hata.Message;
        }
    }

    // --- Kaydet ---

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        if (!dxValidationProvider.Validate())
            return;
        if (EkranYardimcisi.Dene(Kaydet))
            DialogResult = DialogResult.OK;
    }

    private void Kaydet()
    {
        var musteriId = (int)slueMusteri.EditValue;
        var kiralama = _mod == KiralamaModu.Rezervasyon
            ? _kiralamaServisi.RezervasyonOlustur(musteriId, SeciliIdler(), dtBaslangic.DateTime, dtBitis.DateTime)
            : _kiralamaServisi.KiralamaBaslat(musteriId, SeciliIdler(), dtBitis.DateTime);
        KayitId = kiralama.Id;
    }
}
