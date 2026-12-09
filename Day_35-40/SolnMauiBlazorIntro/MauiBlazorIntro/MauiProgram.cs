using MauiBlazorIntro.Services;
using MauiBlazorIntro.Services.MauiBlazorIntro.Services;
using Microsoft.Extensions.Logging;

namespace MauiBlazorIntro
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                });

            builder.Services.AddMauiBlazorWebView();
            builder.Services.AddSingleton
    <IProductService, MockProductService>();
            builder.Services.AddSingleton<DeviceService>();

#if DEBUG
            builder.Services.AddBlazorWebViewDeveloperTools();
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
