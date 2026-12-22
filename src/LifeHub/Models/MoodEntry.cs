using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LifeHub.Models;

public class MoodEntry : INotifyPropertyChanged
{
    private string mood = string.Empty;
    public string Mood
    {
        get => mood;
        set
        {
            if (mood != value)
            {
                mood = value;
                OnPropertyChanged();
            }
        }
    }

    private string? note;
    public string? Note
    {
        get => note;
        set
        {
            if (note != value)
            {
                note = value;
                OnPropertyChanged();
            }
        }
    }

    private DateTime date;
    public DateTime Date
    {
        get => date;
        set
        {
            if (date != value)
            {
                date = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}
