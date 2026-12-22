using LifeHub.ViewModels.MoodJournal;

namespace LifeHub.Views.MoodJournal;

public partial class MoodJournalPage : ContentPage
{
    public MoodJournalPage(MoodJournalViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
