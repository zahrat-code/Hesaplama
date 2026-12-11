# Hesaplama — BSM352 Görsel Programlama Ödev 2

Bartın Üniversitesi Bilgisayar Mühendisliği **BSM352 Görsel Programlama** dersi **Ödev 2** kapsamında **.NET MAUI (.NET 9)** ile geliştirilmiş çoklu sayfa (Flyout Shell) mobil/masaüstü hesaplama uygulamasıdır.

## Geliştirici Bilgileri

- **Ad Soyad:** Ali Al-zahrat
- **Üniversite / Bölüm:** Bartın Üniversitesi — Bilgisayar Mühendisliği
- **Ders:** BSM352 Görsel Programlama (Ödev 2)

---

## Uygulama Sayfaları ve Özellikler

Uygulama yan menü (`Shell.FlyoutBehavior="Flyout"`) üzerinden 4 ana sayfaya ve alt bölümde **Açık / Koyu Tema (Light / Dark)** değiştiricisine sahiptir:

1. **Ana Sayfa (`Pages/AnaSayfa.xaml`)**
   - Geliştirici profil fotoğrafı, ad-soyad, üniversite/bölüm bilgisi ve ödev başlığını içerir.

2. **Kredi Hesaplama (`Pages/KrediHesaplamaPage.xaml`)**
   - Kredi türüne göre otomatik **KKDF** ve **BSMV** vergi oranlarını uygular:
     - **İhtiyaç Kredisi:** KKDF %15, BSMV %10
     - **Konut Kredisi:** KKDF %0, BSMV %0
     - **Taşıt Kredisi:** KKDF %15, BSMV %5
     - **Ticari Kredisi:** KKDF %0, BSMV %5
   - Kredi tutarı (en fazla `100.000.000 TL`), faiz oranı (`%0 - %100`) ve vade (`1 - 120 Ay`) doğrulamaları ile **Aylık Taksit**, **Toplam Ödeme** ve **Toplam Faiz** tutarlarını `₺` formatında hesaplar.

3. **Vücut Kitle İndeksi — VKİ (`Pages/VkiHesaplamaPage.xaml`)**
   - Kilo (`20 - 250 kg`) ve Boy (`50 - 250 cm`) için çift yönlü senkronize `Slider` ve `Entry` girişleri sunar.
   - Anlık olarak VKİ değerini ve sağlık durumunu (*İleri Düzeyde Zayıf* ile *3. Derecede Obez / Morbid Obez* aralığında 8 kategori) gösterir.

4. **Renk Seçici (`Pages/RenkSeciciPage.xaml`)**
   - Kırmızı (R), Yeşil (G) ve Mavi (B) değerlerini `0 - 255` aralığında slider ile ayarlayarak canlı renk önizlemesi ve `#RRGGBB` HEX kodu üretir.
   - **Rastgele Renk** oluşturma ve üretilen HEX kodunu **Panoya Kopyalama** (`Clipboard.SetTextAsync`) özelliklerine sahiptir.

---

## Kullanılan Teknolojiler ve Paketler

- **.NET 9 / .NET MAUI** (`net9.0-android`, `net9.0-ios`, `net9.0-maccatalyst`, `net9.0-windows10.0.19041.0`)
- **CommunityToolkit.Maui** (`9.1.0`)
- **CommunityToolkit.Mvvm** (`8.3.2`)
- **Syncfusion.Maui.Toolkit** (`1.0.2`) — Tema değiştirici (`SfSegmentedControl`)
- **Microsoft.Data.Sqlite.Core** (`8.0.8`)

---

## Proje Yapısı

```text
Hesaplama/
├── App.xaml / App.xaml.cs
├── AppShell.xaml / AppShell.xaml.cs
├── MauiProgram.cs
├── Hesaplama.csproj
├── Pages/
│   ├── AnaSayfa.xaml / .cs
│   ├── KrediHesaplamaPage.xaml / .cs
│   ├── VkiHesaplamaPage.xaml / .cs
│   └── RenkSeciciPage.xaml / .cs
├── Utilities/
│   └── ValidationHelper.cs
├── Resources/
└── Platforms/
```

---

## Kurulum ve Çalıştırma

1. **.NET 9 SDK** ve **.NET MAUI** iş yükünün kurulu olduğundan emin olun.
2. Projeyi klonlayın ve klasöre girin:
   ```bash
   git clone https://github.com/zahrat-code/Hesaplama.git
   cd Hesaplama
   ```
3. Bağımlılıkları yükleyip Windows üzerinde çalıştırın:
   ```bash
   dotnet restore
   dotnet build -t:Run -f net9.0-windows10.0.19041.0
   ```
   *(Android için hedef framework olarak `-f net9.0-android` kullanabilirsiniz.)*
