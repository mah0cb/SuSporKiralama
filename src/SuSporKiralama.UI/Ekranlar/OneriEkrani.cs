using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using SuSporKiralama.Business.Oneri;
using SuSporKiralama.Business.Raporlar;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.UI.Altyapi;

namespace SuSporKiralama.UI.Ekranlar;

/// <summary>
/// Yapay zeka destekli ekipman önerisi. İstek arka planda çalışır, sürerken iptal edilebilir. Ekran kayıt
/// yapmaz: onaylanan öneri, kiralama formunu dolu açması için olayla ana forma bildirilir.
/// </summary>
public partial class OneriEkrani : XtraUserControl
{
    private readonly FormAcici _formAcici;
    private readonly IsletmeAyarlari _isletme;
    private readonly TimeProvider _zaman;

    private CancellationTokenSource? _iptal; // yalnızca istek sürerken dolu

    // Gösterilen önerinin isteği ve sonucu. Kiralama bunlarla açılır: öneriden sonra ekrandaki
    // alanlar değiştirilse bile öneri hangi müşteri ve aralık için alındıysa o kullanılır.
    private OneriIstegi? _istek;
    private OneriSonucu? _sonuc;

    /// <summary>"Bu öneriyle kiralama oluştur" tıklandı.</summary>
    public event Action<KiralamaModu, KiralamaOnDoldurma>? KiralamaIstendi;

    public OneriEkrani(FormAcici formAcici, IsletmeAyarlari isletme, UygulamaBilgisi bilgi, TimeProvider zaman)
    {
        _formAcici = formAcici;
        _isletme = isletme;
        _zaman = zaman;
        InitializeComponent();
        Text = "Ekipman Önerisi";

        lblYapayZeka.Text = bilgi.YapayZekaAnahtariVar
            ? $"Yapay zeka: API anahtarı tanımlı ({bilgi.YapayZekaModeli})"
            : "Yapay zeka: API anahtarı tanımlı değil, kural tabanlı öneri kullanılır";
        lblYapayZeka.Appearance.ForeColor = bilgi.YapayZekaAnahtariVar
            ? DXSkinColors.ForeColors.Question
            : DXSkinColors.ForeColors.Warning;
        lblUyari.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
        lblSaglayici.Appearance.ForeColor = Color.White;

        EkranYardimcisi.ListeHazirla(gridView, () => { });
        IstekDurumu(suruyor: false);

        // Sekme veya uygulama kapanırsa süren istek de durur.
        Disposed += (_, _) => _iptal?.Cancel();
    }

    private void OneriEkrani_Load(object sender, EventArgs e)
    {
        MusterileriYukle();
        dtBitis.DateTime = Baslangic.AddHours(2);
    }

    // --- Girdiler ---

    private void MusterileriYukle() => slueMusteri.Properties.DataSource =
        _formAcici.Getir((IMusteriServisi s) => s.AktifMusteriler().ConvertAll(MusteriSatiri.Olustur));

    // Liste her açılışta yenilenir: ekran açıkken eklenen müşteri de görünür.
    private void slueMusteri_QueryPopUp(object sender, System.ComponentModel.CancelEventArgs e) => MusterileriYukle();

    // Saniyeler atılır: editörler dakikaya kadar gösterir.
    private DateTime Simdi
    {
        get
        {
            var an = _zaman.GetLocalNow().DateTime;
            return an.Date.AddHours(an.Hour).AddMinutes(an.Minute);
        }
    }

    // Boş başlangıç "Şimdi" demektir.
    private DateTime Baslangic => dtBaslangic.EditValue is DateTime secilen ? secilen : Simdi;

    private DateTime GunSonu => Baslangic.Date + _isletme.KapanisSaati.ToTimeSpan();

    private void dtBaslangic_EditValueChanged(object sender, EventArgs e)
    {
        if (dtBaslangic.EditValue is DateTime secilen && secilen <= Simdi)
        {
            dtBaslangic.EditValue = null; // geçmişe öneri alınmaz, alan "Şimdi"ye döner
            return;
        }
        if (dtBitis.DateTime <= Baslangic)
            dtBitis.DateTime = Baslangic.AddHours(2);
        btnGunSonu.Enabled = GunSonu > Baslangic;
    }

    private void btn1Saat_Click(object sender, EventArgs e) => dtBitis.DateTime = Baslangic.AddHours(1);

    private void btn2Saat_Click(object sender, EventArgs e) => dtBitis.DateTime = Baslangic.AddHours(2);

