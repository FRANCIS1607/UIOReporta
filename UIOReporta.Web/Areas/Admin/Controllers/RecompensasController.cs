using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using UIOReporta.Web.Models;

namespace UIOReporta.Web.Areas.Admin.Controllers
{
    public class RecompensasController : Controller
    {
        private UIOReportaContext db = new UIOReportaContext();

        // GET: Admin/Recompensas
        public ActionResult Index()
        {
            var recompensas = db.Recompensas.Include(r => r.Usuario);
            return View(recompensas.ToList());
        }

        // GET: Admin/Recompensas/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Recompensa recompensa = db.Recompensas.Find(id);
            if (recompensa == null)
            {
                return HttpNotFound();
            }
            return View(recompensa);
        }

        // GET: Admin/Recompensas/Create
        public ActionResult Create()
        {
            ViewBag.UsuarioId = new SelectList(db.Usuarios, "Id", "Cedula");
            return View();
        }

        // POST: Admin/Recompensas/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "Id,Titulo,Descripcion,Puntos,UsuarioId")] Recompensa recompensa)
        {
            if (ModelState.IsValid)
            {
                db.Recompensas.Add(recompensa);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.UsuarioId = new SelectList(db.Usuarios, "Id", "Cedula", recompensa.UsuarioId);
            return View(recompensa);
        }

        // GET: Admin/Recompensas/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Recompensa recompensa = db.Recompensas.Find(id);
            if (recompensa == null)
            {
                return HttpNotFound();
            }
            ViewBag.UsuarioId = new SelectList(db.Usuarios, "Id", "Cedula", recompensa.UsuarioId);
            return View(recompensa);
        }

        // POST: Admin/Recompensas/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "Id,Titulo,Descripcion,Puntos,UsuarioId")] Recompensa recompensa)
        {
            if (ModelState.IsValid)
            {
                db.Entry(recompensa).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.UsuarioId = new SelectList(db.Usuarios, "Id", "Cedula", recompensa.UsuarioId);
            return View(recompensa);
        }

        // GET: Admin/Recompensas/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Recompensa recompensa = db.Recompensas.Find(id);
            if (recompensa == null)
            {
                return HttpNotFound();
            }
            return View(recompensa);
        }

        // POST: Admin/Recompensas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Recompensa recompensa = db.Recompensas.Find(id);
            db.Recompensas.Remove(recompensa);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
