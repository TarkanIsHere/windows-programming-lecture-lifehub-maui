using LifeHub.Services.Data;
using LifeHub.ViewModels.HabitTracker;
using LifeHub.ViewModels.MoodJournal;
using LifeHub.ViewModels.Planner;
using LifeHub.ViewModels.Dashboard;
using LifeHub.Views.Dashboard;
using LifeHub.Views.HabitTracker;
using LifeHub.Views.MoodJournal;
using LifeHub.Views.Planner;
using Microsoft.Extensions.Logging;

namespace LifeHub;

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

        builder.Services.AddSingleton<HabitService>();
        builder.Services.AddSingleton<MoodService>();
        builder.Services.AddSingleton<PlannerService>();

        builder.Services.AddSingleton<DashboardViewModel>();

        builder.Services.AddTransient<HabitTrackerViewModel>();
        builder.Services.AddTransient<HabitAddViewModel>();
        builder.Services.AddTransient<HabitEditViewModel>();

        builder.Services.AddTransient<MoodJournalViewModel>();
        builder.Services.AddTransient<MoodAddViewModel>();
        builder.Services.AddTransient<MoodEditViewModel>();

        // Both planner tabs share the same view model.
        builder.Services.AddSingleton<PlannerViewModel>();
        builder.Services.AddTransient<PlannerAddViewModel>();

        builder.Services.AddTransient<DashboardPage>();

        builder.Services.AddTransient<HabitTrackerPage>();
        builder.Services.AddTransient<HabitAddPage>();
        builder.Services.AddTransient<HabitEditPage>();

        builder.Services.AddTransient<MoodJournalPage>();
        builder.Services.AddTransient<MoodAddPage>();
        builder.Services.AddTransient<MoodEditPage>();

        builder.Services.AddTransient<PlannerAddPage>();
        builder.Services.AddTransient<PlannerUpcomingPage>();
        builder.Services.AddTransient<PlannerCompletedPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
