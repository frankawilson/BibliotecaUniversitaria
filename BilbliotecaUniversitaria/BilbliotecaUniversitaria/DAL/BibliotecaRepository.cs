using Microsoft.IdentityModel.Protocols;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace BilbliotecaUniversitaria.DAL
{

    public class BibliotecaRepository
    {
        private string conexion = @"Server=.;Database=BibliotecaDB;Integrated Security=True;TrustServerCertificate=True;";

        public DataRow Login(string usuario,  string password)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                string sql = "SELECT IdUsuario, Nombre, Permisos From Usuarios WHERE Usuario = @u AND Password = @p";
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);
                da.SelectCommand.Parameters.AddWithValue("@u", usuario);
                da.SelectCommand.Parameters.AddWithValue("@p", password);

                DataTable dt = new DataTable();
                da.Fill(dt);
                return dt.Rows.Count > 0 ? dt.Rows[0] : null;
            }
        }
        public int VerStock(int idLibro)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT Stock FROM Libros WHERE IdLibro = @id", conn);
                cmd.Parameters.AddWithValue("@id", idLibro);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }
        public void GuardarPrestamo(int idUsuario, int idLibro)
        {
            using (SqlConnection conn = new SqlConnection(conexion))
            {
                conn.Open();

                string sqlPrestamo = "INSERT INTO Prestamos (IdUsuario, IdLibro, FechaPrestamo, FechaVencimiento, Estado) VALUES (@u, @l, GETDATE(), DATEADD(day, 7, GETDATE()), 'Activo')";
                SqlCommand cmd1 = new SqlCommand(sqlPrestamo, conn);
                cmd1.Parameters.AddWithValue("@u", idUsuario);
                cmd1.Parameters.AddWithValue("@l", idLibro);
                cmd1.ExecuteNonQuery();

                SqlCommand cmd2 = new SqlCommand("UPDATE Libros SET Stock = Stock - 1 WHERE IdLibro = @l", conn);
                cmd2.Parameters.AddWithValue("@l", idLibro);
                cmd2.ExecuteNonQuery();
            }
        }
    }
}