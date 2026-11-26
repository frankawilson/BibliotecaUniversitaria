using System.Text.RegularExpressions;

namespace BibliotecaUniversitaria.Services
{
    public static class ValidacionesService
    {
        public static bool ValidarCorreo(string correo)
        {
            if (string.IsNullOrWhiteSpace(correo)) return false;
            string patron = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$";
            return Regex.IsMatch(correo, patron);
        }

        public static bool ValidarTelefono(string telefono)
        {
            if (string.IsNullOrWhiteSpace(telefono)) return false;
            string patron = @"^[0-9]{8}$";
            return Regex.IsMatch(telefono, patron);
        }
    }
}