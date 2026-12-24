using DevExpress.Dialogs.Core.Localization;

namespace SuSporKiralama.UI.Yerellestirme;

/// <summary>
/// Excel, PNG ve PDF çıktılarında açılan kaydetme penceresinin (XtraSaveFileDialog) metinleri.
/// Klasör ağacının sağ tık menüsü çevrilmez, base ile İngilizceye düşer.
/// </summary>
internal sealed class TurkceDosyaPenceresiLocalizer : DialogsLocalizer
{
    public override string GetLocalizedString(DialogsStringId id) => id switch
    {
        DialogsStringId.OkButtonText => "Tamam",
        DialogsStringId.CancelButtonText => "İptal",
        DialogsStringId.SaveFileDialogOkButtonText => "Kaydet",
        DialogsStringId.SaveFileDialogDefaultTitle => "Farklı Kaydet",
        DialogsStringId.FileNameLabelText => "Dosya adı:",
        DialogsStringId.NewFolderButtonText => "Yeni Klasör",
        DialogsStringId.NewFolderText => "Yeni Klasör",

        // Uyarılar
        DialogsStringId.PromptMessagesCaption => "Kaydetme Onayı",
        DialogsStringId.MessageBoxCaption => "Hata",
        DialogsStringId.OverwritePromptMessage => "{0} zaten var.\nÜzerine yazılsın mı?",
        DialogsStringId.CreatePromptMessage => "{0} yok.\nOluşturulsun mu?",
        DialogsStringId.FileIsReadOnlyMessage => "Bu dosya salt okunur.\nBaşka bir dosya adıyla deneyin.",
        DialogsStringId.InvalidFileNameMessage => "Dosya adı geçersiz.",
        DialogsStringId.InvalidFolderNameMessage => "Klasör adı geçersiz.",
        DialogsStringId.FileNotFoundMessage => "Dosya bulunamadı.\nDosya adını kontrol edip yeniden deneyin.",
        DialogsStringId.PathNotExistsMessage => "Klasör bulunamadı.\nYolu kontrol edip yeniden deneyin.",
        DialogsStringId.PathError_Caption => "Dosya Gezgini",
        DialogsStringId.PathError_MessageFormatString => "'{0}' bulunamadı. Yazımı kontrol edip yeniden deneyin.",
        DialogsStringId.SaveFileDialogFolderWritePermissionMessage =>
            "{0}\nBu konuma kaydetme izniniz yok.\nİzin için yöneticinize başvurun.\n\nBunun yerine {1} klasörüne kaydedilsin mi?",

        // Dosya listesi
        DialogsStringId.DetailsView_NameColumnCaption => "Ad",
        DialogsStringId.DetailsView_DateModifiedColumnCaption => "Değiştirme tarihi",
        DialogsStringId.DetailsView_TypeColumnCaption => "Tür",
        DialogsStringId.DetailsView_SizeColumnCaption => "Boyut",
        DialogsStringId.ExtraLargeViewMode => "Çok büyük simgeler",
        DialogsStringId.LargeViewMode => "Büyük simgeler",
        DialogsStringId.MediumViewMode => "Orta boy simgeler",
        DialogsStringId.SmallViewMode => "Küçük simgeler",
        DialogsStringId.ListViewMode => "Liste",
        DialogsStringId.DetailsViewMode => "Ayrıntılar",
        DialogsStringId.TilesViewMode => "Döşemeler",
        DialogsStringId.ContentViewMode => "İçerik",
        DialogsStringId.ItemsEnumerationViewText => "Yükleniyor...",
        DialogsStringId.EmptyViewText => "Bu klasör boş.",

        _ => base.GetLocalizedString(id)
    };
}
