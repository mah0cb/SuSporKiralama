using System.IO;
using DevExpress.Drawing;
using DevExpress.Drawing.Printing;
using DevExpress.Utils.Svg;
using DevExpress.XtraCharts;
using DevExpress.XtraPrinting;
using DevExpress.XtraPrinting.Drawing;

namespace SuSporKiralama.UI.Altyapi;

/// <summary>
/// Dashboard'un dosya çıktıları: tek grafik PNG, tüm dashboard tek sayfa (A4 yatay) PDF. Ekran görüntüsü
/// kullanılmaz; pencere dar, kaydırılmış veya tema koyu olsa da çıktı tam ve açık zeminde okunur olur.
/// </summary>
public static class DashboardCiktisi
{
    // Çizim ölçüleri piksel (96 dpi): A4 yatay 1122 × 793, kenar boşluğu (inçin yüzde biri) 40 düşülünce 1045 × 717.
    private const int Kenar = 40, Genislik = 1040, Aralik = 8;
    private const int KutuUst = 52, KutuYukseklik = 62;
    private const int GrafikUst = KutuUst + KutuYukseklik + Aralik, GrafikYukseklik = 290;
    private const int GrafikGenislik = (Genislik - Aralik) / 2;

    public static void PngKaydet(string dosya, ChartControl grafik)
    {
        using var kopya = Kopya(grafik, new Size(1000, 560)); // penceredeki boyuttan bağımsız
        kopya.ExportToImage(dosya, DXImageFormat.Png);
    }

    public static void PdfKaydet(string dosya, string baslik, IReadOnlyList<(string Baslik, string Deger)> kutucuklar,
        IReadOnlyList<ChartControl> grafikler)
    {
        using var baski = new PrintingSystem();
        using var baglanti = new Link(baski)
        {
            PaperKind = DXPaperKind.A4,
            Landscape = true,
            Margins = new System.Drawing.Printing.Margins(Kenar, Kenar, Kenar, Kenar)
        };
        baglanti.CreateDetailArea += (_, e) =>
        {
            var sayfa = e.Graph;
            sayfa.BackColor = Color.White;
            Yaz(sayfa, baslik, 14, new RectangleF(0, 0, Genislik, 40));

            var kutuGenislik = (Genislik - Aralik * (kutucuklar.Count - 1)) / kutucuklar.Count;
            for (var i = 0; i < kutucuklar.Count; i++)
            {
                var sol = i * (kutuGenislik + Aralik);
                Yaz(sayfa, kutucuklar[i].Deger, 15, new RectangleF(sol, KutuUst, kutuGenislik, 38),
                    BorderSide.Left | BorderSide.Top | BorderSide.Right);
                Yaz(sayfa, kutucuklar[i].Baslik, 9, new RectangleF(sol, KutuUst + 38, kutuGenislik, KutuYukseklik - 38),
                    BorderSide.Left | BorderSide.Bottom | BorderSide.Right);
            }

            for (var i = 0; i < grafikler.Count; i++)
            {
                var alan = new RectangleF(i % 2 * (GrafikGenislik + Aralik), GrafikUst + i / 2 * (GrafikYukseklik + Aralik),
                    GrafikGenislik, GrafikYukseklik);
                sayfa.DrawBrick(new ImageBrick
                {
                    ImageSource = new ImageSource(Vektor(grafikler[i])),
                    SizeMode = ImageSizeMode.Squeeze,
                    Sides = BorderSide.None
                }, alan);
            }
        };
        baglanti.CreateDocument();
        baski.ExportToPdf(dosya);
    }

    private static void Yaz(BrickGraphics sayfa, string metin, float punto, RectangleF alan, BorderSide cerceve = BorderSide.None)
    {
        sayfa.Font = new DXFont("Segoe UI", punto, punto > 10 ? DXFontStyle.Bold : DXFontStyle.Regular);
        sayfa.StringFormat = new BrickStringFormat(DXStringAlignment.Center, DXStringAlignment.Center);
        sayfa.BorderColor = Color.Silver;
        sayfa.DrawString(metin, Color.Black, alan, cerceve);
    }

    private static SvgImage Vektor(ChartControl grafik)
    {
        using var kopya = Kopya(grafik, new Size(GrafikGenislik, GrafikYukseklik));
        using var akis = new MemoryStream();
        kopya.ExportToSvg(akis); // vektör: PDF'te yakınlaştırınca da keskin
        akis.Position = 0;
        return SvgImage.FromStream(akis);
    }

    // Dışa aktarılan kopya; ekrandaki grafik değişmez. "DevExpress Style" her zaman açık renkli bir temadır.
    private static ChartControl Kopya(ChartControl grafik, Size boyut)
    {
        var kopya = (ChartControl)grafik.Clone();
        kopya.LookAndFeel.UseDefaultLookAndFeel = false;
        kopya.LookAndFeel.SetSkinStyle("DevExpress Style");
        kopya.Size = boyut;
        return kopya;
    }
}
