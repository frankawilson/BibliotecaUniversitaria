using System.Windows;
using BibliotecaUniversitaria.Services;

namespace BilbliotecaUniversitaria
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Carga preferencias guardadas y aplica idioma/tema ANTES de mostrar ventanas
            ConfiguracionAplicacion.Instancia.Cargar();
            ConfiguracionAplicacion.Instancia.Inicializar();
        }

        protected override void OnExit(ExitEventArgs e)
        {
            ConfiguracionAplicacion.Instancia.Guardar();
            base.OnExit(e);
        }
    }
}