using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.Dashboard;

public class DashboardViewModel : BaseViewModel
{
    private readonly HabitService _habitService;
    private readonly MoodService _moodService;
    private readonly PlannerService _plannerService;

    public int TodayCompletedHabits { get; private set; }
    public int WeeklyCompletedHabits { get; private set; }

    public string LatestMood { get; private set; } = "No mood yet";
    public string NextPlannerItem { get; private set; } = "No upcoming tasks";

    public DashboardViewModel(
        HabitService habitService,
        MoodService moodService,
        PlannerService plannerService)
    {
        _habitService = habitService;
        _moodService = moodService;
        _plannerService = plannerService;

        _habitService.Habits.CollectionChanged += (_, __) => Refresh();
        _moodService.Moods.CollectionChanged += (_, __) => Refresh();

        _plannerService.UpcomingTasks.CollectionChanged += (_, __) => Refresh();
        _plannerService.CompletedTasks.CollectionChanged += (_, __) => Refresh();

        Refresh();
    }

    public void Refresh()
    {
        CalculateHabitStats();
        LoadLatestMood();
        LoadNextPlannerTask();
    }

    private void CalculateHabitStats()
    {
        TodayCompletedHabits =
            _habitService.Habits.Count(h => h.IsCompleted);

        WeeklyCompletedHabits =
            _habitService.Habits.Count(h => h.IsCompleted);

        OnPropertyChanged(nameof(TodayCompletedHabits));
        OnPropertyChanged(nameof(WeeklyCompletedHabits));
    }

    private void LoadLatestMood()
    {
        var latest = _moodService.Moods
            .OrderByDescending(m => m.Date)
            .FirstOrDefault();

        LatestMood = latest != null
            ? latest.Mood
            : "No mood yet";

        OnPropertyChanged(nameof(LatestMood));
    }

    private void LoadNextPlannerTask()
    {
        var next = _plannerService.UpcomingTasks
            .OrderBy(t => t.DueDate)
            .FirstOrDefault();

        NextPlannerItem = next != null
            ? $"{next.Title} ({next.DueDate:dd MMM yyyy})"
            : "No upcoming tasks";

        OnPropertyChanged(nameof(NextPlannerItem));
    }
}
