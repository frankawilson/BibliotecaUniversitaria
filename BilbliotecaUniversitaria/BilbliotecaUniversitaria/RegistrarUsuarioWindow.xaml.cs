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

        // Truco para el PasswordBox principal
        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is RegistrarUsuarioViewModel vm)
            {
                vm.Password = ((PasswordBox)sender).Password;
            }
        }

        // Truco para el Confirmar PasswordBox
        private void txtConfirmarPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is RegistrarUsuarioViewModel vm)
            {
                vm.ConfirmarPassword = ((PasswordBox)sender).Password;
            }
        }
    }
}