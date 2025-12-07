using Microsoft.Maui.Controls;

namespace UIOReporta.Mobile.Views
{
    public partial class MapaPage : ContentPage
    {
        private double _lat;
        private double _lon;

        // ----------------------------
        // Constructor vacío (Shell lo necesita)
        // ----------------------------
        public MapaPage()
        {
            InitializeComponent();
        }

        // ----------------------------
        // Constructor con parámetros (PushAsync desde Detalles)
        // ----------------------------
        public MapaPage(double latitud, double longitud)
        {
            InitializeComponent();
            _lat = latitud;
            _lon = longitud;

            // Aquí luego se activará el mapa real
            // CargarMapa();
        }

        private async void OnBack(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}
