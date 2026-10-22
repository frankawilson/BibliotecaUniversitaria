using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace BilbliotecaUniversitaria
{
    public partial class MainWindow : Window
    {
        // Cadena de conexión
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public MainWindow()
        {
            InitializeComponent();
            MainFrame.Navigate(new PrestamosPage());
            //Texto de búsqueda por defecto
            txtBuscar.Text = "🔍Buscar por libro, ISBN o usuario...";
            txtBuscar.Foreground = Brushes.DarkCyan;
            // Cargar la cantidad de préstamos activos al iniciar la aplicación
            CargarCantidadPrestamos();

        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (txtBuscar.Text == "🔍Buscar por libro, ISBN o usuario...")
                return;

            PrestamosPage pagina = MainFrame.Content as PrestamosPage;

            if (pagina != null)
            {
                pagina.FiltrarPrestamos(txtBuscar.Text);
            }
        }
      
        private void txtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscar.Text == "🔍Buscar por libro, ISBN o usuario...")
            {
                txtBuscar.Text = "";
                txtBuscar.Foreground = Brushes.Black;
            }
        }

        private void txtBuscar_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscar.Text = "🔍Buscar por libro, ISBN o usuario...";
                txtBuscar.Foreground = Brushes.Gray;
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
            WHERE Estado = 'Activo'";

                SqlCommand cmd = new SqlCommand(consulta, cn);

                int cantidad = (int)cmd.ExecuteScalar();

                txtCantidadPrestados.Text = cantidad.ToString();
            }
        }



        private void btnInicio_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LoginPage());
        }
        private void btnNuevo_Prestamo(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LibrosPage());
        }
        private void btnCatalogo_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new LibrosPage());
        }
        private void btnUsuarios_Click(object sender, RoutedEventArgs e) { }
        private void btnPréstamos_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new PrestamosPage());
        }
        private void btnMultas_Click(object sender, RoutedEventArgs e) { }
        private void btnReportes_Click(object sender, RoutedEventArgs e){}
        private void btnConfiguración_Click(object sender, RoutedEventArgs e){}
        private void btnAyuda_Click(object sender, RoutedEventArgs e) {}
        private void btnSalir_Click(object sender, RoutedEventArgs e) {}
        private void dgPrestamos_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
        private void TextBox_TextChanged(object sender, TextChangedEventArgs e) {}
        private void MainFrame_Navigated(object sender, System.Windows.Navigation.NavigationEventArgs e) { }
    }
}