    private void btn4Saat_Click(object sender, EventArgs e) => dtBitis.DateTime = Baslangic.AddHours(4);

    private void btnGunSonu_Click(object sender, EventArgs e) => dtBitis.DateTime = GunSonu;

    // --- İstek ---

    private async void btnOneriAl_Click(object sender, EventArgs e)
    {
        if (_iptal is not null)
            return; // aynı anda tek istek

        var istek = new OneriIstegi(txtIhtiyac.Text, Baslangic, dtBitis.DateTime, slueMusteri.EditValue as int?);
        using var iptal = new CancellationTokenSource();
        _iptal = iptal;
        IstekDurumu(suruyor: true);
        lblDurum.Text = "Öneri hazırlanıyor...";
        try
        {
            var sonuc = await _formAcici.GetirAsync((IOneriServisi s) => s.OneriAlAsync(istek, iptal.Token));
            iptal.Token.ThrowIfCancellationRequested(); // yanıtla aynı anda iptal edildiyse sonuç gösterilmez
            _istek = istek;
            _sonuc = sonuc;
            SonucuGoster(sonuc);
            lblDurum.Text = "";
        }
        catch (OperationCanceledException) when (iptal.IsCancellationRequested)
        {
            if (!IsDisposed)
                lblDurum.Text = "Öneri iptal edildi.";
        }
        catch (Exception)
        {
            if (!IsDisposed)
                lblDurum.Text = "";
            throw; // iş kuralı ve beklenmeyen hatalar HataYoneticisi'nde gösterilir
        }
        finally
        {
            _iptal = null;
            if (!IsDisposed)
                IstekDurumu(suruyor: false);
        }
    }

    private void btnIptal_Click(object sender, EventArgs e) => _iptal?.Cancel();

    /// <summary>İstek sürerken girdiler kilitlenir, bekleme göstergesi döner ve İptal açılır.</summary>
    private void IstekDurumu(bool suruyor)
    {
        Control[] girdiler = [slueMusteri, txtIhtiyac, dtBaslangic, dtBitis, btn1Saat, btn2Saat, btn4Saat, btnOneriAl];
        foreach (var girdi in girdiler)
            girdi.Enabled = !suruyor;
        btnGunSonu.Enabled = !suruyor && GunSonu > Baslangic;
        btnIptal.Enabled = suruyor;
        lciBekleme.ContentVisible = suruyor;
        btnKiralamaOlustur.Enabled = !suruyor && _sonuc?.Ekipmanlar.Count > 0;
    }

    // --- Sonuç ---

    private void SonucuGoster(OneriSonucu sonuc)
    {
        lblSaglayici.Text = sonuc.Saglayici;
        // Uyarı varsa yedek (kural tabanlı) öneriye düşülmüştür; öneri yoksa sağlayıcı çağrılmamıştır.
        lblSaglayici.Appearance.BackColor = sonuc.SaglayiciUyarisi is not null || sonuc.Ekipmanlar.Count == 0
            ? DXSkinColors.FillColors.Warning
            : DXSkinColors.FillColors.Success;

        string?[] uyarilar =
        [
            sonuc.SaglayiciUyarisi,
            sonuc.EkipmanYeterli ? null : "Önerilen ekipman yeterli değil; ayrıntısı düzeltmeler listesinde."
        ];
        lblUyari.Text = string.Join(" ", uyarilar.Where(u => u is not null));

        gridControl.DataSource = sonuc.Ekipmanlar.Select(OneriSatiri.Olustur).ToList();
        lblKisi.Text = sonuc.KisiSayisi.ToString();
        lblUcret.Text = sonuc.TahminiToplamUcret.ToString("c2");
        lblDepozito.Text = sonuc.ToplamDepozito.ToString("c2");
        txtAciklama.Text = sonuc.Aciklama;
        txtGuvenlik.Text = sonuc.GuvenlikNotu;
        lstDuzeltmeler.DataSource = sonuc.Duzeltmeler.Count > 0 ? sonuc.Duzeltmeler : ["Düzeltme yapılmadı."];
    }

    private void btnKiralamaOlustur_Click(object sender, EventArgs e)
    {
        if (_istek is not { } istek || _sonuc is not { } sonuc)
            return;

        var mod = istek.Baslangic > Simdi ? KiralamaModu.Rezervasyon : KiralamaModu.YeniKiralama;
        KiralamaIstendi?.Invoke(mod, new KiralamaOnDoldurma(
            sonuc.Ekipmanlar.Select(o => o.Id).ToList(), istek.MusteriId, istek.Baslangic, istek.Bitis));
    }
}
