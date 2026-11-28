using BibliotecaUniversitaria.ViewModels;
using System.Windows;
using System.Windows.Controls;

namespace BibliotecaUniversitaria
{
    public partial class UsuarioPrestamosWindow : Window
    {
        public UsuarioPrestamosWindow(int idUsuario, string nombre)
        {
            InitializeComponent();
            this.DataContext = new UsuarioPrestamosViewModel(idUsuario, nombre);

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

                // Si se pierde el foco y la caja queda vacía, limpiamos el filtro
                if (this.DataContext is UsuarioPrestamosViewModel vm)
                {
                    vm.TextoBusqueda = "";
                }
            }
        }

        private void txtBuscar_TextChanged(object sender, TextChangedEventArgs e)
        {
            // 1. Corregimos el nombre del ViewModel
            if (this.DataContext is UsuarioPrestamosViewModel vm)
            {
                // 2. Evitamos que el Placeholder filtre la tabla (buscando la frase)
                if (txtBuscar.Text != "Buscar libro por nombre, ISBN o autor")
                {
                    vm.TextoBusqueda = txtBuscar.Text;
                }
                else
                {
                    vm.TextoBusqueda = ""; // Si está el placeholder, mostramos todo
                }
            }
        }
    }
}