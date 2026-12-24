using DevExpress.Images;
using DevExpress.XtraBars;
using DevExpress.XtraBars.Ribbon;
using DevExpress.XtraPrinting;
using DevExpress.XtraReports.UI;
using SuSporKiralama.Business.Servisler;
using SuSporKiralama.UI.Altyapi;
using SuSporKiralama.UI.Raporlar;

namespace SuSporKiralama.UI.Formlar;

/// <summary>
/// Kiralama fişinin önizlemesi: yazdırma, PDF kaydetme ve yakınlaştırma. DevExpress'in hazır önizleme
/// penceresi yerine yalnızca gereken komutları içeren kısa bir Ribbon kullanılır.
/// </summary>
public partial class FisOnizlemeFormu : RibbonForm
{
    private readonly IFisServisi _fisServisi;
    private readonly KiralamaFisiRaporu _rapor = new();

    public FisOnizlemeFormu(IFisServisi fisServisi)
    {
        _fisServisi = fisServisi;
        InitializeComponent();
        Disposed += (_, _) => _rapor.Dispose();

        (BarButtonItem Buton, string Ikon)[] ikonlar =
        [
            (btnYazdir, "svgimages/print/print.svg"),
            (btnPdfKaydet, "svgimages/export/exporttopdf.svg"),
            (btnYakinlastir, "svgimages/zoom/zoomin.svg"),
            (btnUzaklastir, "svgimages/zoom/zoomout.svg"),
            (btnSayfaGenisligi, "svgimages/diagramicons/fittowidth.svg"),
            (btnTumSayfa, "svgimages/outlook%20inspired/fittopage.svg"),
            (btnKapat, "svgimages/xaf/action_close.svg")
        ];
        foreach (var (buton, ikon) in ikonlar)
            buton.ImageOptions.SvgImage = ImageResourceCache.Default.GetSvgImage(ikon);
    }

    /// <summary>Kiralamanın o anki durumuna uygun fişi hazırlar. İptal edilmiş kiralamada iş kuralı hatası verir.</summary>
    public void Yukle(int kiralamaId)
    {
        _rapor.Yukle(_fisServisi.FisGetir(kiralamaId));
        _rapor.CreateDocument();
        documentViewer.DocumentSource = _rapor;
        Text = _rapor.DisplayName;
    }

    // Pencere boyutu belli olduktan sonra: fiş yatayda pencereyi doldurur, yazılar okunur.
    private void FisOnizlemeFormu_Shown(object sender, EventArgs e) =>
        documentViewer.ExecCommand(PrintingSystemCommand.ZoomToPageWidth);

    // DevExpress'in yazdırma penceresi Türkçeleştirilemediği için Windows'un kendi penceresi kullanılır;
    // seçilen yazıcı ve kopya sayısı aynı PrinterSettings nesnesine yazılır.
    private void btnYazdir_ItemClick(object sender, ItemClickEventArgs e)
    {
        using var yazdirici = new ReportPrintTool(_rapor);
        using var dialog = new PrintDialog { PrinterSettings = yazdirici.PrinterSettings };
        if (dialog.ShowDialog(this) == DialogResult.OK)
            yazdirici.Print();
    }

    private void btnPdfKaydet_ItemClick(object sender, ItemClickEventArgs e) =>
        EkranYardimcisi.DosyayaKaydet("PDF Kaydet", "PDF dosyası (*.pdf)|*.pdf", _rapor.DisplayName,
            dosya => _rapor.ExportToPdf(dosya));

    private void btnYakinlastir_ItemClick(object sender, ItemClickEventArgs e) => documentViewer.ZoomIn();

    private void btnUzaklastir_ItemClick(object sender, ItemClickEventArgs e) => documentViewer.ZoomOut();

    private void btnSayfaGenisligi_ItemClick(object sender, ItemClickEventArgs e) =>
        documentViewer.ExecCommand(PrintingSystemCommand.ZoomToPageWidth);

    private void btnTumSayfa_ItemClick(object sender, ItemClickEventArgs e) =>
        documentViewer.ExecCommand(PrintingSystemCommand.ZoomToWholePage);

    private void btnKapat_ItemClick(object sender, ItemClickEventArgs e) => Close();
}
