using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace LifeHub.Models;

public class Habit : INotifyPropertyChanged
{
    private string name = string.Empty;
    public string Name
    {
        get => name;
        set
        {
            if (name != value)
            {
                name = value;
                OnPropertyChanged();
            }
        }
    }

    private string frequency = string.Empty;
    public string Frequency
    {
        get => frequency;
        set
        {
            if (frequency != value)
            {
                frequency = value;
                OnPropertyChanged();
            }
        }
    }

    private bool isCompleted;
    public bool IsCompleted
    {
        get => isCompleted;
        set
        {
            if (isCompleted != value)
            {
                isCompleted = value;
                OnPropertyChanged();
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;

    protected void OnPropertyChanged(
        [CallerMemberName] string? propertyName = null)
    {
        PropertyChanged?.Invoke(
            this,
            new PropertyChangedEventArgs(propertyName));
    }
}
