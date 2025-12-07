namespace UIOReporta.Mobile.Views
{
    public partial class AjustesPage : ContentPage
    {
        public AjustesPage()
        {
            InitializeComponent();
        }

        private async void EditarPerfil_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new EditarPerfilPage());
        }

        private async void CambiarClave_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new CambiarContrasenaPage());
        }

        private async void InfoApp_Clicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new InfoAppPage());
        }

        private async void CerrarSesion_Clicked(object sender, EventArgs e)
        {
            // Si usas Shell:
            await Shell.Current.GoToAsync("//LoginPage");
        }
    }
}
