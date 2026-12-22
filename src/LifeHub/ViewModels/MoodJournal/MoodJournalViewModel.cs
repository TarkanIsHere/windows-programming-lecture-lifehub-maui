using System.Collections.ObjectModel;
using System.Windows.Input;
using LifeHub.Models;
using LifeHub.Services.Data;
using LifeHub.ViewModels.Base;

namespace LifeHub.ViewModels.MoodJournal;

public class MoodJournalViewModel : BaseViewModel
{
    private readonly MoodService _moodService;

    public ObservableCollection<MoodEntry> Moods => _moodService.Moods;

    public ICommand AddMoodCommand { get; }
    public ICommand DeleteMoodCommand { get; }
    public ICommand EditMoodCommand { get; }

    public MoodJournalViewModel(MoodService moodService)
    {
        _moodService = moodService;

        AddMoodCommand = new Command(async () =>
        {
            await Shell.Current.GoToAsync("mood-add");
        });

        DeleteMoodCommand = new Command<MoodEntry>(entry =>
        {
            if (entry != null)
                _moodService.RemoveMood(entry);
        });
        EditMoodCommand = new Command<MoodEntry>(async entry =>
        {
            if (entry == null)
                return;

            await Shell.Current.GoToAsync("mood-edit", new Dictionary<string, object>
    {
        { "entry", entry }
    });
        });

    }
}
