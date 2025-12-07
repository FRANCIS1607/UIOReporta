using UIOReporta.Mobile.Models;

namespace UIOReporta.Mobile.Views
{
    public partial class NotificacionesPage : ContentPage
    {
        public NotificacionesPage()
        {
            InitializeComponent();

            listaNoti.ItemsSource = new List<Notificacion>
            {
                new Notificacion {
                    Mensaje = "Tu reporte #123 fue recibido",
                    Fecha = "Hace 2 horas",
                    Icono = "icon_notificacion.png"
                },

                new Notificacion {
                    Mensaje = "Nuevo mensaje de la municipalidad",
                    Fecha = "Ayer",
                    Icono = "icon_notificacion.png"
                },

                new Notificacion {
                    Mensaje = "Reporte #120 ha sido resuelto",
                    Fecha = "Hace 3 días",
                    Icono = "icon_notificacion.png"
                }
            };
        }

        private void EliminarNotificacion(object sender, EventArgs e)
        {
            var swipeItem = sender as SwipeItem;
            var noti = swipeItem.BindingContext as Notificacion;

            var lista = listaNoti.ItemsSource as List<Notificacion>;
            lista.Remove(noti);

            listaNoti.ItemsSource = null;
            listaNoti.ItemsSource = lista;
        }

        private void MarcarLeido(object sender, EventArgs e)
        {
            var swipeItem = sender as SwipeItem;
            var noti = swipeItem.BindingContext as Notificacion;

            noti.Mensaje += " ✔";
        }
    }
}
