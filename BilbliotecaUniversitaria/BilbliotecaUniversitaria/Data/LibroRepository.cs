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
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // OBTENER TODOS LOS LIBROS
        public List<Libro> ObtenerTodos()
        {
            List<Libro> lista = new List<Libro>();

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                    SELECT L.IdLibro, L.Titulo, L.Autor, L.ISBN, L.Stock,
                    CASE WHEN L.Stock > 0 THEN 'Disponible'
                    ELSE 'Prestado' END AS Estado
                    FROM Libros L
                    ORDER BY L.Titulo";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        lista.Add(new Libro
                        {
                            IdLibro = Convert.ToInt32(reader["IdLibro"]),
                            Titulo = reader["Titulo"].ToString(),
                            Autor = reader["Autor"].ToString(),
                            ISBN = reader["ISBN"].ToString(),
                            Stock = Convert.ToInt32(reader["Stock"]),
                            Estado = reader["Estado"].ToString()
                        });
                    }
                }
            }

            return lista;
        }

        // PRESTAR LIBRO POR 5 MINUTOS
        public bool PrestarLibro(int idUsuario, int idLibro)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                using (SqlTransaction transaccion = cn.BeginTransaction())
                {
                    try
                    {
                        string verificar = @"
                            SELECT Stock
                            FROM Libros
                            WHERE IdLibro = @IdLibro";

                        int stock;

                        using (SqlCommand cmd = new SqlCommand(verificar, cn, transaccion))
                        {
                            cmd.Parameters.Add("@IdLibro", SqlDbType.Int).Value = idLibro;

                            object resultado = cmd.ExecuteScalar();

                            if (resultado == null || resultado == DBNull.Value)
                                throw new Exception("El libro no existe.");

                            stock = Convert.ToInt32(resultado);
                        }

                        if (stock <= 0)
                            throw new Exception("No hay ejemplares disponibles.");

                        string insertar = @"
                            INSERT INTO Prestamos
                            (IdUsuario, IdLibro, FechaPrestamo, FechaVencimiento, Estado)
                            VALUES
                            (@IdUsuario, @IdLibro, GETDATE(),
                            DATEADD(MINUTE, 5, GETDATE()), 'Activo')";

                        using (SqlCommand cmd = new SqlCommand(insertar, cn, transaccion))
                        {
                            cmd.Parameters.Add("@IdUsuario", SqlDbType.Int).Value = idUsuario;
                            cmd.Parameters.Add("@IdLibro", SqlDbType.Int).Value = idLibro;

                            cmd.ExecuteNonQuery();
                        }

                        string actualizar = @"
                            UPDATE Libros
                            SET Stock = Stock - 1
                            WHERE IdLibro = @IdLibro
                            AND Stock > 0";

                        using (SqlCommand cmd = new SqlCommand(actualizar, cn, transaccion))
                        {
                            cmd.Parameters.Add("@IdLibro", SqlDbType.Int).Value = idLibro;

                            if (cmd.ExecuteNonQuery() == 0)
                                throw new Exception("No fue posible actualizar el inventario.");
                        }

                        transaccion.Commit();

                        
                        return true;
                    }
                    catch (Exception ex)
                    {
                        transaccion.Rollback();

                        MessageBox.Show(
                            ex.Message,
                            "Error en préstamo",
                            MessageBoxButton.OK,
                            MessageBoxImage.Warning
                        );

                        return false;
                    }
                }
            }
        }

        // OBTENER PRÉSTAMOS ACTIVOS
        public int ObtenerPrestamosActivos(int idUsuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM Prestamos
                    WHERE IdUsuario = @Id
                    AND Estado = 'Activo'";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idUsuario;

                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
        }

        // OBTENER ROL DEL USUARIO
        public string ObtenerRolUsuario(int idUsuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                    SELECT Permisos
                    FROM Usuarios
                    WHERE IdUsuario = @Id";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idUsuario;

                    return cmd.ExecuteScalar()?.ToString() ?? "Usuario";
                }
            }
        }

        // VERIFICAR LIBROS VENCIDOS
        public bool TieneLibrosVencidos(int idUsuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                    SELECT COUNT(*)
                    FROM Prestamos
                    WHERE IdUsuario = @Id
                    AND Estado = 'Activo'
                    AND FechaVencimiento < GETDATE()";

                using (SqlCommand cmd = new SqlCommand(sql, cn))
                {
                    cmd.Parameters.Add("@Id", SqlDbType.Int).Value = idUsuario;

                    return Convert.ToInt32(cmd.ExecuteScalar()) > 0;
                }
            }
        }
    }
}