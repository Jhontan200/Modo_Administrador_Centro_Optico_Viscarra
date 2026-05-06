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
    public class RecetasController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // MÉTODO AUXILIAR: Valida sesión y rol como en Categorias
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

        // GET: Recetas
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Incluimos Usuarios y sus Datos_Personales para el listado
            var recetas = db.Recetas.Include(r => r.Usuarios.Datos_Personales)
                            .Where(r => r.Activo == true).ToList();
            return View(recetas);
        }

        // GET: Recetas/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var receta = db.Recetas.Include(r => r.Usuarios.Datos_Personales)
                           .FirstOrDefault(r => r.RecetaID == id);

            if (receta == null || receta.Activo == false) return HttpNotFound();

            // Usamos el ViewModel para pasar el nombre completo con Apellido Materno
            var dp = receta.Usuarios.Datos_Personales.FirstOrDefault();
            var viewModel = new RecetaDetalleVM
            {
                Receta = receta,
                NombreCompleto = dp != null ? $"{dp.Nombres} {dp.ApellidoPaterno} {dp.ApellidoMaterno}" : "Sin asignar",
                CI = dp?.CI ?? "S/N"
            };

            return View(viewModel);
        }

        // GET: Recetas/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            CargarUsuariosParaSeleccion();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "UsuarioID,OjoDerecho_Esfera,OjoDerecho_Cilindro,OjoDerecho_Eje,OjoIzquierdo_Esfera,OjoIzquierdo_Cilindro,OjoIzquierdo_Eje,DistanciaPupilar,FechaEmision")] Recetas receta)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                try
                {
                    receta.Activo = true;
                    db.Recetas.Add(receta);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Receta registrada correctamente.";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["MensajeError"] = "Error al intentar registrar la receta.";
                }
            }

            CargarUsuariosParaSeleccion(receta.UsuarioID);
            return View(receta);
        }

        // GET: Recetas/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var receta = db.Recetas.Include(r => r.Usuarios.Datos_Personales)
                           .FirstOrDefault(r => r.RecetaID == id);

            if (receta == null || receta.Activo == false) return HttpNotFound();

            // --- CORRECCIÓN AQUÍ ---
            // Llamamos al helper para llenar el ViewBag.UsuarioID que necesita el DropDownList
            CargarUsuariosParaSeleccion(receta.UsuarioID);
            // ------------------------

            var dp = receta.Usuarios.Datos_Personales.FirstOrDefault();
            ViewBag.InfoPaciente = dp != null ? $"{dp.Nombres} {dp.ApellidoPaterno} {dp.ApellidoMaterno} (CI: {dp.CI})" : "Paciente sin datos";

            return View(receta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "RecetaID,UsuarioID,OjoDerecho_Esfera,OjoDerecho_Cilindro,OjoDerecho_Eje,OjoIzquierdo_Esfera,OjoIzquierdo_Cilindro,OjoIzquierdo_Eje,DistanciaPupilar,FechaEmision,Activo")] Recetas receta)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(receta).State = EntityState.Modified;
                    db.SaveChanges();
                    TempData["MensajeExito"] = "Receta actualizada con éxito.";
                    return RedirectToAction("Index");
                }
                catch (Exception)
                {
                    TempData["MensajeError"] = "Error al actualizar los datos.";
                }
            }

            // --- CORRECCIÓN AQUÍ ---
            // Si el modelo es inválido, debemos recargar la lista antes de devolver la vista
            CargarUsuariosParaSeleccion(receta.UsuarioID);
            // ------------------------

            return View(receta);
        }
        public ActionResult Delete(int? id)
        {
            // 1. Validar acceso
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // 2. Validar ID
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            // 3. Buscar la receta incluyendo los datos del usuario para mostrar en la vista
            var receta = db.Recetas.Include(r => r.Usuarios.Datos_Personales)
                                   .FirstOrDefault(r => r.RecetaID == id);

            // 4. Validar si existe
            if (receta == null) return HttpNotFound();

            // 5. Retornar la vista premium
            return View(receta);
        }
        // POST: Recetas/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            Recetas receta = db.Recetas.Find(id);
            if (receta != null)
            {
                receta.Activo = false; // Borrado lógico
                db.Entry(receta).State = EntityState.Modified;
                db.SaveChanges();
                TempData["Mensaje"] = "Receta desactivada del sistema.";
            }
            return RedirectToAction("Index");
        }

        // Helper actualizado: Solo busca usuarios con Rol "Cliente" y que estén Activos
        private void CargarUsuariosParaSeleccion(int? seleccionado = null)
        {
            // Filtramos directamente por el campo string 'Rol'
            var usuariosList = db.Usuarios
                .Where(u => u.Activo == true && u.Rol == "Cliente")
                .ToList()
                .Select(u => new {
                    u.UsuarioID,
                    Texto = u.Datos_Personales.Any()
                        ? $"{u.Datos_Personales.First().Nombres} {u.Datos_Personales.First().ApellidoPaterno} {u.Datos_Personales.First().ApellidoMaterno} - CI: {u.Datos_Personales.First().CI}"
                        : u.Correo
                }).ToList();

            ViewBag.UsuarioID = new SelectList(usuariosList, "UsuarioID", "Texto", seleccionado);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var culture = new System.Globalization.CultureInfo("en-US");
            System.Threading.Thread.CurrentThread.CurrentCulture = culture;
            System.Threading.Thread.CurrentThread.CurrentUICulture = culture;
            base.OnActionExecuting(filterContext);
        }
    }
}