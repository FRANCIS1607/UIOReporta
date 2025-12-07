using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.Generic;
using UIOReporta.Mobile.Views;

namespace UIOReporta.Mobile.ViewModels
{
    public partial class CrearReporteViewModel : ObservableObject
    {
        // 🔹 Navegación a formulario con categoría seleccionada
        private async Task NavegarAFormulario(string categoria)
        {
            await Shell.Current.GoToAsync(
                nameof(CrearReporteFormularioPage),
                new Dictionary<string, object>
                {
                    { "CategoriaSeleccionada", categoria }
                });
        }

        // 🔹 Comandos para cada categoría ------------------------

        [RelayCommand]
        private async Task SeleccionarInfraestructura()
        {
            await NavegarAFormulario("Infraestructura");
        }

        [RelayCommand]
        private async Task SeleccionarLimpieza()
        {
            await NavegarAFormulario("Limpieza");
        }

        [RelayCommand]
        private async Task SeleccionarRuido()
        {
            await NavegarAFormulario("Ruido");
        }

        [RelayCommand]
        private async Task SeleccionarSeguridad()
        {
            await NavegarAFormulario("Seguridad");
        }

        [RelayCommand]
        private async Task SeleccionarTransito()
        {
            await NavegarAFormulario("Tránsito");
        }

        [RelayCommand]
        private async Task SeleccionarMascotas()
        {
            await NavegarAFormulario("Mascotas");
        }
    }
}
