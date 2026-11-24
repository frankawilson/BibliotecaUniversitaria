using System.Windows;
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
    }
}