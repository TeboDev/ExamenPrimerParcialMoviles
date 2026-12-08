using ExamenPrimerParcial.Services;
using Microsoft.Extensions.Logging;

namespace ExamenPrimerParcial;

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
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        QuitarSubrayadoDeCampos();

        builder.Services.AddSingleton<DatabaseService>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }

    private static void QuitarSubrayadoDeCampos()
    {
#if ANDROID
        var transparente = Android.Content.Res.ColorStateList.ValueOf(Android.Graphics.Color.Transparent);
        Microsoft.Maui.Handlers.EntryHandler.Mapper.AppendToMapping("SinSubrayado",
            (h, _) => h.PlatformView.BackgroundTintList = transparente);
        Microsoft.Maui.Handlers.PickerHandler.Mapper.AppendToMapping("SinSubrayado",
            (h, _) => h.PlatformView.BackgroundTintList = transparente);
        Microsoft.Maui.Handlers.SearchBarHandler.Mapper.AppendToMapping("SinSubrayado", (h, _) =>
        {
            var id = h.PlatformView.Resources?.GetIdentifier("search_plate", "id", h.PlatformView.Context?.PackageName) ?? 0;
            if (id != 0)
                h.PlatformView.FindViewById(id)?.SetBackgroundColor(Android.Graphics.Color.Transparent);
        });
#endif
    }
}
