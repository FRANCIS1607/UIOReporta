namespace UIOReporta.Mobile.Views
{
    public partial class EditarPerfilPage : ContentPage
    {
        public EditarPerfilPage()
        {
            InitializeComponent();
        }

        private async void Guardar_Clicked(object sender, EventArgs e)
        {
            await DisplayAlert("Éxito", "Los datos del perfil han sido actualizados.", "OK");
            await Navigation.PopAsync();
        }
    }
}
