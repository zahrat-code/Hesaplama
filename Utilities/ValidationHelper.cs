using System.Globalization;

namespace Kredi_Hesaplama.Utilities;

/// <summary>
/// Sayfalar arası ortak sayısal giriş doğrulama ve dönüştürme yardımcı sınıfı.
/// </summary>
public static class ValidationHelper
{
    /// <summary>
    /// Kullanıcının nokta (.) veya virgül (,) ile girdiği ondalıklı sayıyı güvenli biçimde double türüne dönüştürür.
    /// </summary>
    /// <param name="giris">Kullanıcının girdiği metin.</param>
    /// <param name="sonuc">Dönüştürülen sayısal değer.</param>
    /// <returns>Dönüşüm başarılıysa true, aksi halde false.</returns>
    public static bool TryParsePositiveDouble(string? giris, out double sonuc)
    {
        sonuc = 0;

        if (string.IsNullOrWhiteSpace(giris))
            return false;

        // Boşlukları temizle ve virgülü noktaya çevirerek standart ondalık ayracı kullan
        string temizGiris = giris.Trim().Replace(" ", string.Empty);

        // Hem nokta hem virgül varsa son görülen ayracı ondalık olarak kabul et
        int sonNokta = temizGiris.LastIndexOf('.');
        int sonVirgul = temizGiris.LastIndexOf(',');

        if (sonNokta >= 0 && sonVirgul >= 0)
        {
            if (sonVirgul > sonNokta)
            {
                // Örn: 10.000,50 -> 10000.50
                temizGiris = temizGiris.Replace(".", string.Empty).Replace(',', '.');
            }
            else
            {
                // Örn: 10,000.50 -> 10000.50
                temizGiris = temizGiris.Replace(",", string.Empty);
            }
        }
        else if (sonVirgul >= 0)
        {
            temizGiris = temizGiris.Replace(',', '.');
        }

        if (!double.TryParse(temizGiris, NumberStyles.Float, CultureInfo.InvariantCulture, out double deger))
            return false;

        if (double.IsNaN(deger) || double.IsInfinity(deger))
            return false;

        sonuc = deger;
        return true;
    }
}

