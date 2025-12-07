using System;
using System.ComponentModel.DataAnnotations;

namespace UIOReporta.Web.Models
{
    public class Reporte
    {
        public int ReporteId { get; set; }

        [Required]
        public string Titulo { get; set; }

        public string Descripcion { get; set; }

        public DateTime Fecha { get; set; } = DateTime.Now;

        public string Estado { get; set; } = "Pendiente";

        // Relación con Usuario
        public int UsuarioId { get; set; }
        public virtual Usuario Usuario { get; set; }

        // Relación con Categoría
        public int CategoriaId { get; set; }
        public virtual Categoria Categoria { get; set; }
    }
}
