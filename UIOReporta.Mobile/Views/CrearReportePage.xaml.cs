namespace UIOReporta.Mobile.Views;

public partial class CrearReportePage : ContentPage
{
    public CrearReportePage()
    {
        InitializeComponent();
    }

    // MÉTODOS QUE ENVÍAN LA CATEGORÍA SELECCIONADA
    private async void Infraestructura_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(CrearReporteFormularioPage)}?categoria=Infraestructura");
    }

    private async void Limpieza_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(CrearReporteFormularioPage)}?categoria=Limpieza");
    }

    private async void Ruido_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(CrearReporteFormularioPage)}?categoria=Ruido");
    }

    private async void Seguridad_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(CrearReporteFormularioPage)}?categoria=Seguridad");
    }

    private async void Transito_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(CrearReporteFormularioPage)}?categoria=Transito");
    }

    private async void Mascotas_Clicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync($"{nameof(CrearReporteFormularioPage)}?categoria=Mascotas");
    }
}
