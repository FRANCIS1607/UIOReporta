namespace UIOReporta.Mobile.Models
{
    public class Reporte
    {
        public string Titulo { get; set; }
        public string Categoria { get; set; }
        public string Estado { get; set; }
        public string Icono { get; set; }      // icono según categoría
        public string Descripcion { get; set; }
        public DateTime Fecha { get; set; }

        // FOTO DEL REPORTE
        public string Foto { get; set; }       // puede ser ruta, base64 o URL

        // UBICACIÓN
        public double Latitud { get; set; }
        public double Longitud { get; set; }

        public Reporte() { }

        public Reporte(string titulo, string categoria, string estado,
                       string icono, string descripcion, DateTime fecha,
                       string foto, double lat, double lon)
        {
            Titulo = titulo;
            Categoria = categoria;
            Estado = estado;
            Icono = icono;
            Descripcion = descripcion;
            Fecha = fecha;
            Foto = foto;
            Latitud = lat;
            Longitud = lon;
        }
    }
}
