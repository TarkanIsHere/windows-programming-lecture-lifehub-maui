using LifeHub.Models;
using LifeHub.ViewModels.Planner;

namespace LifeHub.Views.Planner;

public partial class PlannerUpcomingPage : ContentPage
{
    public PlannerUpcomingPage(PlannerViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    private void OnCheckedChanged(object sender, CheckedChangedEventArgs e)
    {
        if (sender is not CheckBox cb)
            return;

        if (cb.BindingContext is not PlannerTask task)
            return;

        if (BindingContext is not PlannerViewModel vm)
            return;

        if (!e.Value)
        {
            return;
        }

        vm.MarkCompleted(task);
    }
}
