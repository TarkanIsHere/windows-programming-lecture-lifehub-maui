using System.Windows.Input;
using LifeHub.Models;
using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.Planner;

public class PlannerAddViewModel : BaseViewModel
{
    private readonly PlannerService _plannerService;

    private string title = string.Empty;
    public string Title
    {
        get => title;
        set => SetProperty(ref title, value);
    }

    private DateTime dueDate = DateTime.Today;
    public DateTime DueDate
    {
        get => dueDate;
        set => SetProperty(ref dueDate, value);
    }

    public ICommand SaveCommand { get; }

    public PlannerAddViewModel(PlannerService plannerService)
    {
        _plannerService = plannerService;

        SaveCommand = new Command(async () =>
        {
            if (string.IsNullOrWhiteSpace(Title))
                return;

            _plannerService.AddTask(new PlannerTask
            {
                Title = Title,
                DueDate = DueDate
            });

            await Shell.Current.GoToAsync("..");
        });
    }
}
