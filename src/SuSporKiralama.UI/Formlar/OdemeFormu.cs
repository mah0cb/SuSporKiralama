using DevExpress.XtraEditors;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.Entities;
using SuSporKiralama.UI.Altyapi;

namespace SuSporKiralama.UI.Formlar;

/// <summary>
/// Tamamlanmış kiralamaya ödeme alma. Tutar kalan borçla dolu gelir, azaltılırsa kısmi ödeme olur.
/// Fazla veya sıfır ödeme gibi kuralları Business denetler; mesajı gösterilir ve form açık kalır.
/// </summary>
public partial class OdemeFormu : XtraForm
{
    private readonly IKiralamaServisi _servis;
    private int _kiralamaId;

    public OdemeFormu(IKiralamaServisi servis)
    {
        _servis = servis;
        InitializeComponent();
        Metinler.Doldur<OdemeTipi>(cmbOdemeTipi);
        cmbOdemeTipi.EditValue = OdemeTipi.Nakit;
    }

    public void Yukle(int kiralamaId)
    {
        var kiralama = _servis.IdIleGetir(kiralamaId);
        _kiralamaId = kiralamaId;
        Text = $"Ödeme Al: Kiralama No {kiralamaId}";
        lblMusteri.Text = kiralama.Musteri.AdSoyad;
        lblEkipmanlar.Text = string.Join(", ", kiralama.Detaylar.Select(d => d.Ekipman.Kod));
        lblToplamUcret.Text = $"{kiralama.ToplamUcret:c2}";
        lblMahsup.Text = kiralama.DepozitoMahsupTutari.ToString("c2");
        lblOdenen.Text = kiralama.OdenenTutar.ToString("c2");
        lblKalanBorc.Text = kiralama.KalanBorc.ToString("c2");
        spnTutar.Value = kiralama.KalanBorc;
    }

    private void btnKaydet_Click(object sender, EventArgs e)
    {
        var aciklama = string.IsNullOrWhiteSpace(txtAciklama.Text) ? null : txtAciklama.Text.Trim();
        if (EkranYardimcisi.Dene(() => _servis.OdemeEkle(_kiralamaId, spnTutar.Value, (OdemeTipi)cmbOdemeTipi.EditValue, aciklama)))
            DialogResult = DialogResult.OK;
    }
}
