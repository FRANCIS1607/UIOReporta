using UIOReporta.Mobile.Views;

namespace UIOReporta.Mobile.Views;

public partial class InicioPage : ContentPage
{
    public InicioPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    public Command GoToLoginCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync(nameof(LoginPage));
    });

    public Command GoToRegisterCommand => new Command(async () =>
    {
        await Shell.Current.GoToAsync(nameof(RegisterPage));
    });
}
