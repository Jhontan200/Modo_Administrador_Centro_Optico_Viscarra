using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Centro_Optico_Modo_Admin.Models
{
    public class RecetaRegistroVM
    {
        public Recetas Receta { get; set; }
        public Usuarios Usuario { get; set; }
        public Datos_Personales DatosPersonales { get; set; }

        // Constructor para inicializar los objetos y evitar errores de referencia nula
        public RecetaRegistroVM()
        {
            Receta = new Recetas();
            Usuario = new Usuarios();
            DatosPersonales = new Datos_Personales();

            // Asignar fecha actual por defecto a la receta
            Receta.FechaEmision = DateTime.Now;
            Receta.Activo = true;
        }
    }
}