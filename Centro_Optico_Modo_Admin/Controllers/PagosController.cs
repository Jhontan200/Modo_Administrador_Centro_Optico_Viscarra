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
    public class PagosController : Controller
    {
        private CentroOpticoEntities db = new CentroOpticoEntities();

        // GET: Pagos
        public ActionResult Index()
        {
            var pagos = db.Pagos.Include(p => p.Metodos_Pago).Include(p => p.Pedidos);
            return View(pagos.ToList());
        }

        // GET: Pagos/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pagos pagos = db.Pagos.Find(id);
            if (pagos == null)
            {
                return HttpNotFound();
            }
            return View(pagos);
        }

        // GET: Pagos/Create
        public ActionResult Create()
        {
            ViewBag.MetodoPagoID = new SelectList(db.Metodos_Pago, "MetodoPagoID", "Nombre");
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido");
            return View();
        }

        // POST: Pagos/Create
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "PagoID,PedidoID,MetodoPagoID,PayPalOrderID,TransaccionID,EstadoPago,MontoPagado,FechaPago,Activo")] Pagos pagos)
        {
            if (ModelState.IsValid)
            {
                db.Pagos.Add(pagos);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            ViewBag.MetodoPagoID = new SelectList(db.Metodos_Pago, "MetodoPagoID", "Nombre", pagos.MetodoPagoID);
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", pagos.PedidoID);
            return View(pagos);
        }

        // GET: Pagos/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pagos pagos = db.Pagos.Find(id);
            if (pagos == null)
            {
                return HttpNotFound();
            }
            ViewBag.MetodoPagoID = new SelectList(db.Metodos_Pago, "MetodoPagoID", "Nombre", pagos.MetodoPagoID);
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", pagos.PedidoID);
            return View(pagos);
        }

        // POST: Pagos/Edit/5
        // Para protegerse de ataques de publicación excesiva, habilite las propiedades específicas a las que quiere enlazarse. Para obtener 
        // más detalles, vea https://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "PagoID,PedidoID,MetodoPagoID,PayPalOrderID,TransaccionID,EstadoPago,MontoPagado,FechaPago,Activo")] Pagos pagos)
        {
            if (ModelState.IsValid)
            {
                db.Entry(pagos).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MetodoPagoID = new SelectList(db.Metodos_Pago, "MetodoPagoID", "Nombre", pagos.MetodoPagoID);
            ViewBag.PedidoID = new SelectList(db.Pedidos, "PedidoID", "EstadoPedido", pagos.PedidoID);
            return View(pagos);
        }

        // GET: Pagos/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            }
            Pagos pagos = db.Pagos.Find(id);
            if (pagos == null)
            {
                return HttpNotFound();
            }
            return View(pagos);
        }

        // POST: Pagos/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Pagos pagos = db.Pagos.Find(id);
            db.Pagos.Remove(pagos);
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
