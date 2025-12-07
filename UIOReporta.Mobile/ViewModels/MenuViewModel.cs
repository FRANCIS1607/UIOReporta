using CommunityToolkit.Mvvm.Input;
using System.Windows.Input;

namespace UIOReporta.Mobile.ViewModels
{
    public class MenuViewModel
    {
        public ICommand GoToCrearReporteCommand => new RelayCommand(async () =>
        {
            await Shell.Current.GoToAsync("CrearReportePage");
        });

        public ICommand GoToMisReportesCommand => new RelayCommand(async () =>
        {
            await Shell.Current.GoToAsync("MisReportesPage");
        });

        public ICommand GoToNotificacionesCommand => new RelayCommand(async () =>
        {
            await Shell.Current.GoToAsync("NotificacionesPage");
        });

        public ICommand GoToMapaCommand => new RelayCommand(async () =>
        {
            await Shell.Current.GoToAsync("MapaPage");
        });

        public ICommand GoToAjustesCommand => new RelayCommand(async () =>
        {
            await Shell.Current.GoToAsync("AjustesPage");
        });
    }
}
