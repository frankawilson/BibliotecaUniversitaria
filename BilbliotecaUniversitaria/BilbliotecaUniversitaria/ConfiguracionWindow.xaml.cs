using System.Windows;
using BibliotecaUniversitaria.ViewModels;
using BibliotecaUniversitaria.Services;

namespace BibliotecaUniversitaria
{
    public partial class ConfiguracionWindow : Window
    {
        public ConfiguracionWindow()
        {
            InitializeComponent();

            DataContext = new ConfiguracionViewModel();

            ConfiguracionAplicacion.Instancia.Inicializar();
        }
    }
}
