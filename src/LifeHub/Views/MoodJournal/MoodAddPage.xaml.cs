using LifeHub.ViewModels.MoodJournal;

namespace LifeHub.Views.MoodJournal;

public partial class MoodAddPage : ContentPage
{
    public MoodAddPage(MoodAddViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
