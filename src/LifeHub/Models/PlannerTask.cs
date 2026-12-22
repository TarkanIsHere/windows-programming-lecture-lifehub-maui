using System.ComponentModel;

namespace LifeHub.Models;

public class PlannerTask : INotifyPropertyChanged
{
    private bool isCompleted;

    public string Title { get; set; } = string.Empty;
    public DateTime DueDate { get; set; }

    public bool IsCompleted
    {
        get => isCompleted;
        set
        {
            if (isCompleted != value)
            {
                isCompleted = value;
                PropertyChanged?.Invoke(this,
                    new PropertyChangedEventArgs(nameof(IsCompleted)));
            }
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
}
