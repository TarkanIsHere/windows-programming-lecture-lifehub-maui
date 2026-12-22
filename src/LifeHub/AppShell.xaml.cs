using LifeHub.Views.HabitTracker;
using LifeHub.Views.MoodJournal;
using LifeHub.Views.Planner;
namespace LifeHub;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Habit routes
        Routing.RegisterRoute("habit-add", typeof(HabitAddPage));

        Routing.RegisterRoute("mood-add", typeof(MoodAddPage));

        Routing.RegisterRoute("planner-add", typeof(PlannerAddPage));
        Routing.RegisterRoute("habit-edit", typeof(HabitEditPage));

        Routing.RegisterRoute("mood-edit", typeof(MoodEditPage));
    }
}
