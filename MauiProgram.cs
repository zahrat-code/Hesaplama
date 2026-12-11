using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Toolkit.Hosting;

namespace Kredi_Hesaplama;

/// <summary>
/// Uygulama yapılandırması ve servis kayıtlarının yapıldığı başlangıç sınıfı.
/// </summary>
public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureSyncfusionToolkit()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("SegoeUI-Semibold.ttf", "SegoeSemibold");
				fonts.AddFont("FluentSystemIcons-Regular.ttf", FluentUI.FontFamily);
			});

#if DEBUG
		builder.Logging.AddDebug();
#endif

		// Uygulama sayfalarının kayıtları
		builder.Services.AddTransient<AnaSayfa>();
		builder.Services.AddTransient<KrediHesaplamaPage>();
		builder.Services.AddTransient<VkiHesaplamaPage>();
		builder.Services.AddTransient<RenkSeciciPage>();

		return builder.Build();
	}
}
