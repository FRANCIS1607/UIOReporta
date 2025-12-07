using UIOReporta.Mobile.Views;

namespace UIOReporta.Mobile;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Rutas para navegar
        Routing.RegisterRoute("LoginPage", typeof(LoginPage));
        Routing.RegisterRoute("RegisterPage", typeof(RegisterPage));
        Routing.RegisterRoute("MenuPrincipal", typeof(MenuPage));
        Routing.RegisterRoute("CrearReportePage", typeof(CrearReportePage));
        Routing.RegisterRoute("CrearReporteFormularioPage", typeof(CrearReporteFormularioPage));
        Routing.RegisterRoute("MisReportesPage", typeof(MisReportesPage));
        Routing.RegisterRoute("NotificacionesPage", typeof(NotificacionesPage));

        // Esta ruta funciona SOLO si agregas el constructor vacío
        Routing.RegisterRoute("MapaPage", typeof(MapaPage));

        Routing.RegisterRoute("AjustesPage", typeof(AjustesPage));
    }
}
