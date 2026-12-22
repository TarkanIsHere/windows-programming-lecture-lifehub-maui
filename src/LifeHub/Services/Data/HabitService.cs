using System.Collections.ObjectModel;
using LifeHub.Models;

namespace LifeHub.Services.Data;

public class HabitService
{
    // Uygulama çalıştığı sürece yaşayan habit listesi
    public ObservableCollection<Habit> Habits { get; } = new();

    public void AddHabit(Habit habit)
    {
        if (habit == null)
            return;

        Habits.Add(habit);
    }

    public void RemoveHabit(Habit habit)
    {
        if (habit == null)
            return;

        Habits.Remove(habit);
    }
    public void UpdateHabit(Habit habit, string name, string frequency)
    {
        if (habit == null)
            return;

        habit.Name = name;
        habit.Frequency = frequency;
    }

    public void ToggleCompleted(Habit habit)
    {
        if (habit == null)
            return;

        habit.IsCompleted = !habit.IsCompleted;
    }
}
