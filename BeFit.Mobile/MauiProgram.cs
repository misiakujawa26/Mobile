using Microsoft.Extensions.Logging;
using BeFit.Mobile.Services;
using BeFit.Mobile.Views;

namespace BeFit.Mobile
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();

            
            builder.Services.AddSingleton<DatabaseService>();

          
            builder.Services.AddTransient<SessionsListPage>();
            builder.Services.AddTransient<ExerciseTypesPage>();

            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
#endif

            return builder.Build();
        }
    }
}