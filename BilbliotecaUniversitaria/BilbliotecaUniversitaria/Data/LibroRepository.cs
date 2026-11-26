using BibliotecaUniversitaria.Models; 
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Windows;

namespace BibliotecaUniversitaria.Data
{
    public class LibroRepository
    {
        private string conexion = "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public List<Libro> ObtenerTodos()
        {
            List<Libro> lista = new List<Libro>();
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                string sql = @"
                    SELECT L.IdLibro, L.Titulo, L.Autor, L.ISBN, L.Stock,
                           CASE WHEN L.Stock > 0 THEN 'Disponible' ELSE 'Prestado' END AS Estado
                    FROM Libros L ORDER BY L.Titulo";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Libro
                        {
                            IdLibro = (int)reader["IdLibro"],
                            Titulo = reader["Titulo"].ToString(),
                            Autor = reader["Autor"].ToString(),
                            ISBN = reader["ISBN"].ToString(),
                            Stock = (int)reader["Stock"],
                            Estado = reader["Estado"].ToString()
                        });
                    }
                }
            }
            return lista;
        }

        public bool PrestarLibro(int idUsuario, int idLibro)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                try
                {
                    // Usamos el Stored Procedure
                    SqlCommand cmd = new SqlCommand("sp_RegistrarPrestamo", cn);
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);
                    cmd.Parameters.AddWithValue("@IdLibro", idLibro);

                    cmd.ExecuteNonQuery();
                    return true;
                }
                catch (SqlException ex)
                {
                    // Capturamos los errores lanzados por el SP (ej: "No hay ejemplares")
                    MessageBox.Show(ex.Message, "Error en Préstamo", MessageBoxButton.OK, MessageBoxImage.Warning);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                    return false;
                }
            }
        }

        public int ObtenerPrestamosActivos(int idUsuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Prestamos WHERE IdUsuario = @Id AND Estado = 'Activo'", cn);
                cmd.Parameters.AddWithValue("@Id", idUsuario);
                return (int)cmd.ExecuteScalar();
            }
        }

        public string ObtenerRolUsuario(int idUsuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Permisos FROM Usuarios WHERE IdUsuario = @Id", cn);
                cmd.Parameters.AddWithValue("@Id", idUsuario);
                return cmd.ExecuteScalar()?.ToString() ?? "Usuario";
            }
        }

        public bool TieneLibrosVencidos(int idUsuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Prestamos WHERE IdUsuario = @Id AND Estado = 'Activo' AND FechaVencimiento < GETDATE()", cn);
                cmd.Parameters.AddWithValue("@Id", idUsuario);
                return (int)cmd.ExecuteScalar() > 0;
            }
        }
    }
}