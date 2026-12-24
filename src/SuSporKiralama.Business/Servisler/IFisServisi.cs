namespace SuSporKiralama.Business.Servisler;

public interface IFisServisi
{
    /// <summary>
    /// Kiralamanın o anki durumuna uygun fiş verisi; hiçbir şey kaydedilmez. KiralamaIslemleri yetkisi
    /// gerekir. İptal edilmiş kiralamanın fişi yoktur.
    /// </summary>
    KiralamaFisi FisGetir(int kiralamaId);
}
