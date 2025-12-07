using System.Data.Entity;

namespace UIOReporta.Web.Models
{
    public class UIOReportaContext : DbContext
    {
        public UIOReportaContext() : base("DefaultConnection")
        {
        }

        // TABLAS
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Reporte> Reportes { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Recompensa> Recompensas { get; set; }
    }
}
