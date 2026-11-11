using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BilbliotecaUniversitaria
{
    public partial class PrestamosAdminWindow : Window
    {
        

        // Cadena de conexión
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private int idUsuarioActual;
        private string nombreUsuario;
        public PrestamosAdminWindow(int idUsuario, string nombre)
        {
            InitializeComponent();

            txtBuscar.Text = "🔍Buscar por libro, ISBN o usuario...";
            txtBuscar.Foreground = Brushes.DarkCyan;

            idUsuarioActual = idUsuario;
            nombreUsuario = nombre;
            // lblBienvenida.Content =
            //"Bienvenido(a) " +perim+ nombreUsuario + "!";

            CargarBienvenida();
            CargarPrestamos();
            CargarCantidadPrestamos();
            AjustarAlturaTabla();
        }

        private void CargarBienvenida()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string consulta = @"
        SELECT Permisos
        FROM Usuarios
        WHERE IdUsuario = @IdUsuario";

                SqlCommand cmd = new SqlCommand(consulta, cn);
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuarioActual);

                string rol = cmd.ExecuteScalar()?.ToString() ?? "Usuario";

                lblBienvenida.Content =
                    $"Bienvenido(a) {rol} {nombreUsuario}!";
            }
        }

        private void CargarPrestamos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                    SELECT
                        p.IdPrestamo,
                        u.Nombre AS Usuario,
                        l.Titulo AS Libro,
                        p.FechaPrestamo,
                        p.FechaVencimiento,
                        p.Estado
                    FROM Prestamos p
                    INNER JOIN Usuarios u
                        ON p.IdUsuario = u.IdUsuario
                    INNER JOIN Libros l
                        ON p.IdLibro = l.IdLibro";

                SqlDataAdapter da =
                    new SqlDataAdapter(sql, cn);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgPrestamos.ItemsSource =
                    dt.DefaultView;
            }
        }

        private void CargarCantidadPrestamos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string consulta = @"
                SELECT COUNT(*)
                FROM Prestamos";

                SqlCommand cmd =
                    new SqlCommand(consulta, cn);

                int cantidad =
                    Convert.ToInt32(cmd.ExecuteScalar());

                txtCantidadPrestados.Text =
                    cantidad.ToString();
            }
        }
        private void VerPrestamo_Click(object sender, RoutedEventArgs e)
        {
            Button boton = sender as Button;

            DataRowView fila =
                boton.DataContext as DataRowView;

            MessageBox.Show(
                "Libro: " + fila["Libro"].ToString());
        }

        private void Devolver_Click(object sender, RoutedEventArgs e)
        {
            Button boton = sender as Button;

            DataRowView fila =
                boton.DataContext as DataRowView;

            int idPrestamo =
                Convert.ToInt32(fila["IdPrestamo"]);

            string libro =
                fila["Libro"].ToString();

            MessageBox.Show(
                $"¿Desea devolver el libro '{libro}'?\n\nID del préstamo: {idPrestamo}");

            CargarCantidadPrestamos();
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtBuscar.Text ==
                "🔍Buscar por libro, ISBN o usuario...")
                return;

            DataView vista =
                dgPrestamos.ItemsSource as DataView;

            if (vista != null)
            {
                string texto = txtBuscar.Text.Replace("'", "''");

                vista.RowFilter =
                    $"Convert(IdPrestamo,'System.String') LIKE '%{texto}%' " +
                    $"OR Usuario LIKE '%{texto}%' " +
                    $"OR Libro LIKE '%{texto}%'";
                    
                AjustarAlturaTabla();

            }
        }

        private void txtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscar.Text ==
                "🔍Buscar por libro, ISBN o usuario...")
            {
                txtBuscar.Text = "";
                txtBuscar.Foreground = Brushes.Black;
            }
        }

        private void txtBuscar_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscar.Text =
                    "🔍Buscar por libro, ISBN o usuario...";

                txtBuscar.Foreground =
                    Brushes.Gray;
            }
        }

        private void btnInicio_Click(object sender, RoutedEventArgs e)
        {
            HomeLoginWindow ventana =
                new HomeLoginWindow();

            ventana.Show();

            this.Close();
        }
        private void AjustarAlturaTabla()
        {
            dgPrestamos.UpdateLayout();

            double altura =
                dgPrestamos.ColumnHeaderHeight +
                (dgPrestamos.Items.Count * 35);

            dgPrestamos.Height = altura;

            BordePrestamos.Height = altura + 10;
        }
        private void btnPréstamos_Click(object sender, RoutedEventArgs e)
        {
            PrestamosAdminWindow ventana =
                new PrestamosAdminWindow(
                    idUsuarioActual,
                    nombreUsuario);

            ventana.Show();

            this.Close();
        }

        private void btnCatalogo_Click(object sender, RoutedEventArgs e)         
        {
            CatalogoWindow ventana =
                    new CatalogoWindow(idUsuarioActual, nombreUsuario);

            ventana.Show();

            this.Close();

        }

        private void btnUsuarios_Click(object sender, RoutedEventArgs e) { }

        private void btnMultas_Click(object sender, RoutedEventArgs e) { }

        private void btnReportes_Click(object sender, RoutedEventArgs e) { }

        private void btnConfiguración_Click(object sender, RoutedEventArgs e) { }

        private void btnAyuda_Click(object sender, RoutedEventArgs e) { }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            Application.Current.Shutdown();
        }

        private void dgPrestamos_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        private void dgPrestamos_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}