using BilbliotecaUniversitaria.DAL;
using BilbliotecaUniversitaria.Security;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BilbliotecaUniversitaria.Services
{
    public class BibliotecaService
    {
        private BibliotecaRepository repo = new BibliotecaRepository();
        public bool IniciarSesion(string usuario, string password)
        {
            DataRow fila = repo.Login(usuario, password);
            if (fila == null) return false;

            SesionActual.IdUsuario = Convert.ToInt32(fila["IdUsuario"]);
            SesionActual.Nombre = fila["Nombre"].ToString();
            SesionActual.Permisos = fila["Permisos"].ToString();
            return true;
        }

        public string PresentarLibro(int idLibro)
        {
            if (SesionActual.IdUsuario == 0)
                return "Inicie Sesion Primero";
            if (repo.VerStock(idLibro) <= 0)
                return "No hay libros Disponibles";

            repo.GuardarPrestamo(SesionActual.IdUsuario, idLibro);
            return "ok";
        }
    }
}
