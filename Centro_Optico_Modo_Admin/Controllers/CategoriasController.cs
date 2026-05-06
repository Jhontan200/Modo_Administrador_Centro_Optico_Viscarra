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
    public class CategoriasController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // MÉTODO AUXILIAR: Valida que exista sesión y que sea Admin
        private string ValidarAccesoAdmin()
        {
            if (Session["UsuarioID"] == null || Session["Rol"]?.ToString() != "Admin")
            {
                TempData["MensajeError"] = "Acceso restringido: Inicie sesión con una cuenta de Administrador.";
                TempData.Keep("MensajeError");
                return Url.Action("Index", "Login");
            }
            return null;
        }

        // GET: Categorias
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Filtrar solo categorías activas
            return View(db.Categorias.Where(c => c.Activo == true).ToList());
        }

        // GET: Categorias/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorias categorias = db.Categorias.Find(id);
            if (categorias == null || categorias.Activo == false) return HttpNotFound();

            return View(categorias);
        }

        // GET: Categorias/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "CategoriaID,Nombre,Descripcion,Activo")] Categorias categorias)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                try
                {
                    categorias.Activo = true;
                    db.Categorias.Add(categorias);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Categoría registrada correctamente en el sistema.";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["MensajeError"] = "Hubo un error al intentar registrar la categoría.";
                }
            }

            return View(categorias);
        }

        // GET: Categorias/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorias categorias = db.Categorias.Find(id);
            if (categorias == null || categorias.Activo == false) return HttpNotFound();

            return View(categorias);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "CategoriaID,Nombre,Descripcion,Activo")] Categorias categorias)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(categorias).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Categoría actualizada con éxito.";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["MensajeError"] = "No se pudieron guardar los cambios en la categoría.";
                }
            }
            return View(categorias);
        }

        // GET: Categorias/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Categorias categorias = db.Categorias.Find(id);
            if (categorias == null || categorias.Activo == false) return HttpNotFound();

            return View(categorias);
        }

        // POST: Categorias/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            try
            {
                Categorias categorias = db.Categorias.Find(id);
                if (categorias != null)
                {
                    // Borrado lógico
                    categorias.Activo = false;
                    db.Entry(categorias).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["Mensaje"] = "La categoría ha sido eliminada del catálogo activo.";
                }
            }
            catch (Exception)
            {
                TempData["MensajeError"] = "Error al intentar eliminar la categoría.";
            }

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