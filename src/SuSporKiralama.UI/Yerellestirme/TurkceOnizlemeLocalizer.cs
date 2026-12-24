using DevExpress.XtraPrinting.Localization;

namespace SuSporKiralama.UI.Yerellestirme;

/// <summary>
/// Fiş önizlemesi, yazdırma ve PDF kaydetme sırasında DevExpress'in gösterdiği metinler. Kullanılmayan
/// komutların (ör. Excel'e aktarma, filigran) metinleri çevrilmez, base ile İngilizceye düşer.
/// </summary>
internal sealed class TurkceOnizlemeLocalizer : PreviewLocalizer
{
    public override string GetLocalizedString(PreviewStringId id) => id switch
    {
        PreviewStringId.Button_Ok => "Tamam",
        PreviewStringId.Button_Cancel => "İptal",
        PreviewStringId.ScrollingInfo_Page => "Sayfa",
        PreviewStringId.SB_PageOfPages => "Sayfa {0} / {1}",
        PreviewStringId.SB_PageInfo => "{0} / {1}",
        PreviewStringId.SB_TTip_Stop => "Durdur",

        // İlerleme
        PreviewStringId.WaitForm_Caption => "Lütfen Bekleyin",
        PreviewStringId.Msg_Progress_Creating => "Hazırlanıyor",
        PreviewStringId.Msg_Progress_Printing => "Yazdırılıyor",
        PreviewStringId.Msg_Progress_Exporting => "Kaydediliyor",
        PreviewStringId.Msg_CreatingDocument => "Belge hazırlanıyor...",
        PreviewStringId.Msg_ExportingDocument => "Belge kaydediliyor...",

        // Uyarı ve hatalar
        PreviewStringId.Msg_Caption => "Yazdırma",
        PreviewStringId.Msg_ErrorTitle => "Hata",
        PreviewStringId.Msg_CustomDrawWarning => "Uyarı!",
        PreviewStringId.Msg_EmptyDocument => "Belgede sayfa yok.",
        PreviewStringId.Msg_NeedPrinter => "Kurulu yazıcı yok.",
        PreviewStringId.Msg_WrongPrinter => "Yazıcı adı geçersiz. Yazıcı ayarlarını kontrol edin.",
        PreviewStringId.Msg_UnavailableNetPrinter => "Ağ yazıcısına ulaşılamıyor.",
        PreviewStringId.Msg_WrongPrinting => "Belge yazdırılırken hata oluştu.",
        PreviewStringId.Msg_WrongPageSettings => "Yazıcı seçilen kâğıt boyutunu desteklemiyor.\nYine de yazdırılsın mı?",
        PreviewStringId.Msg_PageMarginsWarning => "Bazı kenar boşlukları yazdırılabilir alanın dışında. Devam edilsin mi?",
        PreviewStringId.Msg_IncorrectPageRange => "Sayfa aralığı geçersiz.",
        PreviewStringId.Msg_CannotAccessFile => "\"{0}\" dosyası başka bir programda açık olduğu için kullanılamıyor.",
        PreviewStringId.Msg_FileReadOnly => "\"{0}\" dosyası salt okunur, başka bir ad deneyin.",
        _ => base.GetLocalizedString(id)
    };
}
