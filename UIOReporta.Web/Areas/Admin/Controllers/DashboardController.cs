using System.Linq;
using System.Web.Mvc;
using UIOReporta.Web.Models;

namespace UIOReporta.Web.Areas.Admin.Controllers
{
    public class DashboardController : Controller
    {
        private UIOReportaContext db = new UIOReportaContext();

        public ActionResult Index()
        {
            ViewBag.Usuarios = db.Usuarios.Count();
            ViewBag.Reportes = db.Reportes.Count();
            ViewBag.Categorias = db.Categorias.Count();
            ViewBag.Recompensas = db.Recompensas.Count();

            return View();
        }
    }
}
