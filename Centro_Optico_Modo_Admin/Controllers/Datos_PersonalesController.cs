using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using Centro_Optico_Modo_Admin.Models;

namespace Centro_Optico_Modo_Admin.Controllers
{
    public class Datos_PersonalesController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: Datos_Personales
        public ActionResult Index()
        {
            var datos_Personales = db.Datos_Personales.Include(d => d.Usuarios);
            return View(datos_Personales.ToList());
        }

        // GET: Datos_Personales/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Datos_Personales datos_Personales = db.Datos_Personales.Find(id);
            if (datos_Personales == null)
            {
                return HttpNotFound();
            }
            return View(datos_Personales);
        }

        // GET: Datos_Personales/Create
        public ActionResult Create()
        {
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo");
            return View();
        }

        // POST: Datos_Personales/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DatosID,UsuarioID,Nombres,ApellidoPaterno,ApellidoMaterno,CI,Telefono,Activo")] Datos_Personales datos_Personales)
        {
            if (ModelState.IsValid)
            {
                db.Datos_Personales.Add(datos_Personales);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", datos_Personales.UsuarioID);
            return View(datos_Personales);
        }

        // GET: Datos_Personales/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Datos_Personales datos_Personales = db.Datos_Personales.Find(id);
            if (datos_Personales == null)
            {
                return HttpNotFound();
            }
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", datos_Personales.UsuarioID);
            return View(datos_Personales);
        }

        // POST: Datos_Personales/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DatosID,UsuarioID,Nombres,ApellidoPaterno,ApellidoMaterno,CI,Telefono,Activo")] Datos_Personales datos_Personales)
        {
            if (ModelState.IsValid)
            {
                db.Entry(datos_Personales).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", datos_Personales.UsuarioID);
            return View(datos_Personales);
        }

        // GET: Datos_Personales/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Datos_Personales datos_Personales = db.Datos_Personales.Find(id);
            if (datos_Personales == null)
            {
                return HttpNotFound();
            }
            return View(datos_Personales);
        }

        // POST: Datos_Personales/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Datos_Personales datos_Personales = db.Datos_Personales.Find(id);
            db.Datos_Personales.Remove(datos_Personales);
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
