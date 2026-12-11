using System.Globalization;

namespace Kredi_Hesaplama.Pages;

// Sayfa 2: Kredi Hesaplama Sayfası
public partial class KrediHesaplamaPage : ContentPage
{
    private int _secilenVade = 12;

    public KrediHesaplamaPage()
    {
        InitializeComponent();
    }

    // Kredi türü seçildiğin
    private void OnKrediTuruChanged(object? sender, EventArgs e)
    {
        LblPickerPlaceholder.IsVisible = PickerKrediTuru.SelectedIndex < 0;
    }

    private void OnVadeValueChanged(object? sender, ValueChangedEventArgs e)
    {
        _secilenVade = Math.Max(1, (int)Math.Round(e.NewValue));
        LblVade.Text = $"{_secilenVade} Ay";
    }

    // Hesapla butonuna basıldığında girişleri doğrular ve kredi hesabını yapar
    private async void OnHesaplaClicked(object? sender, EventArgs e)
    {
        // 1. Kredi Türü Validasyonu
        if (PickerKrediTuru.SelectedItem is not string krediTuru)
        {
            await DisplayAlert("Hatalı Giriş", "Lütfen bir kredi türü seçiniz.", "Tamam");
            return;
        }

        // 2. Kredi Tutarı Validasyonu
        if (!ValidationHelper.TryParsePositiveDouble(EntryTutar.Text, out double tutar) || tutar <= 0)
        {
            await DisplayAlert("Hatalı Giriş", "Lütfen 0'dan büyük, geçerli bir kredi tutarı giriniz.", "Tamam");
            return;
        }

        if (tutar > 100_000_000)
        {
            await DisplayAlert("Hatalı Giriş", "Kredi tutarı en fazla 100.000.000 TL olabilir.", "Tamam");
            return;
        }

        // 3. Faiz Oranı Validasyonu
        if (!ValidationHelper.TryParsePositiveDouble(EntryFaizOrani.Text, out double oran) || oran <= 0)
        {
            await DisplayAlert("Hatalı Giriş", "Lütfen 0'dan büyük, geçerli bir faiz oranı (%) giriniz.", "Tamam");
            return;
        }

        if (oran > 100)
        {
            await DisplayAlert("Hatalı Giriş", "Faiz oranı %100'den büyük olamaz.", "Tamam");
            return;
        }

        // 4. Vade Validasyonu
        int vade = _secilenVade;
        if (vade < 1 || vade > 120)
        {
            await DisplayAlert("Hatalı Giriş", "Vade 1 ile 120 ay arasında olmalıdır.", "Tamam");
            return;
        }

        // 5. Kredi türüne göre KKDF ve BSMV oranlarını belirle
        var (kkdf, bsmv) = VergiOranlariniGetir(krediTuru);

        // Brüt faiz formülü: ((Oran + (Oran * BSMV) + (Oran * KKDF)) / 100)
        double brutFaiz = (oran + (oran * bsmv) + (oran * kkdf)) / 100.0;

        // Aylık taksit, toplam ödeme ve toplam faiz hesaplaması
        double ustCarpan = Math.Pow(1 + brutFaiz, vade);
        double taksit = ((ustCarpan * brutFaiz) / (ustCarpan - 1)) * tutar;
        double toplamOdeme = taksit * vade;
        double toplamFaiz = toplamOdeme - tutar;

        // Sonuçları etiketlere yazdır
        var trCulture = new CultureInfo("tr-TR");
        LblAylikTaksit.Text = $"{taksit.ToString("N2", trCulture)} ₺";
        LblToplamOdeme.Text = $"{toplamOdeme.ToString("N2", trCulture)} ₺";
        LblToplamFaiz.Text = $"{toplamFaiz.ToString("N2", trCulture)} ₺";
    }

    // Seçilen kredi türüne göre (KKDF, BSMV) oranlarını döndürür
    private static (double kkdf, double bsmv) VergiOranlariniGetir(string krediTuru)
    {
        return krediTuru switch
        {
            "İhtiyaç Kredisi" => (0.15, 0.10),
            "Konut Kredisi" => (0.00, 0.00),
            "Taşıt Kredisi" => (0.15, 0.05),
            "Ticari Kredisi" => (0.00, 0.05),
            _ => (0.00, 0.00)
        };
    }
}
