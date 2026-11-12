using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BilbliotecaUniversitaria
{
    public partial class UsuarioPrestamosWindow : Window
    {


        // Cadena de conexión
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private int idUsuarioActual;
        private string nombreUsuario;
        public UsuarioPrestamosWindow(int idUsuario, string nombre)
        {
            InitializeComponent();

            txtBuscar.Text = "🔍Buscar por libro, ISBN o usuario...";
            txtBuscar.Foreground = Brushes.DarkCyan;

            idUsuarioActual = idUsuario;
            nombreUsuario = nombre;

            idUsuarioActual = idUsuario;
            nombreUsuario = nombre;

            lblBienvenida.Content =
             "Bienvenido(a) " + nombreUsuario + "!";

            MostrarAlertasVencimiento();
            CargarPrestamos();
            CargarCantidadPrestamos();
            CargarCantidadVencidos();
            AjustarAlturaTabla();
            CargarProximosVencer();
            
        }

        private void CargarPrestamos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                        SELECT
                            p.IdPrestamo,
                            p.IdLibro,
                            u.Nombre AS Usuario,
                            l.Titulo AS Libro,
                            p.FechaPrestamo,
                            p.FechaVencimiento,
                            CASE
                                WHEN p.Estado = 'Devuelto'
                                    THEN 'Devuelto'
                                WHEN p.FechaVencimiento < GETDATE()
                                    THEN 'Vencido'
                                ELSE 'Activo'
                            END AS Estado
                        FROM Prestamos p
                        INNER JOIN Usuarios u
                            ON p.IdUsuario = u.IdUsuario
                        INNER JOIN Libros l
                            ON p.IdLibro = l.IdLibro
                        WHERE p.IdUsuario = @IdUsuario
                        AND p.Estado = 'Activo'";


                SqlCommand cmd =
                    new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue(
                    "@IdUsuario",
                    idUsuarioActual);

                SqlDataAdapter da =
                    new SqlDataAdapter(cmd);

                DataTable dt =
                    new DataTable();

                da.Fill(dt);

                dgPrestamos.ItemsSource =
                    dt.DefaultView;
            }
        }

        private void CargarProximosVencer()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
            SELECT COUNT(*)
            FROM Prestamos
            WHERE Estado = 'Activo'
            AND FechaVencimiento > GETDATE()
            AND FechaVencimiento <= DATEADD(DAY, 2, GETDATE())";

                SqlCommand cmd = new SqlCommand(sql, cn);

                int cantidad = Convert.ToInt32(cmd.ExecuteScalar());

                txtProximosVencer.Text = cantidad.ToString();
            }
        }
        private void MostrarAlertasVencimiento()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sqlProximos = @"
                                    SELECT COUNT(*)
                                    FROM Prestamos
                                    WHERE Estado = 'Activo'
                                    AND IdUsuario = @IdUsuario
                                    AND FechaVencimiento > GETDATE()
                                    AND FechaVencimiento <= DATEADD(DAY, 2, GETDATE())";

                string sqlVencidos = @"
                                    SELECT COUNT(*)
                                    FROM Prestamos
                                    WHERE Estado = 'Activo'
                                    AND IdUsuario = @IdUsuario
                                    AND FechaVencimiento < GETDATE()";

                SqlCommand cmdVencidos = new SqlCommand(sqlVencidos, cn);
                cmdVencidos.Parameters.AddWithValue("@IdUsuario", idUsuarioActual);

                int vencidos = Convert.ToInt32(cmdVencidos.ExecuteScalar());

                SqlCommand cmdProximos = new SqlCommand(sqlProximos, cn);
                cmdProximos.Parameters.AddWithValue("@IdUsuario", idUsuarioActual);

                int proximos = Convert.ToInt32(cmdProximos.ExecuteScalar());

                if (proximos > 0 || vencidos > 0)
                {
                    MessageBox.Show(
                        $"⚠️ Vencidos: {vencidos}\n" +
                        $"⏰ Próximos a vencer: {proximos}",
                        "Alertas de préstamos",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                }
            }
        }

        private void CargarCantidadPrestamos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string consulta = @"
                                SELECT COUNT(*)
                                FROM Prestamos
                                WHERE IdUsuario = @IdUsuario
                                AND Estado = 'Activo'";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                cmd.Parameters.AddWithValue(
                    "@IdUsuario",
                    idUsuarioActual);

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
            DataRowView fila = boton.DataContext as DataRowView;

            int idPrestamo = Convert.ToInt32(fila["IdPrestamo"]);
            int idLibro = Convert.ToInt32(fila["IdLibro"]);

            MessageBoxResult respuesta = MessageBox.Show(
                "¿Desea devolver este libro?",
                "Confirmar devolución",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (respuesta != MessageBoxResult.Yes)
                return;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                SqlTransaction transaccion = cn.BeginTransaction();

                try
                {
                    string sqlDevolver = @"
                                        UPDATE Prestamos
                                        SET Estado = 'Devuelto'
                                        WHERE IdPrestamo = @IdPrestamo";

                    SqlCommand cmdDevolver =
                        new SqlCommand(sqlDevolver, cn, transaccion);

                    cmdDevolver.Parameters.AddWithValue(
                        "@IdPrestamo",
                        idPrestamo);

                    cmdDevolver.ExecuteNonQuery();

                    string sqlStock = @"
                                    UPDATE Libros
                                    SET Stock = Stock + 1
                                    WHERE IdLibro = @IdLibro";

                    SqlCommand cmdStock =
                        new SqlCommand(sqlStock, cn, transaccion);

                    cmdStock.Parameters.AddWithValue(
                        "@IdLibro",
                        idLibro);

                    cmdStock.ExecuteNonQuery();

                    transaccion.Commit();

                    MessageBox.Show("Libro devuelto correctamente.");

                    CargarPrestamos();
                    CargarCantidadPrestamos();
                    AjustarAlturaTabla();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();

                    MessageBox.Show(
                        "Error: " + ex.Message);
                }
            }
        }

        private void CargarCantidadVencidos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string consulta = @"
                    SELECT COUNT(*)
                    FROM Prestamos
                    WHERE IdUsuario = @IdUsuario
                    AND Estado = 'Activo'
                    AND FechaVencimiento < GETDATE()";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                cmd.Parameters.AddWithValue(
                    "@IdUsuario",
                    idUsuarioActual);

                int cantidad =
                    Convert.ToInt32(cmd.ExecuteScalar());

                txtCantidadVencidos.Text =
                    cantidad.ToString();
            }
        }

        private void Renovar_Click(object sender, RoutedEventArgs e)
        {
            Button boton = sender as Button;
            DataRowView fila = boton.DataContext as DataRowView;

            int idPrestamo = Convert.ToInt32(fila["IdPrestamo"]);
            DateTime fechaVencimiento = Convert.ToDateTime(fila["FechaVencimiento"]);


            if (fila["Estado"].ToString() == "Vencido")
            {
                MessageBox.Show("No puede renovar un préstamo vencido.");
                return;
            }

            MessageBoxResult respuesta = MessageBox.Show(
                "¿Desea renovar este préstamo por 15 días más?",
                "Renovar préstamo",
                MessageBoxButton.YesNo,
                MessageBoxImage.Question);

            if (respuesta != MessageBoxResult.Yes)
                return;

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                        UPDATE Prestamos
                        SET FechaVencimiento =
                            DATEADD(DAY, 5, GETDATE())
                        WHERE IdPrestamo = @IdPrestamo
                        AND Estado = 'Activo'";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue(
                    "@IdPrestamo",
                    idPrestamo);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                    "Préstamo renovado correctamente.");

                CargarPrestamos();
                CargarCantidadPrestamos();
                CargarCantidadVencidos();
            }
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
            UsuarioPrestamosWindow ventana =
                new UsuarioPrestamosWindow(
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
            HomeLoginWindow ventana =
                new HomeLoginWindow();

            ventana.Show();
            this.Close();
        }

        private void dgPrestamos_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        private void dgPrestamos_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}