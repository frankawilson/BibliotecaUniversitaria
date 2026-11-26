using System.Windows;
using System.Windows.Controls;
using BibliotecaUniversitaria.ViewModels;

namespace BibliotecaUniversitaria
{
    public partial class RegistrarUsuarioWindow : Window
    {
        public RegistrarUsuarioWindow()
        {
            InitializeComponent();
            this.DataContext = new RegistrarUsuarioViewModel();
        }
        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is RegistrarUsuarioViewModel vm)
                vm.Password = ((PasswordBox)sender).Password;
        }

        private void txtConfirmarPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is RegistrarUsuarioViewModel vm)
                vm.ConfirmarPassword = ((PasswordBox)sender).Password;
        }

        // Validación de correo y teléfono 

        private void txtCorreo_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is RegistrarUsuarioViewModel vm)
            {
                // Si el campo tiene texto y hay un error de formato
                if (!string.IsNullOrWhiteSpace(vm.Correo) && vm.ErrorCorreo)
                {
                    MessageBox.Show("El correo electrónico no tiene un formato válido (ej: usuario@dominio.com).",
                                    "Correo Inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }

        private void txtTelefono_LostFocus(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is RegistrarUsuarioViewModel vm)
            {
                // Si el campo tiene texto y hay un error de formato
                if (!string.IsNullOrWhiteSpace(vm.Telefono) && vm.ErrorTelefono)
                {
                    MessageBox.Show("El teléfono debe tener exactamente 8 dígitos numéricos.",
                                    "Teléfono Inválido", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}