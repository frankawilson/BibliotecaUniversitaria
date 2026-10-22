using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;

namespace BilbliotecaUniversitaria
{
    public partial class NuevoPrestamoPage : Page
    {
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private int idLibro;

        public NuevoPrestamoPage(int libroId, string titulo)
        {
            InitializeComponent();

            idLibro = libroId;
            txtLibro.Text = titulo;

            CargarUsuarios();
        }

        private void CargarUsuarios()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT IdUsuario, Nombre FROM Usuarios",
                    cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbUsuarios.ItemsSource = dt.DefaultView;
                cmbUsuarios.DisplayMemberPath = "Nombre";
                cmbUsuarios.SelectedValuePath = "IdUsuario";
            }
        }

        private void GuardarPrestamo_Click(
            object sender,
            RoutedEventArgs e)
        {
            if (cmbUsuarios.SelectedValue == null)
            {
                MessageBox.Show("Seleccione un usuario.");
                return;
            }

            int idUsuario =
                Convert.ToInt32(cmbUsuarios.SelectedValue);

            using (SqlConnection cn =
                   new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                INSERT INTO Prestamos
                (
                    IdUsuario,
                    IdLibro,
                    FechaPrestamo,
                    FechaVencimiento,
                    Estado
                )
                VALUES
                (
                    @IdUsuario,
                    @IdLibro,
                    GETDATE(),
                    DATEADD(DAY,7,GETDATE()),
                    'Activo'
                )";

                SqlCommand cmd =
                    new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue(
                    "@IdUsuario",
                    idUsuario);

                cmd.Parameters.AddWithValue(
                    "@IdLibro",
                    idLibro);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Préstamo registrado correctamente.");
            }
        }
    }
}