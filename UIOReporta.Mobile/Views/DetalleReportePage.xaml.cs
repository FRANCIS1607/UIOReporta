using UIOReporta.Mobile.Models;

namespace UIOReporta.Mobile.Views
{
    public partial class DetalleReportePage : ContentPage
    {
        private Reporte _reporte;

        public DetalleReportePage(Reporte reporte)
        {
            InitializeComponent();
            _reporte = reporte;
            BindingContext = _reporte;
        }

        private async void OnBack(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }

        private async void OnVerMapa(object sender, EventArgs e)
        {
            // Aquí abriremos la pantalla Mapa pasando lat/lon
            await Navigation.PushAsync(new MapaPage(_reporte.Latitud, _reporte.Longitud));
        }
    }
}
