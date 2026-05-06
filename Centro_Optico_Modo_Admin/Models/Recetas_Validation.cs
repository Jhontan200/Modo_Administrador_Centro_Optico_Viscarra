using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace Centro_Optico_Modo_Admin.Models
{
    [MetadataType(typeof(RecetasMetaData))]
    public partial class Recetas
    {
        // Clase parcial para vincular los metadatos
    }

    public class RecetasMetaData
    {
        [Display(Name = "ID Receta")]
        public int RecetaID { get; set; }

        [Required(ErrorMessage = "Debe seleccionar un paciente/usuario.")]
        [Display(Name = "Paciente")]
        public int UsuarioID { get; set; }

        // --- Ojo Derecho ---
        [Display(Name = "OD Esfera")]
        // Se usa typeof(decimal) y strings para evitar conflictos de cultura (punto vs coma)
        [Range(typeof(decimal), "-30.00", "30.00", ErrorMessage = "Valor fuera de rango óptico (-30.00 a 30.00).")]
        public Nullable<decimal> OjoDerecho_Esfera { get; set; }

        [Display(Name = "OD Cilindro")]
        [Range(typeof(decimal), "-15.00", "15.00", ErrorMessage = "Valor fuera de rango (-15.00 a 15.00).")]
        public Nullable<decimal> OjoDerecho_Cilindro { get; set; }

        [Display(Name = "OD Eje")]
        [Range(0, 180, ErrorMessage = "El eje debe estar entre 0 y 180°.")]
        public Nullable<int> OjoDerecho_Eje { get; set; }

        // --- Ojo Izquierdo ---
        [Display(Name = "OI Esfera")]
        [Range(typeof(decimal), "-30.00", "30.00", ErrorMessage = "Valor fuera de rango óptico (-30.00 a 30.00).")]
        public Nullable<decimal> OjoIzquierdo_Esfera { get; set; }

        [Display(Name = "OI Cilindro")]
        [Range(typeof(decimal), "-15.00", "15.00", ErrorMessage = "Valor fuera de rango (-15.00 a 15.00).")]
        public Nullable<decimal> OjoIzquierdo_Cilindro { get; set; }

        [Display(Name = "OI Eje")]
        [Range(0, 180, ErrorMessage = "El eje debe estar entre 0 y 180°.")]
        public Nullable<int> OjoIzquierdo_Eje { get; set; }

        // --- Datos Generales ---
        [Display(Name = "Distancia Pupilar (mm)")]
        [Range(typeof(decimal), "40.00", "80.00", ErrorMessage = "Distancia pupilar no válida (40.00 a 80.00 mm).")]
        public Nullable<decimal> DistanciaPupilar { get; set; }

        [Required(ErrorMessage = "La fecha de emisión es obligatoria.")]
        [Display(Name = "Fecha de Emisión")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public Nullable<System.DateTime> FechaEmision { get; set; }

        [Display(Name = "Estado")]
        public Nullable<bool> Activo { get; set; }
    }
}