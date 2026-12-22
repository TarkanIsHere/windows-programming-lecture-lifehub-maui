using LifeHub.Models;
using LifeHub.ViewModels.Planner;

namespace LifeHub.Views.Planner;

public partial class PlannerCompletedPage : ContentPage
{
    public PlannerCompletedPage(PlannerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private void OnCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is not CheckBox cb) return;
        if (cb.BindingContext is not PlannerTask task) return;
        if (BindingContext is not PlannerViewModel vm) return;

        if (!e.Value)
            vm.MarkUncompleted(task);

        vm.RefreshLists();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        (BindingContext as PlannerViewModel)?.RefreshLists();
    }
}
