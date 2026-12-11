namespace Kredi_Hesaplama.Pages;

// Sayfa 4: RGB Renk Seçici Sayfası
public partial class RenkSeciciPage : ContentPage
{
    private bool _topluGuncelleme;

    public RenkSeciciPage()
    {
        InitializeComponent();
        RengiGuncelle();
    }

    // RGB Slider rengi günceller
    private void OnRenkSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        if (_topluGuncelleme)
            return;

        RengiGuncelle();
    }

    // Slider değerlerini 0-255 aralığında okuyarak
    private void RengiGuncelle()
    {
        int r = Math.Clamp((int)Math.Round(SliderKirmizi.Value), 0, 255);
        int g = Math.Clamp((int)Math.Round(SliderYesil.Value), 0, 255);
        int b = Math.Clamp((int)Math.Round(SliderMavi.Value), 0, 255);

        // Slider yanındaki değer etiketlerini güncelle
        LblKirmizi.Text = r.ToString();
        LblYesil.Text = g.ToString();
        LblMavi.Text = b.ToString();

        // #RRGGBB formatında HEX renk kodunu oluştur
        string renkKodu = $"#{r:X2}{g:X2}{b:X2}";
        LblRenkKodu.Text = renkKodu;

        // Alt renk kutusunu dinamik olarak güncelle
        Color secilenRenk = Color.FromRgb(r, g, b);
        GridRenkAlani.BackgroundColor = secilenRenk;
        BorderRenkAlani.Background = new SolidColorBrush(secilenRenk);
    }

    // Üretilen #RRGGBB renk panosuna kopyalar
    private async void OnKopyalaClicked(object? sender, EventArgs e)
    {
        string renkKodu = LblRenkKodu.Text?.Trim() ?? string.Empty;

        // Validasyon: Renk kodunun #RRGGBB
        if (string.IsNullOrWhiteSpace(renkKodu) || !renkKodu.StartsWith('#') || renkKodu.Length != 7)
        {
            await DisplayAlert("Hata", "Geçerli bir renk kodu oluşturulamadı.", "Tamam");
            return;
        }

        try
        {
            await Clipboard.SetTextAsync(renkKodu);
            await DisplayAlert("Kopyalandı", $"{renkKodu}", "OK");
        }
        catch (Exception ex)
        {
            await DisplayAlert("Hata", $"Panoya kopyalama sırasında hata oluştu: {ex.Message}", "Tamam");
        }
    }

    // 0 ile 255 arasında rastgele RGB değerleri üreterek Slider'lara atar
    private void OnRastgeleRenkClicked(object? sender, EventArgs e)
    {
        _topluGuncelleme = true;
        SliderKirmizi.Value = Random.Shared.Next(0, 256);
        SliderYesil.Value = Random.Shared.Next(0, 256);
        SliderMavi.Value = Random.Shared.Next(0, 256);
        _topluGuncelleme = false;

        RengiGuncelle();
    }
}
