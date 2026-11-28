using System;

namespace BibliotecaUniversitaria.Models
{
    public class Multa
    {
        public int IdMulta { get; set; }
        public int IdUsuario { get; set; }
        public int IdPrestamo { get; set; }
        public string TituloLibro { get; set; }
        public decimal Monto { get; set; }
        public bool Pagada { get; set; }
        public DateTime FechaMulta { get; set; }
        public string NombreUsuario { get; set; }
    }
}