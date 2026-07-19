using MentalHealthApp.ViewModels;

namespace MentalHealthApp.Views;

public partial class SetNewPasswordPage : ContentPage
{
    public SetNewPasswordPage(SetNewPasswordViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
