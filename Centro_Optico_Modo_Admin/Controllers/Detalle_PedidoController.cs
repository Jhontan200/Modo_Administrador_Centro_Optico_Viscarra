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
    public class Detalle_PedidoController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: Detalle_Pedido
        public ActionResult Index()
        {
            var detalle_Pedido = db.Detalle_Pedido.Include(d => d.Pedidos).Include(d => d.Productos);
            return View(detalle_Pedido.ToList());
        }

        // GET: Detalle_Pedido/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Detalle_Pedido detalle_Pedido = db.Detalle_Pedido.Find(id);
            if (detalle_Pedido == null)
            {
                return HttpNotFound();
            }
            return View(detalle_Pedido);
        }

        // GET: Detalle_Pedido/Create
        public ActionResult Create()
        {
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido");
            ViewBag.ProductoID = new SelectList(db.Productos, "ProductoID", "Nombre");
            return View();
        }

        // POST: Detalle_Pedido/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "DetalleID,PedidoID,ProductoID,Cantidad,PrecioUnitario,Activo")] Detalle_Pedido detalle_Pedido)
        {
            if (ModelState.IsValid)
            {
                db.Detalle_Pedido.Add(detalle_Pedido);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", detalle_Pedido.PedidoID);
            ViewBag.ProductoID = new SelectList(db.Productos, "ProductoID", "Nombre", detalle_Pedido.ProductoID);
            return View(detalle_Pedido);
        }

        // GET: Detalle_Pedido/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Detalle_Pedido detalle_Pedido = db.Detalle_Pedido.Find(id);
            if (detalle_Pedido == null)
            {
                return HttpNotFound();
            }
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", detalle_Pedido.PedidoID);
            ViewBag.ProductoID = new SelectList(db.Productos, "ProductoID", "Nombre", detalle_Pedido.ProductoID);
            return View(detalle_Pedido);
        }

        // POST: Detalle_Pedido/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "DetalleID,PedidoID,ProductoID,Cantidad,PrecioUnitario,Activo")] Detalle_Pedido detalle_Pedido)
        {
            if (ModelState.IsValid)
            {
                db.Entry(detalle_Pedido).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", detalle_Pedido.PedidoID);
            ViewBag.ProductoID = new SelectList(db.Productos, "ProductoID", "Nombre", detalle_Pedido.ProductoID);
            return View(detalle_Pedido);
        }

        // GET: Detalle_Pedido/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Detalle_Pedido detalle_Pedido = db.Detalle_Pedido.Find(id);
            if (detalle_Pedido == null)
            {
                return HttpNotFound();
            }
            return View(detalle_Pedido);
        }

        // POST: Detalle_Pedido/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Detalle_Pedido detalle_Pedido = db.Detalle_Pedido.Find(id);
            db.Detalle_Pedido.Remove(detalle_Pedido);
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
