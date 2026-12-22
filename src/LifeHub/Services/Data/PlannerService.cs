using System.Collections.ObjectModel;
using LifeHub.Models;

namespace LifeHub.Services.Data;

public class PlannerService
{
    public ObservableCollection<PlannerTask> UpcomingTasks { get; } = new();
    public ObservableCollection<PlannerTask> CompletedTasks { get; } = new();

    public void AddTask(PlannerTask task)
    {
        if (task == null)
            return;

        UpcomingTasks.Add(task);
    }

    public void RemoveTask(PlannerTask task)
    {
        if (task == null)
            return;

        UpcomingTasks.Remove(task);
        CompletedTasks.Remove(task);
    }

    public void MarkCompleted(PlannerTask task)
    {
        if (task == null)
            return;

        if (!task.IsCompleted)
            task.IsCompleted = true;

        UpcomingTasks.Remove(task);

        if (!CompletedTasks.Contains(task))
            CompletedTasks.Add(task);
    }

    public void MarkUncompleted(PlannerTask task)
    {
        if (task == null)
            return;

        if (CompletedTasks.Remove(task))
        {
            task.IsCompleted = false;
            UpcomingTasks.Add(task);
        }
    }
}
