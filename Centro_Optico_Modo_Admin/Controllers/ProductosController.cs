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
    public class ProductosController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // MÉTODO AUXILIAR: Protección de rutas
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

        // GET: Productos
        public ActionResult Index()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // SOFT DELETE: Filtrar solo productos activos
            var productos = db.Productos.Include(p => p.Categorias)
                                      .Where(p => p.Activo == true);

            return View(productos.ToList());
        }
        [HttpPost]
        public JsonResult ToggleReceta(int id)
        {
            var producto = db.Productos.Find(id);
            if (producto != null)
            {
                producto.RequiereReceta = !producto.RequiereReceta;
                db.SaveChanges();

                string estado = (bool)producto.RequiereReceta ? "activada" : "desactivada";
                TempData["MensajeExito"] = $"Receta {estado} para {producto.Nombre} correctamente.";

                return Json(new { success = true });
            }
            return Json(new { success = false, message = "Producto no encontrado" });
        }
        // GET: Productos/Details/5
        public ActionResult Details(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Productos productos = db.Productos.Find(id);

            if (productos == null || productos.Activo == false) return HttpNotFound();

            return View(productos);
        }

        // GET: Productos/Create
        public ActionResult Create()
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            ViewBag.CategoriaID = new SelectList(db.Categorias.Where(c => c.Activo == true), "CategoriaID", "Nombre");
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        // Asegúrate de que "TipoProducto" esté en esta lista de Bind:
        public ActionResult Create([Bind(Include = "ProductoID,Nombre,Descripcion,Marca,Precio,Stock,ImagenUrl,CategoriaID,TipoProducto,RequiereReceta,Activo")] Productos productos)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // Limpieza de validaciones para objetos de navegación
            ModelState.Remove("Categorias");
            ModelState.Remove("Detalle_Pedido");

            if (ModelState.IsValid)
            {
                try
                {
                    productos.Activo = true; // Forzamos activo al crear
                    db.Productos.Add(productos);
                    db.SaveChanges();
                    TempData["MensajeExito"] = "¡Excelente! El producto '" + productos.Nombre + "' ha sido registrado.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    // Esto te ayudará a ver en la consola si SQL rechaza algo más
                    System.Diagnostics.Debug.WriteLine("Error DB: " + ex.Message);
                    TempData["MensajeError"] = "Hubo un problema técnico al registrar el producto.";
                }
            }

            // Si llegamos aquí es porque algo falló, recargamos el combo de categorías
            ViewBag.CategoriaID = new SelectList(db.Categorias.Where(c => c.Activo == true), "CategoriaID", "Nombre", productos.CategoriaID);
            return View(productos);
        }
        // GET: Productos/Edit/5
        public ActionResult Edit(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Productos productos = db.Productos.Find(id);
            if (productos == null || productos.Activo == false) return HttpNotFound();

            ViewBag.CategoriaID = new SelectList(db.Categorias.Where(c => c.Activo == true), "CategoriaID", "Nombre", productos.CategoriaID);
            return View(productos);
        }

        // POST: Productos/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        // CAMBIO 1: Se corrigió "Description" por "Descripcion" en el Bind
        public ActionResult Edit([Bind(Include = "ProductoID,Nombre,Descripcion,Marca,Precio,Stock,ImagenUrl,CategoriaID,TipoProducto,RequiereReceta,Activo")] Productos productos)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            // CAMBIO 2: Limpieza de validaciones para objetos de navegación (Igual que en Create)
            ModelState.Remove("Categorias");
            ModelState.Remove("Detalle_Pedido");

            if (ModelState.IsValid)
            {
                try
                {
                    db.Entry(productos).State = EntityState.Modified;
                    db.SaveChanges();

                    TempData["MensajeExito"] = "Cambios guardados correctamente para " + productos.Nombre + ".";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    // Opcional: Debug para ver errores de SQL
                    System.Diagnostics.Debug.WriteLine("Error al editar: " + ex.Message);
                    TempData["MensajeError"] = "No se pudieron actualizar los datos del producto.";
                }
            }

            // Si llegamos aquí, algo falló; recargamos el View con el dropdown
            ViewBag.CategoriaID = new SelectList(db.Categorias.Where(c => c.Activo == true), "CategoriaID", "Nombre", productos.CategoriaID);
            return View(productos);
        }

        // GET: Productos/Delete/5
        public ActionResult Delete(int? id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            Productos productos = db.Productos.Find(id);
            if (productos == null || productos.Activo == false) return HttpNotFound();

            return View(productos);
        }

        // POST: Productos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            var redirectUrl = ValidarAccesoAdmin();
            if (redirectUrl != null) return Redirect(redirectUrl);

            try
            {
                Productos productos = db.Productos.Find(id);
                if (productos != null)
                {
                    // SOFT DELETE
                    productos.Activo = false;
                    db.Entry(productos).State = EntityState.Modified;
                    db.SaveChanges();
                    // NOTIFICACIÓN DE ADVERTENCIA/ÉXITO
                    TempData["MensajeExito"] = "El producto ha sido marcado como inactivo y retirado de la vista pública.";
                }
            }
            catch (Exception)
            {
                TempData["MensajeError"] = "Error crítico: No se pudo desactivar el producto.";
            }

            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}