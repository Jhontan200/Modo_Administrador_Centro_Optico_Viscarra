using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using Centro_Optico_Modo_Admin.Models;
using System.Linq;
using System.Web;

namespace Centro_Optico_Modo_Admin.Models
{
    public class UsuarioRegistroVM
    {
        public Usuarios Usuario { get; set; }
        public Datos_Personales DatosPersonales { get; set; }

        [DataType(DataType.Password)]
        public string PasswordTemporal { get; set; }

        [DataType(DataType.Password)]
        [Compare("PasswordTemporal", ErrorMessage = "Las contraseñas no coinciden.")]
        public string ConfirmarPassword { get; set; }

        public UsuarioRegistroVM()
        {
            Usuario = new Usuarios();
            DatosPersonales = new Datos_Personales();
        }
    }
}