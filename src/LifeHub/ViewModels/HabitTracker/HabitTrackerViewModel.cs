using System.Collections.ObjectModel;
using System.Windows.Input;
using LifeHub.Models;
using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.HabitTracker;

public class HabitTrackerViewModel : BaseViewModel
{
    private readonly HabitService _habitService;

    public ObservableCollection<Habit> Habits => _habitService.Habits;

    public ICommand AddHabitCommand { get; }
    public ICommand DeleteHabitCommand { get; }
    public ICommand ToggleHabitCommand { get; }
    public ICommand EditHabitCommand { get; }
    public HabitTrackerViewModel(HabitService habitService)
    {
        _habitService = habitService;

        AddHabitCommand = new Command(async () =>
            await Shell.Current.GoToAsync("habit-add"));

        DeleteHabitCommand = new Command<Habit>(habit =>
        {
            if (habit != null)
                _habitService.RemoveHabit(habit);
        });

        ToggleHabitCommand = new Command<Habit>(habit =>
        {
            if (habit != null)
                _habitService.ToggleCompleted(habit);
        });
        EditHabitCommand = new Command<Habit>(async habit =>
        {
            if (habit == null)
                return;

            await Shell.Current.GoToAsync("habit-edit", new Dictionary<string, object>
    {
        { "habit", habit }
    });
        });

    }
}
