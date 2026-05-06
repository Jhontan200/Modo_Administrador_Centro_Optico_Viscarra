using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Centro_Optico_Modo_Admin.Models
{
    public class Gestion_VentasVM
    {
        // --- 1. MODELOS DE BASE DE DATOS ---

        public Pedidos Pedido { get; set; }
        public Direcciones Direccion { get; set; }
        public Pagos Pago { get; set; }
        public List<Detalle_Pedido> Detalles { get; set; }

        // NUEVO: El objeto completo de la receta para ver los detalles técnicos (Esfera, Cilindro, etc.)
        public Recetas Receta { get; set; }


        // --- 2. PROPIEDADES DE APOYO ---

        public string DocumentoIdentidad { get; set; }
        public string NombreClienteCompleto { get; set; }
        public string NombreZona { get; set; }
        public int UsuarioID { get; set; }

        // ADICIONAL SUGERIDO: Para saber rápido si el pedido es con receta o no sin revisar el objeto
        public bool TieneReceta => Receta != null;

        // Opcional: Para mostrar el nombre del método de pago directamente (PayPal, Efectivo, etc.)
        public string MetodoPagoNombre { get; set; }
    }
}