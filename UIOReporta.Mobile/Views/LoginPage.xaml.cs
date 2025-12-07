using UIOReporta.Mobile.Views;

namespace UIOReporta.Mobile.Views;

public partial class LoginPage : ContentPage
{
    private bool _isPasswordHidden = true;

    public LoginPage()
    {
        InitializeComponent();
    }

    private void TogglePasswordVisibility(object sender, EventArgs e)
    {
        _isPasswordHidden = !_isPasswordHidden;

        PasswordEntry.IsPassword = _isPasswordHidden;

        PasswordToggleBtn.Source = _isPasswordHidden
            ? "eye_show.png"
            : "eye_hide.png";
    }

    // BOTÓN "INGRESAR"
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Aquí luego puedes validar usuario/contraseña

        // Ir al MENÚ principal
        await Shell.Current.GoToAsync("///MenuPage");
    }

    // Link "Registrarte"
    private async void GoToRegister(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync(nameof(RegisterPage));
    }
}
