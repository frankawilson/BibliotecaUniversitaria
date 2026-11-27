using BibliotecaUniversitaria.Services;
using System.Windows;

namespace BibliotecaUniversitaria
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            ConfiguracionAplicacion.Instancia.Inicializar();
        }
    }
}