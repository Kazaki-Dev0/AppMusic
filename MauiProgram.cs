using Microsoft.Extensions.Logging;

namespace AppMusic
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
                    fonts.AddFont("OpenSansRegular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSansSemibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("DidactGothicRegular.ttf", "DidactGothicRegular");
                    fonts.AddFont("MulishBold.ttf", "MulishBold");
                    fonts.AddFont("MulishMedium.ttf", "MulishMedium");
                });

#if DEBUG
    		builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}
