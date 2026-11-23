using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BilbliotecaUniversitaria.Security
{

    public static class SesionActual
    {
        public static int IdUsuario { get; set; }
        public static string Nombre { get; set; }
        public static string Usuario { get; set; }
        public static string Permisos { get; set; }

        public static bool EsAdmin = Permisos == "Admin";

        public static void CerrarSesion()
        {
            IdUsuario = 0;
            Nombre = "";
            Permisos = "";
        }
    }
}
