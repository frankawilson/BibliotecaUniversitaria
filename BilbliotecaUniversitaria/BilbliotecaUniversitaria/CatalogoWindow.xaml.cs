using Microsoft.Data.SqlClient;
using System;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BilbliotecaUniversitaria
{
    public partial class CatalogoWindow : Window
    {

        // Cadena de conexión
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private int idUsuarioActual;
        private string nombreUsuario;
        public CatalogoWindow(int idUsuario, string nombre)
        {
            InitializeComponent();
            CargarLibros();
            
            txtBuscar.Text = "🔍Buscar por nombre de libro o ISBN.";
            txtBuscar.Foreground = Brushes.DarkCyan;

            idUsuarioActual = idUsuario;
            nombreUsuario = nombre;

            CargarLibros();


            lblBienvenida.Content =
             "Bienvenido(a) " + nombreUsuario + "!";

            AjustarAlturaTabla();

        }
        private void CargarLibros()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                try
                {
                    cn.Open();

                    string consulta = @"
                                    SELECT
                                        L.IdLibro,
                                        L.Titulo,
                                        L.Autor,
                                        L.ISBN,
                                        L.Stock,
                                        CASE
                                            WHEN L.Stock > 0
                                            THEN 'Disponible'
                                            ELSE 'Prestado'
                                        END AS Estado
                                    FROM Libros L
                                    ORDER BY L.Titulo";

                    SqlDataAdapter da = new SqlDataAdapter(consulta, cn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgLibros.ItemsSource = dt.DefaultView;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al cargar libros: " + ex.Message);
                }
            }
        }
        private void Prestar_Click(object sender, RoutedEventArgs e)
        {
            Button boton = sender as Button;
            DataRowView fila = boton.DataContext as DataRowView;

            int idLibro = Convert.ToInt32(fila["IdLibro"]);
            string titulo = fila["Titulo"].ToString();
            string estado = fila["Estado"].ToString();
            int stock = Convert.ToInt32(fila["Stock"]);

            if (estado == "Prestado")
            {
                MessageBox.Show("Este libro ya se encuentra prestado.");
                return;
            }

            if (stock <= 0)
            {
                MessageBox.Show("No hay ejemplares disponibles.");
                return;
            }

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                //Obtener el rol del usuario actual
                string queryRol = "SELECT Permisos FROM Usuarios WHERE IdUsuario = @IdUsuario";
                SqlCommand cmdRol = new SqlCommand(queryRol, cn);
                cmdRol.Parameters.AddWithValue("@IdUsuario", idUsuarioActual);
                string rolUsuario = cmdRol.ExecuteScalar()?.ToString() ?? "Usuario";

                // Obtener el límite y cuántos préstamos activos tiene
                int limite = ObtenerLimitePrestamos(rolUsuario);
                int prestamosActuales = ObtenerPrestamosActivos(idUsuarioActual);

                //  Validar la regla del límite de préstamos 
                if (prestamosActuales >= limite)
                {
                    string mensajeLimite = limite == int.MaxValue
                        ? $"Como {rolUsuario}, tienes préstamos ilimitados."
                        : $"Como {rolUsuario}, solo puedes tener {limite} libro(s) prestado(s) a la vez.\nActualmente tienes {prestamosActuales}.";

                    MessageBox.Show(
                        $"Límite alcanzado. {mensajeLimite}",
                        "Préstamo denegado",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning);
                    return;
                }

                // Verificar libros vencidos
                string validarVencidos = @"
                            SELECT COUNT(*)
                            FROM Prestamos
                            WHERE IdUsuario = @IdUsuario
                            AND Estado = 'Activo'
                            AND FechaVencimiento < GETDATE()";

                SqlCommand cmdVencidos = new SqlCommand(validarVencidos, cn);
                cmdVencidos.Parameters.AddWithValue("@IdUsuario", idUsuarioActual);
                int vencidos = Convert.ToInt32(cmdVencidos.ExecuteScalar());

                if (vencidos > 0)
                {
                    MessageBox.Show(
                        "Tiene libros vencidos. Debe devolverlos antes de solicitar nuevos préstamos.");
                    return;
                }

                // Verificar si ya tiene prestado un mismo libro
                string verificar = @"
                        SELECT COUNT(*)
                        FROM Prestamos
                        WHERE IdUsuario = @IdUsuario
                        AND IdLibro = @IdLibro
                        AND Estado = 'Activo'";

                SqlCommand cmdVerificar = new SqlCommand(verificar, cn);
                cmdVerificar.Parameters.AddWithValue("@IdUsuario", idUsuarioActual);
                cmdVerificar.Parameters.AddWithValue("@IdLibro", idLibro);
                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("Ya tiene este libro prestado.");
                    return;
                }

                // Confirmación del préstamo
                MessageBoxResult respuesta = MessageBox.Show(
                    $"¿Desea prestar el libro '{titulo}'?",
                    "Confirmar préstamo",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Question);

                if (respuesta != MessageBoxResult.Yes)
                    return;

                SqlTransaction transaccion = cn.BeginTransaction();

                try
                {
                    string sqlPrestamo = @"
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
                                    DATEADD(MINUTE,5,GETDATE()),
                                    'Activo'
                                )";

                    SqlCommand cmdPrestamo = new SqlCommand(sqlPrestamo, cn, transaccion);
                    cmdPrestamo.Parameters.AddWithValue("@IdUsuario", idUsuarioActual);
                    cmdPrestamo.Parameters.AddWithValue("@IdLibro", idLibro);
                    cmdPrestamo.ExecuteNonQuery();

                    string sqlStock = @"
                            UPDATE Libros
                            SET Stock = Stock - 1
                            WHERE IdLibro = @IdLibro";

                    SqlCommand cmdStock = new SqlCommand(sqlStock, cn, transaccion);
                    cmdStock.Parameters.AddWithValue("@IdLibro", idLibro);
                    cmdStock.ExecuteNonQuery();

                    transaccion.Commit();

                    MessageBox.Show("Libro prestado correctamente.");
                    CargarLibros();
                }
                catch (Exception ex)
                {
                    transaccion.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        // Método para saber el límite según el rol
        private int ObtenerLimitePrestamos(string rol)
        {
            if (rol == "Estudiante") return 2;
            if (rol == "Profesor") return 3;
            if (rol == "Administrador") return int.MaxValue; // Ilimitado
            return 1; // Límite por defecto para otros roles 
        }

        // Método para consultar cuántos libros tiene prestados actualmente
        private int ObtenerPrestamosActivos(int idUsuario)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                string query = "SELECT COUNT(*) FROM Prestamos WHERE IdUsuario = @IdUsuario AND Estado = 'Activo'";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@IdUsuario", idUsuario);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }


        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtBuscar.Text ==
                "🔍Buscar por nombre de libro o ISBN.")
                return;

            DataView vista =
                dgLibros.ItemsSource as DataView;

            if (vista != null)
            {
                string texto = txtBuscar.Text.Replace("'", "''");

                vista.RowFilter =
                $"Convert(IdLibro,'System.String') LIKE '%{texto}%' " +
                $"OR Titulo LIKE '%{texto}%' " +
                $"OR Autor LIKE '%{texto}%' " +
                $"OR ISBN LIKE '%{texto}%'";

                AjustarAlturaTabla();

            }
        }

        private void txtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscar.Text ==
                "🔍Buscar por nombre de libro o ISBN.")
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
                    "🔍Buscar por nombre de libro o ISBN.";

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
            dgLibros.UpdateLayout();

            double altura =
                dgLibros.ColumnHeaderHeight +
                (dgLibros.Items.Count * 35);

            dgLibros.Height = altura;

            BordeLibros.Height = altura + 10;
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

        private void btnUsuarios_Click(object sender, RoutedEventArgs e)
        
        {
           

        }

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
        private void dgLibros_SelectionChanged(object sender, SelectionChangedEventArgs e) { }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e) { }

        private void dgLibros_SelectionChanged_1(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}