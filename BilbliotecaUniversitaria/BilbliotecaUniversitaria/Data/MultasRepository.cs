using BibliotecaUniversitaria.Models;
using BibliotecaUniversitaria.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;

namespace BibliotecaUniversitaria.Data
{
    public class MultasRepository
    {
        private readonly string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // 1. MÉTODO PARA GENERAR MULTAS AUTOMÁTICAMENTE
        public void GenerarMultasVencidas()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Buscamos préstamos activos que ya vencieron y que NO tengan multa aún
                string query = @"
                    SELECT p.IdPrestamo, p.IdUsuario, p.FechaVencimiento
                    FROM Prestamos p
                    WHERE p.Estado = 'Activo' 
                    AND p.FechaVencimiento < GETDATE()
                    AND NOT EXISTS (SELECT 1 FROM Multas m WHERE m.IdPrestamo = p.IdPrestamo)";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int idPrestamo = (int)reader["IdPrestamo"];
                        int idUsuario = (int)reader["IdUsuario"];
                        DateTime fechaVencimiento = (DateTime)reader["FechaVencimiento"];

                        // Calculamos el monto usando la clase de tu compañera
                        decimal monto = MultasService.CalcularMulta(fechaVencimiento, DateTime.Now);

                        if (monto > 0)
                        {
                            RegistrarMulta(idUsuario, idPrestamo, monto);
                        }
                    }
                }
            }
        }

        public void RegistrarMulta(int idUsuario, int idPrestamo, decimal monto)
        {
            
            if (monto <= 0 || monto > 2000)
                throw new ArgumentOutOfRangeException(nameof(monto));

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string query = @"
                    INSERT INTO Multas (IdUsuario, IdPrestamo, Monto, Pagada, FechaMulta)
                    VALUES (@IdUsuario, @IdPrestamo, @Monto, 0, GETDATE())";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@IdPrestamo", idPrestamo);
                    cmd.Parameters.AddWithValue("@Monto", monto);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public bool PagarMulta(int idMulta)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                try
                {
                    SqlCommand cmd = new SqlCommand("sp_PagarMulta", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdMulta", idMulta);
                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch
                {
                    return false;
                }
            }
        }

        // Metodo para obtener todas las multas.
        public List<Multa> ObtenerTodasLasMultas()
        {
            List<Multa> lista = new List<Multa>();
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                string query = @"
                    SELECT m.IdMulta, m.IdUsuario, m.IdPrestamo, m.Monto, m.Pagada, m.FechaMulta, u.Nombre AS NombreUsuario
                    FROM Multas m
                    INNER JOIN Usuarios u ON m.IdUsuario = u.IdUsuario
                    ORDER BY m.FechaMulta DESC";

                using (SqlCommand cmd = new SqlCommand(query, cn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Multa
                        {
                            IdMulta = (int)reader["IdMulta"],
                            IdUsuario = (int)reader["IdUsuario"],
                            IdPrestamo = (int)reader["IdPrestamo"],
                            Monto = (decimal)reader["Monto"],
                            Pagada = (bool)reader["Pagada"],
                            FechaMulta = (DateTime)reader["FechaMulta"],

                            // ¡AQUÍ ESTABA EL ERROR! Faltaba asignar el nombre
                            NombreUsuario = reader["NombreUsuario"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public List<Multa> ObtenerMultasPendientes(int idUsuario)
        {
            List<Multa> lista = new List<Multa>();
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                string query = "SELECT * FROM Multas WHERE IdUsuario = @IdUsuario AND Pagada = 0";
                using (SqlCommand cmd = new SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            lista.Add(new Multa
                            {
                                IdMulta = (int)reader["IdMulta"],
                                IdUsuario = (int)reader["IdUsuario"],
                                IdPrestamo = (int)reader["IdPrestamo"],
                                Monto = (decimal)reader["Monto"],
                                Pagada = (bool)reader["Pagada"],
                                FechaMulta = (DateTime)reader["FechaMulta"]
                            });
                        }
                    }
                }
            }
            return lista;
        }

        
    }

}