using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;


namespace BibliotecaUniversitaria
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
    }
}