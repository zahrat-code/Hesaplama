using System.Globalization;

namespace Kredi_Hesaplama.Pages;

// Sayfa 3: Vücut Kitle İndeksi (VKİ) Hesaplama Sayfası
public partial class VkiHesaplamaPage : ContentPage
{
    // Slider ve Entry senkronizasyonunda sonsuz döngüyü önlemek için bayrak
    private bool _senkronizeEdiliyor;

    public VkiHesaplamaPage()
    {
        InitializeComponent();
        VkiHesapla(70.0, 170.0);
    }

    // Kilo ve VKİ sonucunu günceller
    private void OnKiloSliderChanged(object? sender, ValueChangedEventArgs e)
    {
        if (_senkronizeEdiliyor)
            return;

        double kilo = Math.Round(e.NewValue, 1);
        _senkronizeEdiliyor = true;
        EntryKilo.Text = kilo.ToString("0.0", CultureInfo.InvariantCulture);
        LblKilo.Text = $"Seçilen Kilo: {kilo.ToString("0.0", CultureInfo.InvariantCulture)} kg";
        _senkronizeEdiliyor = false;

        HataGizle();
        VkiHesapla(kilo, Math.Round(SliderBoy.Value, 1));
    }

    /// Boy  ve VKİ sonucunu günceller
    private void OnBoySliderChanged(object? sender, ValueChangedEventArgs e)
    {
        if (_senkronizeEdiliyor)
            return;

        double boy = Math.Round(e.NewValue, 1);
        _senkronizeEdiliyor = true;
        EntryBoy.Text = boy.ToString("0.0", CultureInfo.InvariantCulture);
        LblBoy.Text = $"Seçilen Boy: {boy.ToString("0.0", CultureInfo.InvariantCulture)} cm";
        _senkronizeEdiliyor = false;

        HataGizle();
        VkiHesapla(Math.Round(SliderKilo.Value, 1), boy);
    }


    private void OnKiloEntryChanged(object? sender, TextChangedEventArgs e)
    {
        if (_senkronizeEdiliyor)
            return;

        if (!ValidationHelper.TryParsePositiveDouble(e.NewTextValue, out double kilo) || kilo < 20 || kilo > 250)
        {
            HataGoster("Kilo değeri 20 ile 250 kg arasında geçerli bir sayı olmalıdır.");
            return;
        }

        HataGizle();
        _senkronizeEdiliyor = true;
        SliderKilo.Value = kilo;
        LblKilo.Text = $"Seçilen Kilo: {kilo.ToString("0.0", CultureInfo.InvariantCulture)} kg";
        _senkronizeEdiliyor = false;

        VkiHesapla(kilo, Math.Round(SliderBoy.Value, 1));
    }


    private void OnBoyEntryChanged(object? sender, TextChangedEventArgs e)
    {
        if (_senkronizeEdiliyor)
            return;

        if (!ValidationHelper.TryParsePositiveDouble(e.NewTextValue, out double boy) || boy < 50 || boy > 250)
        {
            HataGoster("Boy değeri 50 ile 250 cm arasında geçerli bir sayı olmalıdır.");
            return;
        }

        HataGizle();
        _senkronizeEdiliyor = true;
        SliderBoy.Value = boy;
        LblBoy.Text = $"Seçilen Boy: {boy.ToString("0.0", CultureInfo.InvariantCulture)} cm";
        _senkronizeEdiliyor = false;

        VkiHesapla(Math.Round(SliderKilo.Value, 1), boy);
    }

    // Verilen kilo ve boy değerlerine göre VKİ değerini ve sağlık kategorisini hesaplar
    private void VkiHesapla(double kiloKg, double boyCm)
    {
        if (kiloKg <= 0 || boyCm <= 0)
        {
            HataGoster("Kilo ve boy değerleri 0'dan büyük olmalıdır.");
            return;
        }

        double boyMetre = boyCm / 100.0;
        double vki = kiloKg / (boyMetre * boyMetre);

        LblVkiDeger.Text = vki.ToString("0.00", CultureInfo.InvariantCulture);
        LblVkiDurum.Text = VkiKategorisiGetir(vki);
    }

    // Hesaplanan VKİ değerine
    private static string VkiKategorisiGetir(double vki)
    {
        if (vki < 16.0)
            return "İleri Düzeyde Zayıf";
        if (vki < 17.0)
            return "Orta Düzeyde Zayıf";
        if (vki < 18.5)
            return "Hafif Düzeyde Zayıf";
        if (vki < 25.0)
            return "Normal Kilolu";
        if (vki < 30.0)
            return "Hafif Şişman / Fazla Kilolu";
        if (vki < 35.0)
            return "1. Derecede Obez";
        if (vki < 40.0)
            return "2. Derecede Obez";

        return "3. Derecede Obez / Morbid Obez";
    }

    private void HataGoster(string mesaj)
    {
        LblHata.Text = mesaj;
        LblHata.IsVisible = true;
    }

    private void HataGizle()
    {
        LblHata.IsVisible = false;
        LblHata.Text = string.Empty;
    }
}
