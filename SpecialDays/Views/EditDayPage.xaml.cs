using SpecialDays.ViewModels;

namespace SpecialDays.Views;

public partial class EditDayPage : ContentPage
{
    public EditDayPage(EditDayViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
