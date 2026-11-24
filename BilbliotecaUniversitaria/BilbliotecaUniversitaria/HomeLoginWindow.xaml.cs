using System.Windows;
using System.Windows.Controls;
using BibliotecaUniversitaria.ViewModels;

namespace BibliotecaUniversitaria
{
    public partial class HomeLoginWindow : Window
    {
        public HomeLoginWindow()
        {
            InitializeComponent();

            // Conectamos la vista con el ViewModel
            this.DataContext = new LoginViewModel();
        }

        // Evento necesario para pasar la contraseña del PasswordBox al ViewModel
        private void txtPassword_PasswordChanged(object sender, RoutedEventArgs e)
        {
            if (this.DataContext is LoginViewModel vm)
            {
                vm.Password = ((PasswordBox)sender).Password;
            }
        }
    }
}