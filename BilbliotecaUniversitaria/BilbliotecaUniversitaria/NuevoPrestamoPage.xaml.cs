using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Data.SqlClient;

namespace BilbliotecaUniversitaria
{
    /// <summary>
    /// Interaction logic for NuevoPrestamoPage.xaml
    /// </summary>
    public partial class NuevoPrestamoPage : Page
    {
        // Cadena de conexión
        private string conexion =
        "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public NuevoPrestamoPage()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Préstamo guardado");
        }

        

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
        }
        private void btnInicio_Click(object sender, RoutedEventArgs e) { }

        private void btnCatalogo_Click(object sender, RoutedEventArgs e) { }

        private void btnUsuarios_Click(object sender, RoutedEventArgs e) { }

        private void btnPréstamos_Click(object sender, RoutedEventArgs e) { }

        private void btnMultas_Click(object sender, RoutedEventArgs e) { }

        private void btnReportes_Click(object sender, RoutedEventArgs e) { }

        private void btnConfiguración_Click(object sender, RoutedEventArgs e) { }

        private void btnSalir_Click(object sender, RoutedEventArgs e) { }
    }
}
