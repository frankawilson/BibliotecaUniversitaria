using System.Windows;
using System.Windows.Controls;
using BibliotecaUniversitaria.ViewModels;

namespace BibliotecaUniversitaria
{
    public partial class CatalogoWindow : Window
    {
        public CatalogoWindow(int idUsuario, string nombre)
        {
            InitializeComponent();

            // Conectamos la vista con el ViewModel
            this.DataContext = new CatalogoViewModel(idUsuario, nombre);
        }

        // 2. Eventos del buscador
        private void txtBuscar_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBuscar.Text == "Buscar por nombre, ISBN o autor...")
                txtBuscar.Text = "";
        }

        private void txtBuscar_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBuscar.Text))
                txtBuscar.Text = "Buscar por nombre, ISBN o autor...";
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (this.DataContext is CatalogoViewModel vm)
            {
                vm.TextoBusqueda = txtBuscar.Text;
            }
        }

        private void btnConfiguracion_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Click recibido");
        }
    }
}