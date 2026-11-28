using BibliotecaUniversitaria.Models;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlTypes;
using System.Windows;

namespace BibliotecaUniversitaria.Data
{
    public class MultasRepository
    {
        private readonly string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Generar Multas
        public void GenerarMultasVencidas()
        {
            List<(int IdPrestamo, int IdUsuario, DateTime FechaVencimiento)> prestamosVencidos
                = new List<(int, int, DateTime)>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string query = @"
                    SELECT p.IdPrestamo, p.IdUsuario, p.FechaVencimiento
                    FROM Prestamos p
                    WHERE p.Estado = 'Activo'
                    AND p.FechaVencimiento < GETDATE()
                    AND NOT EXISTS (
                        SELECT 1
                        FROM Multas m
                        WHERE m.IdPrestamo = p.IdPrestamo
                    )";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        prestamosVencidos.Add((
                            Convert.ToInt32(reader["IdPrestamo"]),
                            Convert.ToInt32(reader["IdUsuario"]),
                            Convert.ToDateTime(reader["FechaVencimiento"])
                        ));
                    }
                }
            }

            // Registrar multas después de cerrar el lector
            foreach (var prestamo in prestamosVencidos)
            {
                decimal monto =
                    BibliotecaUniversitaria.Services.MultasService.CalcularMulta(
                        prestamo.FechaVencimiento,
                        DateTime.Now
                    );

                if (monto > 0)
                {
                    RegistrarMulta(
                        prestamo.IdUsuario,
                        prestamo.IdPrestamo,
                        monto
                    );
                }
            }
        }

        // Registrar Multa
        public void RegistrarMulta(int idUsuario, int idPrestamo, decimal monto)
        {
            if (monto <= 0 || monto > 2000)
                throw new ArgumentOutOfRangeException(nameof(monto));

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string query = @"
                    INSERT INTO Multas
                    (IdUsuario, IdPrestamo, Monto, Pagada, FechaMulta)
                    VALUES
                    (@IdUsuario, @IdPrestamo, @Monto, 0, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@IdPrestamo", idPrestamo);
                    cmd.Parameters.AddWithValue("@Monto", monto);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        // Pagar Multa
        public bool PagarMulta(int idMulta)
        {
            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    string query = @"
                UPDATE Multas
                SET Pagada = 1
                WHERE IdMulta = @IdMulta
                AND Pagada = 0";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.Add("@IdMulta", SqlDbType.Int).Value = idMulta;

                        int filasAfectadas = cmd.ExecuteNonQuery();

                        return filasAfectadas > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Error al pagar multa: " + ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error
                );

                return false;
            }
        }

        // Obtener todas las multas
        public List<Multa> ObtenerTodasLasMultas()
        {
            List<Multa> lista = new List<Multa>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string query = @"
                        SELECT
                            m.IdMulta,
                            m.IdUsuario,
                            m.IdPrestamo,
                            m.Monto,
                            m.Pagada,
                            m.FechaMulta,
                            u.Nombre AS NombreUsuario,
                            l.Titulo AS TituloLibro
                        FROM Multas m
                        LEFT JOIN Usuarios u ON m.IdUsuario = u.IdUsuario
                        LEFT JOIN Prestamos p ON m.IdPrestamo = p.IdPrestamo
                        LEFT JOIN Libros l ON p.IdLibro = l.IdLibro
                        ORDER BY m.FechaMulta DESC";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Multa
                        {
                            IdMulta = Convert.ToInt32(reader["IdMulta"]),
                            IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                            IdPrestamo = Convert.ToInt32(reader["IdPrestamo"]),
                            Monto = Convert.ToDecimal(reader["Monto"]),
                            Pagada = Convert.ToBoolean(reader["Pagada"]),
                            FechaMulta = Convert.ToDateTime(reader["FechaMulta"]),
                            NombreUsuario = reader["NombreUsuario"] == DBNull.Value
                                    ? "Usuario desconocido"
                                    : reader["NombreUsuario"].ToString(),
                            TituloLibro = reader["TituloLibro"] == DBNull.Value
                                    ? "Libro eliminado"
                                    : reader["TituloLibro"].ToString() 
                        });
                    }
                }
            }

            return lista;
        }

        //  Multas Pendientes del Usuario
        public List<Multa> ObtenerMultasPendientes(int idUsuario)
        {
            List<Multa> lista = new List<Multa>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string query = @"
                        SELECT
                            m.IdMulta,
                            m.IdUsuario,
                            m.IdPrestamo,
                            m.Monto,
                            m.Pagada,
                            m.FechaMulta,
                            u.Nombre AS NombreUsuario,
                            l.Titulo AS TituloLibro
                        FROM Multas m
                        LEFT JOIN Usuarios u ON m.IdUsuario = u.IdUsuario
                        LEFT JOIN Prestamos p ON m.IdPrestamo = p.IdPrestamo
                        LEFT JOIN Libros l ON p.IdLibro = l.IdLibro
                        WHERE m.IdUsuario = @IdUsuario
                        AND m.Pagada = 0
                        ORDER BY m.FechaMulta DESC";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Multa
                            {
                                IdMulta = Convert.ToInt32(reader["IdMulta"]),
                                IdUsuario = Convert.ToInt32(reader["IdUsuario"]),
                                IdPrestamo = Convert.ToInt32(reader["IdPrestamo"]),
                                Monto = Convert.ToDecimal(reader["Monto"]),
                                Pagada = Convert.ToBoolean(reader["Pagada"]),
                                FechaMulta = Convert.ToDateTime(reader["FechaMulta"]),
                                NombreUsuario = reader["NombreUsuario"] == DBNull.Value
                                                ? "Usuario desconocido"
                                                : reader["NombreUsuario"].ToString(),
                                TituloLibro = reader["TituloLibro"] == DBNull.Value
                                                 ? "Libro eliminado"
                                                : reader["TituloLibro"].ToString()
                            });
                        }
                    }
                }
            }

            return lista;
        }
    }
}