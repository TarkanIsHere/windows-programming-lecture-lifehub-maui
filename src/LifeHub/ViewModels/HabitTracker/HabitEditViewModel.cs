using System.Windows.Input;
using LifeHub.Models;
using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.HabitTracker;

public class HabitEditViewModel : BaseViewModel
{
    private readonly HabitService _habitService;
    private Habit? _habit;

    private string name = string.Empty;
    public string Name
    {
        get => name;
        set => SetProperty(ref name, value);
    }

    private string frequency = string.Empty;
    public string Frequency
    {
        get => frequency;
        set => SetProperty(ref frequency, value);
    }

    public ICommand SaveCommand { get; }

    public HabitEditViewModel(HabitService habitService)
    {
        _habitService = habitService;

        SaveCommand = new Command(async () =>
        {
            if (_habit == null || string.IsNullOrWhiteSpace(Name))
                return;

            _habitService.UpdateHabit(_habit, Name, Frequency);
            await Shell.Current.GoToAsync("..");
        });
    }

    public void Load(Habit habit)
    {
        _habit = habit;
        Name = habit.Name;
        Frequency = habit.Frequency;
    }
}
