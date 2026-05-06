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
    public class PedidosController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: Pedidos
        public ActionResult Index()
        {
            var pedidos = db.Pedidos.Include(p => p.Direcciones).Include(p => p.Recetas).Include(p => p.Usuarios);
            return View(pedidos.ToList());
        }

        // GET: Pedidos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pedidos pedidos = db.Pedidos.Find(id);
            if (pedidos == null)
            {
                return HttpNotFound();
            }
            return View(pedidos);
        }

        // GET: Pedidos/Create
        public ActionResult Create()
        {
            ViewBag.DireccionID = new SelectList(db.Direcciones, "DireccionID", "Calle_Avenida");
            ViewBag.RecetaID = new SelectList(db.Recetas, "RecetaID", "RecetaID");
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo");
            return View();
        }

        // POST: Pedidos/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PedidoID,UsuarioID,DireccionID,Fecha,Total,EstadoPedido,Activo,RecetaID")] Pedidos pedidos)
        {
            if (ModelState.IsValid)
            {
                db.Pedidos.Add(pedidos);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.DireccionID = new SelectList(db.Direcciones, "DireccionID", "Calle_Avenida", pedidos.DireccionID);
            ViewBag.RecetaID = new SelectList(db.Recetas, "RecetaID", "RecetaID", pedidos.RecetaID);
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", pedidos.UsuarioID);
            return View(pedidos);
        }

        // GET: Pedidos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pedidos pedidos = db.Pedidos.Find(id);
            if (pedidos == null)
            {
                return HttpNotFound();
            }
            ViewBag.DireccionID = new SelectList(db.Direcciones, "DireccionID", "Calle_Avenida", pedidos.DireccionID);
            ViewBag.RecetaID = new SelectList(db.Recetas, "RecetaID", "RecetaID", pedidos.RecetaID);
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", pedidos.UsuarioID);
            return View(pedidos);
        }

        // POST: Pedidos/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PedidoID,UsuarioID,DireccionID,Fecha,Total,EstadoPedido,Activo,RecetaID")] Pedidos pedidos)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pedidos).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.DireccionID = new SelectList(db.Direcciones, "DireccionID", "Calle_Avenida", pedidos.DireccionID);
            ViewBag.RecetaID = new SelectList(db.Recetas, "RecetaID", "RecetaID", pedidos.RecetaID);
            ViewBag.UsuarioID = new SelectList(db.Usuarios, "UsuarioID", "Correo", pedidos.UsuarioID);
            return View(pedidos);
        }

        // GET: Pedidos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pedidos pedidos = db.Pedidos.Find(id);
            if (pedidos == null)
            {
                return HttpNotFound();
            }
            return View(pedidos);
        }

        // POST: Pedidos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Pedidos pedidos = db.Pedidos.Find(id);
            db.Pedidos.Remove(pedidos);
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
