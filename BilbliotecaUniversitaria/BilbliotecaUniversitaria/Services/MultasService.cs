using System;

namespace BibliotecaUniversitaria.Services
{
    public static class MultasService
    {
        private const decimal MultaPorDia = 50m;
        private const decimal MultaMaxima = 2000m;

        public static decimal CalcularMulta(DateTime fechaVencimiento, DateTime fechaDevolucion)
        {
            int diasAtraso = (fechaDevolucion.Date - fechaVencimiento.Date).Days;

            if (diasAtraso <= 0) return 0m;

            decimal multa = diasAtraso * MultaPorDia;
            return Math.Min(multa, MultaMaxima);
        }
    }
}