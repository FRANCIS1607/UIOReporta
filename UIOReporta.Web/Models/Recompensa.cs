using UIOReporta.Web.Models;

namespace UIOReporta.Web.Models
{
    public class Recompensa
    {
        public int Id { get; set; }
        public string Titulo { get; set; }
        public string Descripcion { get; set; }
        public int Puntos { get; set; }

        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }
    }
}
