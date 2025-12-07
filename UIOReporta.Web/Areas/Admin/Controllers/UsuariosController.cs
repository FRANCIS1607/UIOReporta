using System.Linq;
using System.Net;
using System.Web.Mvc;
using UIOReporta.Web.Models;

namespace UIOReporta.Web.Areas.Admin.Controllers
{
    public class UsuariosController : Controller
    {
        private UIOReportaContext db = new UIOReportaContext();

        // GET: Admin/Usuarios
        public ActionResult Index()
        {
            var usuarios = db.Usuarios.ToList();
            return View(usuarios);
        }

        // GET: Admin/Usuarios/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Admin/Usuarios/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                db.Usuarios.Add(usuario);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        // GET: Admin/Usuarios/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null) return HttpNotFound();

            return View(usuario);
        }

        // POST: Admin/Usuarios/Edit
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(Usuario usuario)
        {
            if (ModelState.IsValid)
            {
                db.Entry(usuario).State = System.Data.Entity.EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        // GET: Admin/Usuarios/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Usuario usuario = db.Usuarios.Find(id);
            if (usuario == null) return HttpNotFound();

            return View(usuario);
        }

        // POST: Admin/Usuarios/Delete
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Usuario usuario = db.Usuarios.Find(id);
            db.Usuarios.Remove(usuario);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
    }
}
