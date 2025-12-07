using UIOReporta.Mobile.Models;

namespace UIOReporta.Mobile.Views
{
    public partial class MisReportesPage : ContentPage
    {
        public static List<Reporte> Reportes { get; set; } = new();

        public MisReportesPage()
        {
            InitializeComponent();

            // EJEMPLOS TEMPORALES (para que funcione de inmediato)
            if (Reportes.Count == 0)
            {
                Reportes.Add(new Reporte
                {
                    Titulo = "Basura en la calle",
                    Categoria = "Limpieza",
                    Estado = "Pendiente",
                    Icono = "icon_limpieza.png",
                    Descripcion = "Basura acumulada en la esquina principal.",
                    Fecha = DateTime.Now.AddDays(-1)
                });

                Reportes.Add(new Reporte
                {
                    Titulo = "Auto mal estacionado",
                    Categoria = "Tránsito",
                    Estado = "En revisión",
                    Icono = "icon_transito.png",
                    Descripcion = "Vehículo bloqueando la entrada del garaje.",
                    Fecha = DateTime.Now.AddHours(-5)
                });

                Reportes.Add(new Reporte
                {
                    Titulo = "Ruido a altas horas",
                    Categoria = "Convivencia",
                    Estado = "Resuelto",
                    Icono = "icon_ruido.png",
                    Descripcion = "Ruidos molestos a medianoche.",
                    Fecha = DateTime.Now.AddDays(-3)
                });
            }

            listaReportes.ItemsSource = Reportes;
        }

        private async void OnReporteSelected(object sender, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.Count == 0)
                return;

            var reporte = e.CurrentSelection[0] as Reporte;

            await Navigation.PushAsync(new DetalleReportePage(reporte));

            ((CollectionView)sender).SelectedItem = null;
        }
    }
}
