using System.Windows.Input;
using LifeHub.Models;
using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.MoodJournal;

public class MoodAddViewModel : BaseViewModel
{
    private readonly MoodService _moodService;

    private string mood = string.Empty;
    public string Mood
    {
        get => mood;
        set => SetProperty(ref mood, value);
    }

    private string? note;
    public string? Note
    {
        get => note;
        set => SetProperty(ref note, value);
    }

    public ICommand SaveCommand { get; }

    public MoodAddViewModel(MoodService moodService)
    {
        _moodService = moodService;

        SaveCommand = new Command(async () =>
        {
            if (string.IsNullOrWhiteSpace(Mood))
                return;

            _moodService.AddMood(new MoodEntry
            {
                Mood = Mood,
                Note = Note,
                Date = DateTime.Now
            });

            await Shell.Current.GoToAsync("..");
        });
    }
}
