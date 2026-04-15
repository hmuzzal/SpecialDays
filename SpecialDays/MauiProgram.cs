using Microsoft.Extensions.Logging;
using Plugin.LocalNotification;
using SpecialDays.Services;
using SpecialDays.ViewModels;
using SpecialDays.Views;

namespace SpecialDays;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseLocalNotification()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        builder.Services.AddSingleton<DatabaseService>();
        
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        builder.Services.AddTransient<EditDayViewModel>();
        builder.Services.AddTransient<EditDayPage>();

        return builder.Build();
    }
}
