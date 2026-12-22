using System.Windows.Input;
using LifeHub.Models;
using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.HabitTracker;

public class HabitAddViewModel : BaseViewModel
{
    private readonly HabitService _habitService;

    private string name = string.Empty;
    public string Name
    {
        get => name;
        set => SetProperty(ref name, value);
    }

    private string frequency = "Daily";
    public string Frequency
    {
        get => frequency;
        set => SetProperty(ref frequency, value);
    }

    public ICommand SaveCommand { get; }

    public HabitAddViewModel(HabitService habitService)
    {
        _habitService = habitService;

        SaveCommand = new Command(async () =>
        {
            if (string.IsNullOrWhiteSpace(Name))
                return;

            _habitService.AddHabit(new Habit
            {
                Name = Name,
                Frequency = Frequency
            });

            await Shell.Current.GoToAsync("..");
        });
    }
}
