using BibliotecaUniversitaria.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BibliotecaUniversitaria
{
    public partial class PrestamosAdminWindow : Window
    {
        public PrestamosAdminWindow(int idUsuario, string nombre)
        {
            InitializeComponent();
            this.DataContext = new PrestamoAdminViewModel(idUsuario, nombre);
        }

        // 1. Borra el texto al hacer clic
        private void txtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscar.Text == "Buscar libro por nombre, ISBN o autor")
            {
                txtBuscar.Text = "";
            }
        }

        // 2. Devuelve el texto si se queda vacío al salir
        private void txtBuscar_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
            {
                txtBuscar.Text = "Buscar libro por nombre, ISBN o autor";
            }
        }

        // 3. Pasa lo que escribe el usuario al ViewModel
        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.DataContext is PrestamoAdminViewModel vm)
            {
                vm.TextoBusqueda = txtBuscar.Text;
            }
        }
    }
}