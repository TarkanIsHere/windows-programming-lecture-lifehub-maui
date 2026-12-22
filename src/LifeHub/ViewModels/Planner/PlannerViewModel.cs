using System.Collections.ObjectModel;
using System.Windows.Input;
using LifeHub.Models;
using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.Planner;

public class PlannerViewModel : BaseViewModel
{
    private readonly PlannerService _plannerService;

    public ObservableCollection<PlannerTask> UpcomingTasks =>
        _plannerService.UpcomingTasks;

    public ObservableCollection<PlannerTask> CompletedTasks =>
        _plannerService.CompletedTasks;

    public ICommand AddTaskCommand { get; }
    public ICommand DeleteTaskCommand { get; }

    public PlannerViewModel(PlannerService plannerService)
    {
        _plannerService = plannerService;

        AddTaskCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync("planner-add");
        });

        DeleteTaskCommand = new Command<PlannerTask>(task =>
        {
            _plannerService.RemoveTask(task);
        });
    }

    //  UPCOMING  COMPLETED
    public void MarkCompleted(PlannerTask task)
    {
        _plannerService.MarkCompleted(task);
    }

    //  COMPLETED  UPCOMING
    public void MarkUncompleted(PlannerTask task)
    {
        _plannerService.MarkUncompleted(task);
    }
    public void RefreshLists()
    {
        OnPropertyChanged(nameof(UpcomingTasks));
        OnPropertyChanged(nameof(CompletedTasks));
    }

}
