using BibliotecaUniversitaria.Models;
using BibliotecaUniversitaria.Services;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace BibliotecaUniversitaria.Data
{
    public class MultasRepository
    {
        private readonly string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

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

        public List<Multa> ObtenerTodasLasMultas()
        {
            List<Multa> lista = new List<Multa>();
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                // Hacemos un JOIN para traer el nombre del usuario en vez del ID
                string query = @"
            SELECT m.IdMulta, m.IdUsuario, m.IdPrestamo, m.Monto, m.Pagada, m.FechaMulta, u.Nombre AS Usuario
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
                            FechaMulta = (DateTime)reader["FechaMulta"]
                        });
                    }
                }
            }
            return lista;
        }

    }
}