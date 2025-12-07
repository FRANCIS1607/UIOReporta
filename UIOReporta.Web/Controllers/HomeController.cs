using System.Web.Mvc;

namespace UIOReporta.Web.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index() => View();
        public ActionResult Login() => View();
        public ActionResult Register() => View();
        public ActionResult Menu() => View();
        public ActionResult Conocer() => View();
        public ActionResult Noticias() => View();
        public ActionResult Informacion() => View();
        public ActionResult FAQs() => View();
    }
}
