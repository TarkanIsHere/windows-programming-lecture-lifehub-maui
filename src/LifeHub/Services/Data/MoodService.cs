using System.Collections.ObjectModel;
using LifeHub.Models;

namespace LifeHub.Services.Data;

public class MoodService
{
    public ObservableCollection<MoodEntry> Moods { get; } = new();

    public void AddMood(MoodEntry entry)
    {
        if (entry == null)
            return;

        Moods.Insert(0, entry);
    }

    public void RemoveMood(MoodEntry entry)
    {
        if (entry == null)
            return;

        Moods.Remove(entry);
    }
    public void UpdateMood(MoodEntry entry, string mood, string? note)
    {
        if (entry == null)
            return;

        entry.Mood = mood;
        entry.Note = note;
    }

}
