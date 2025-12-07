using System;
using Microsoft.Maui.Controls;

namespace UIOReporta.Mobile.Views
{
    [QueryProperty(nameof(Categoria), "categoria")]
    public partial class CrearReporteFormularioPage : ContentPage
    {
        private string _categoria;

        public string Categoria
        {
            get => _categoria;
            set
            {
                _categoria = value;
                CategoriaLabel.Text = $"Categoría: {value}";
            }
        }

        public CrearReporteFormularioPage()
        {
            InitializeComponent();
        }

        
        private async void EnviarReporte_Clicked(object sender, EventArgs e)
        {
            
            await DisplayAlert("Reporte enviado",
                               "Tu reporte ha sido registrado correctamente.",
                               "OK");

            // Opcional: regresar al menú después del envío
            await Shell.Current.GoToAsync("//MenuPage");
        }
    }
}
