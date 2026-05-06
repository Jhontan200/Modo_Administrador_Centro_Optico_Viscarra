using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Centro_Optico_Modo_Admin.Models
{
    public class RecetaDetalleVM
    {
        // El objeto principal de la receta
        public Recetas Receta { get; set; }

        // Campos adicionales que calculamos en el controlador para mostrar en la vista
        public string NombreCompleto { get; set; }
        public string CI { get; set; }
    }
}