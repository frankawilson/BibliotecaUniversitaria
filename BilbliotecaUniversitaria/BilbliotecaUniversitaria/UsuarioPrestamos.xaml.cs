using System.Windows;
using BibliotecaUniversitaria.ViewModels;

namespace BibliotecaUniversitaria
{
    public partial class UsuarioPrestamosWindow : Window
    {
        public UsuarioPrestamosWindow(int idUsuario, string nombre)
        {
            InitializeComponent();
            this.DataContext = new UsuarioPrestamosViewModel(idUsuario, nombre);
        }
    }
}