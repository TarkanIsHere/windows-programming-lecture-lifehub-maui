using LifeHub.ViewModels.Planner;

namespace LifeHub.Views.Planner;

public partial class PlannerAddPage : ContentPage
{
    public PlannerAddPage(PlannerAddViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
