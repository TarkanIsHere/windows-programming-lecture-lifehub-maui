using System.Windows.Input;
using LifeHub.Models;
using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.MoodJournal;

public class MoodEditViewModel : BaseViewModel
{
    private readonly MoodService _moodService;

    private MoodEntry? _entry;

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

    public MoodEditViewModel(MoodService moodService)
    {
        _moodService = moodService;

        SaveCommand = new Command(async () =>
        {
            if (_entry == null || string.IsNullOrWhiteSpace(Mood))
                return;

            _moodService.UpdateMood(_entry, Mood, Note);
            await Shell.Current.GoToAsync("..");
        });
    }

    public void Load(MoodEntry entry)
    {
        _entry = entry;
        Mood = entry.Mood;
        Note = entry.Note;
    }
}
