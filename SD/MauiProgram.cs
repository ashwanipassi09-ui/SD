using Microsoft.Maui.Controls.Hosting;
using Microsoft.Maui.Hosting;
using Microsoft.Extensions.Logging;

namespace SD;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("GreatVibes-Regular.ttf", "GreatVibes");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

#if WINDOWS
        Microsoft.Maui.Handlers.LabelHandler.Mapper.AppendToMapping("FontFamily", (handler, element) =>
        {
            if (element.Font.Family == "GreatVibes" || element.Font.Family == "GreatVibes-Regular")
            {
                handler.PlatformView.FontFamily = new Microsoft.UI.Xaml.Media.FontFamily("GreatVibes-Regular.ttf#Great Vibes");
            }
        });
#endif

        return builder.Build();
    }
}