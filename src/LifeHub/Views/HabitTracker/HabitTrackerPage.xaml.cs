using LifeHub.ViewModels.HabitTracker;

namespace LifeHub.Views.HabitTracker;

public partial class HabitTrackerPage : ContentPage
{
    public HabitTrackerPage(HabitTrackerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
