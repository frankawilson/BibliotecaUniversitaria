using System;
using System.Windows;
using System.Windows.Controls;
using BibliotecaUniversitaria.ViewModels;

namespace BibliotecaUniversitaria
{
    public partial class PrestamosAdminWindow : Window
    {
        public PrestamosAdminWindow(int idUsuario, string nombre)
        {
            InitializeComponent();
            this.DataContext = new PrestamoAdminViewModel(idUsuario, nombre);

            // Aseguramos que el texto del buscador no interfiera al inicio
            if (txtBuscar != null)
            {
                txtBuscar.Text = "Buscar libro por nombre, ISBN o autor";
            }
        }

        private void txtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscar.Text == "Buscar libro por nombre, ISBN o autor")
            {
                txtBuscar.Text = "";
            }
        }

        private void txtBuscar_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscar.Text = "Buscar libro por nombre, ISBN o autor";
            }
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.DataContext is PrestamoAdminViewModel vm)
            {
                vm.TextoBusqueda = txtBuscar.Text;
            }
        }

       
    }
}