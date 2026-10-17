using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace BilbliotecaUniversitaria
{
    public partial class MainWindow : Window
    {
        // Class-level variable
        private List<Prestamo> prestamos = new List<Prestamo>();

        public MainWindow()
        {
            InitializeComponent();
            txtBuscar.Text = "🔍Buscar por libro, ISBN o usuario...";

            prestamos = new List<Prestamo>

            {
                new Prestamo
                {
                    Usuario = "Juan Pérez",
                    Libro = "C# Fundamentals",
                    ISBN = "978-0134685991",
                    Vencimiento = "20/10/2026",
                    Estado = "Activo"
                },
                new Prestamo
                {
                    Usuario = "María López",
                    Libro = "WPF Programming",
                    ISBN = "978-0321741769",
                    Vencimiento = "25/10/2026",
                    Estado = "Vencido"
                }
            };

            dgPrestamos.ItemsSource = prestamos;
        }

        public class Prestamo
        {
            public string Usuario { get; set; }
            public string Libro { get; set; }
            public string ISBN { get; set; }
            public string Vencimiento { get; set; }
            public string Estado { get; set; }
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (prestamos == null)
                return;

            string texto = txtBuscar.Text.Trim();

            if (texto == "🔍Buscar por libro, ISBN o usuario...")
                return;

            texto = texto.ToLower();

            dgPrestamos.ItemsSource = prestamos.Where(p =>
                (p.Usuario ?? "").ToLower().Contains(texto) ||
                (p.Libro ?? "").ToLower().Contains(texto) ||
                (p.ISBN ?? "").ToLower().Contains(texto)
            ).ToList();
        }

        private void btnInicio_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnCatalogo_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnUsuarios_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnPréstamos_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnMultas_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnReportes_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnConfiguración_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnAyuda_Click(object sender, RoutedEventArgs e)
        {
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            
        }

        private void dgPrestamos_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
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

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }
    }
}