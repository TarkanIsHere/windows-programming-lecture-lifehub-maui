using LifeHub.Models;
using LifeHub.ViewModels.MoodJournal;

namespace LifeHub.Views.MoodJournal;

[QueryProperty(nameof(Entry), "entry")]
public partial class MoodEditPage : ContentPage
{
    private readonly MoodEditViewModel _viewModel;

    public MoodEditPage(MoodEditViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    public MoodEntry Entry
    {
        set => _viewModel.Load(value);
    }
}
