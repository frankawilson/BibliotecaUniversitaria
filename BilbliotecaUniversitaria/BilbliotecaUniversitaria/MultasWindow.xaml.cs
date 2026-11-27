using System.Windows;
using System.Windows.Controls;
using BibliotecaUniversitaria.ViewModels;

namespace BibliotecaUniversitaria
{
    public partial class MultasWindow : Window
    {
        public MultasWindow(int idUsuario, string nombre, string rol)
        {
            InitializeComponent();
            this.DataContext = new MultasViewModel(idUsuario, nombre, rol);
        }

        // EVENTOS DEL BUSCADOR
        private void txtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscar.Text == "Buscar multa por usuario o ID...")
                txtBuscar.Text = "";
        }

        private void txtBuscar_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                txtBuscar.Text = "Buscar multa por usuario o ID...";
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.DataContext is MultasViewModel vm)
            {
                vm.TextoBusqueda = txtBuscar.Text;
            }
        }

        private void btnConfiguración_Click(object sender, RoutedEventArgs e)
        {
            var ventana = new ConfiguracionWindow();
            ventana.ShowDialog();
        }
    }
}