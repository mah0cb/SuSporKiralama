using System.ComponentModel;
using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using SuSporKiralama.Business.Istisnalar;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.UI.Altyapi;
using SuSporKiralama.UI.Ekranlar;

namespace SuSporKiralama.UI.Formlar;

/// <summary>
/// İade alma. Her ekipman satırında hasar işaretlenebilir; alttaki tutarlar IadeOnizle'den gelir ve
/// IadeAl ile aynı hesaptır. Süre ilerlediği için önizleme 30 saniyede bir de yenilenir.
/// </summary>
public partial class IadeFormu : XtraForm
{
    private readonly IKiralamaServisi _servis;
    private int _kiralamaId;
    private List<IadeSatiri> _satirlar = [];

    public IadeFormu(IKiralamaServisi servis)
    {
        _servis = servis;
        InitializeComponent();
        lblGecikme.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
        lblHata.Appearance.ForeColor = DXSkinColors.ForeColors.Critical;
    }

    public void Yukle(int kiralamaId)
    {
        var kiralama = _servis.IdIleGetir(kiralamaId);
        _kiralamaId = kiralamaId;
        Text = $"İade Al: Kiralama No {kiralamaId}";
        lblMusteri.Text = kiralama.Musteri.AdSoyad;
        lblBaslangic.Text = kiralama.BaslangicZamani.ToString("g");
        lblPlanlananBitis.Text = kiralama.PlanlananBitisZamani.ToString("g");

        _satirlar = kiralama.Detaylar.Select(IadeSatiri.Olustur).ToList();
        gridControl.DataSource = _satirlar;
        Onizle();
        timerOnizleme.Start();
    }

    // --- Hasar girişi ---

    // Açıklama ve bedel yalnızca hasarlı işaretlenen satırda düzenlenir.
    private void gridView_ShowingEditor(object sender, CancelEventArgs e)
    {
        if (gridView.FocusedColumn != colHasarli && gridView.GetFocusedRow() is IadeSatiri { Hasarli: false })
            e.Cancel = true;
    }

    // İşaret ve bedel, hücreden çıkmayı beklemeden satıra yazılır; önizleme hemen yenilenir.
    private void HucreEditoru_EditValueChanged(object sender, EventArgs e) => gridView.PostEditor();

    private void gridView_CellValueChanged(object sender, DevExpress.XtraGrid.Views.Base.CellValueChangedEventArgs e) => Onizle();

    private List<HasarBilgisi> Hasarlar() =>
        _satirlar.FindAll(s => s.Hasarli).ConvertAll(s => new HasarBilgisi(s.KiralamaDetayId, s.Aciklama ?? "", s.Bedel ?? 0));

    // --- Önizleme ---

    private void timerOnizleme_Tick(object sender, EventArgs e)
    {
        // Beklenmeyen hatada (ör. veritabanı bağlantısı koptu) zamanlayıcı durmuş kalır;
        // yoksa her 30 saniyede üst üste yeni bir hata penceresi açılırdı.
        timerOnizleme.Stop();
        Onizle();
        timerOnizleme.Start();
    }

    private void Onizle()
    {
        // Açıklama tutarı etkilemez; henüz yazılmadıysa hesap beklemesin diye yer tutucu gönderilir.
        // Kaydederken gerçek açıklama zorunludur.
        var hasarlar = Hasarlar().ConvertAll(h => string.IsNullOrWhiteSpace(h.Aciklama) ? h with { Aciklama = "-" } : h);
        try
        {
            var onizleme = _servis.IadeOnizle(_kiralamaId, hasarlar);
            lblSure.Text = Metinler.Sure(onizleme.Sure);
            lblGecikme.Text = onizleme.Gecikme > TimeSpan.Zero ? Metinler.Sure(onizleme.Gecikme) : "Yok";
            lblGecikme.Appearance.Options.UseForeColor = onizleme.Gecikme > TimeSpan.Zero;
            lblKiralamaUcreti.Text = onizleme.KiralamaUcreti.ToString("c2");
            lblHasarToplami.Text = onizleme.HasarToplami.ToString("c2");
            lblDepozito.Text = onizleme.DepozitoTutari.ToString("c2");
            lblMahsup.Text = onizleme.DepozitoMahsubu.ToString("c2");
            lblIadeEdilecek.Text = onizleme.IadeEdilecekDepozito.ToString("c2");
            lblOdenecek.Text = onizleme.OdenecekTutar.ToString("c2");
            lblHata.Text = "";

            foreach (var sonuc in onizleme.Satirlar)
            {
                var sira = _satirlar.FindIndex(s => s.KiralamaDetayId == sonuc.KiralamaDetayId);
                _satirlar[sira].Ucret = sonuc.Ucret;
                _satirlar[sira].YeniDurum = Metinler.Ad(sonuc.YeniDurum);

                // Yalnızca bu iki hücre yenilenir. Tüm grid yenilenseydi kullanıcı açıklama yazarken
                // açık olan hücre editörü kapanır, yazdığı kaybolurdu.
                var satir = gridView.GetRowHandle(sira);
                gridView.RefreshRowCell(satir, colUcret);
                gridView.RefreshRowCell(satir, colYeniDurum);
            }
        }
        catch (IsKuraliException hata)
        {
            // Zamanlayıcıdan da çağrıldığı için mesaj kutusu açılmaz (ör. bilgisayar saati geri alınmış).
            lblHata.Text = hata.Message;
        }
    }

    // --- Kaydet ---

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        gridView.CloseEditor();
        gridView.UpdateCurrentRow();
        if (HasarlarTam() && EkranYardimcisi.Dene(() => _servis.IadeAl(_kiralamaId, Hasarlar())))
            DialogResult = DialogResult.OK;
    }

    // Bedel bilerek 0 yazılabilir (bedelsiz hasar), ama boş bırakılamaz.
    private bool HasarlarTam()
    {
        var eksik = _satirlar.FindIndex(s => s.Hasarli && (string.IsNullOrWhiteSpace(s.Aciklama) || s.Bedel is null));
        if (eksik < 0)
            return true;

        var satir = _satirlar[eksik];
        XtraMessageBox.Show(this, $"{satir.Kod} hasarlı işaretlendi; hasar açıklaması ve bedeli girilmelidir.", "Uyarı",
            MessageBoxButtons.OK, MessageBoxIcon.Warning);
        gridView.FocusedRowHandle = gridView.GetRowHandle(eksik);
        gridView.FocusedColumn = string.IsNullOrWhiteSpace(satir.Aciklama) ? colAciklama : colBedel;
        return false;
    }
}
