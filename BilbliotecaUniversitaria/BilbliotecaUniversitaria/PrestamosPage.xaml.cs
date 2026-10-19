using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static System.Net.Mime.MediaTypeNames;
namespace BilbliotecaUniversitaria
{
    public partial class PrestamosPage : Page
    {
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public PrestamosPage()
        {
            InitializeComponent();
            CargarPrestamos();
        }
       

        public void FiltrarPrestamos(string texto)
        {
            if (string.IsNullOrWhiteSpace(texto))
            {
                CargarPrestamos();
                return;
            }

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string consulta = @"
        SELECT
            p.IdPrestamo,
            u.Nombre AS Usuario,
            l.Titulo AS Libro,
            l.ISBN,
            p.FechaPrestamo,
            p.FechaVencimiento,
            p.Estado
        FROM Prestamos p
        INNER JOIN Usuarios u
            ON p.IdUsuario = u.IdUsuario
        INNER JOIN Libros l
            ON p.IdLibro = l.IdLibro
        WHERE u.Nombre LIKE @texto
           OR l.Titulo LIKE @texto
           OR l.ISBN LIKE @texto";

                SqlDataAdapter da = new SqlDataAdapter(consulta, cn);
                da.SelectCommand.Parameters.AddWithValue(
                    "@texto",
                    "%" + texto + "%");

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgPrestamos.ItemsSource = dt.DefaultView;
            }
        }

                private void CargarPrestamos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string consulta = @"
                SELECT
                    p.IdPrestamo,
                    u.Nombre AS Usuario,
                    l.Titulo AS Libro,
                    l.ISBN,
                    p.FechaPrestamo,
                    p.FechaVencimiento,
                    p.Estado
                FROM Prestamos p
                INNER JOIN Usuarios u
                    ON p.IdUsuario = u.IdUsuario
                INNER JOIN Libros l
                    ON p.IdLibro = l.IdLibro";

                SqlDataAdapter da = new SqlDataAdapter(consulta, cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgPrestamos.ItemsSource = dt.DefaultView;
            }
        }
    }
}