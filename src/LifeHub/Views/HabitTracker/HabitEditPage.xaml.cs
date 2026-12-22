using LifeHub.Models;
using LifeHub.ViewModels.HabitTracker;

namespace LifeHub.Views.HabitTracker;

[QueryProperty(nameof(Habit), "habit")]
public partial class HabitEditPage : ContentPage
{
    private readonly HabitEditViewModel _viewModel;

    public HabitEditPage(HabitEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    public Habit Habit
    {
        set => _viewModel.Load(value);
    }
}
