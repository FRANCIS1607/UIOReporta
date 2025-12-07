using System.Collections.Generic;

namespace UIOReporta.Web.Models
{
    public class Usuario
    {
        public int Id { get; set; }

        public string Cedula { get; set; }
        public string Nombres { get; set; }
        public string Apellidos { get; set; }
        public string Correo { get; set; }
        public string Telefono { get; set; }
        public string Contrasena { get; set; }

        public virtual ICollection<Recompensa> Recompensas { get; set; }
    }
}
