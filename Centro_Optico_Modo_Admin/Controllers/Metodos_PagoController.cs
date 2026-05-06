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
    public class Metodos_PagoController : Controller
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

        // GET: Metodos_Pago
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Filtrar solo métodos de pago activos
            return View(db.Metodos_Pago.Where(m => m.Activo == true).ToList());
        }

        // GET: Metodos_Pago/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Metodos_Pago metodos_Pago = db.Metodos_Pago.Find(id);
            if (metodos_Pago == null || metodos_Pago.Activo == false) return HttpNotFound();

            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MetodoPagoID,Nombre,Activo")] Metodos_Pago metodos_Pago)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                try
                {
                    metodos_Pago.Activo = true; // Asegurar estado activo al crear
                    db.Metodos_Pago.Add(metodos_Pago);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Método de pago registrado correctamente.";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["MensajeError"] = "No se pudo registrar el método de pago.";
                }
            }

            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Metodos_Pago metodos_Pago = db.Metodos_Pago.Find(id);
            if (metodos_Pago == null || metodos_Pago.Activo == false) return HttpNotFound();

            return View(metodos_Pago);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MetodoPagoID,Nombre,Activo")] Metodos_Pago metodos_Pago)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(metodos_Pago).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Cambios guardados con éxito.";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["MensajeError"] = "Error al actualizar el método de pago.";
                }
            }
            return View(metodos_Pago);
        }

        // GET: Metodos_Pago/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Metodos_Pago metodos_Pago = db.Metodos_Pago.Find(id);
            if (metodos_Pago == null || metodos_Pago.Activo == false) return HttpNotFound();

            return View(metodos_Pago);
        }

        // POST: Metodos_Pago/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            try
            {
                Metodos_Pago metodos_Pago = db.Metodos_Pago.Find(id);
                if (metodos_Pago != null)
                {
                    // Aplicar borrado lógico
                    metodos_Pago.Activo = false;
                    db.Entry(metodos_Pago).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["Mensaje"] = "El método de pago ha sido desactivado.";
                }
            }
            catch (Exception)
            {
                TempData["MensajeError"] = "Error al intentar eliminar el registro.";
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