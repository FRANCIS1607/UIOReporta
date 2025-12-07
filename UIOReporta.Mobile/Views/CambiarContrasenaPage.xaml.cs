namespace UIOReporta.Mobile.Views
{
    public partial class CambiarContrasenaPage : ContentPage
    {
        public CambiarContrasenaPage()
        {
            InitializeComponent();
        }

        private async void Guardar_Clicked(object sender, EventArgs e)
        {
            if (txtNueva.Text != txtConfirmar.Text)
            {
                await DisplayAlert("Error", "Las contraseñas no coinciden.", "OK");
                return;
            }

            await DisplayAlert("Éxito", "La contraseña ha sido actualizada.", "OK");
            await Navigation.PopAsync();
        }
    }
}
