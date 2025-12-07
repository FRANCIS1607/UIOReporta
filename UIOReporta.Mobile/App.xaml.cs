namespace UIOReporta.Mobile;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Establecer AppShell como contenedor principal
        MainPage = new AppShell();
    }
}
