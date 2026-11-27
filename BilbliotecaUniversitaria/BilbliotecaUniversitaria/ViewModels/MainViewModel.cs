using System;
using System.Windows;
using System.Windows.Input;
using BibliotecaUniversitaria;

namespace BibliotecaUniversitaria.ViewModels
{
    public class MainViewModel
    {
        // Comandos para los botones
        public ICommand IniciarSesionCommand { get; set; }
        public ICommand ConfiguracionCommand { get; set; }
        public ICommand SalirCommand { get; set; }

        public MainViewModel()
        {
            // Asignamos la lógica a cada comando
            IniciarSesionCommand = new RelayCommand(IniciarSesion);
            ConfiguracionCommand = new RelayCommand(Configuracion);
            SalirCommand = new RelayCommand(Salir);
        }

        private void IniciarSesion(object obj)
        {
            var login = new HomeLoginWindow();
            login.Show();

            // Cerramos la ventana principal (MainWindow) de forma segura
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MainWindow)
                {
                    window.Close();
                    break;
                }
            }
        }

        private void Salir(object obj)
        {
            // Cierra la aplicación por completo
            Application.Current.Shutdown();
        }

        private void Configuracion(object obj)
        {
            var ventana = new ConfiguracionWindow();
            ventana.ShowDialog();
        }
    }

    // Clase para que los botones puedan llamar a los métodos
    public class RelayCommand : ICommand
    {
        private readonly Action<object> _execute;
        private readonly Predicate<object> _canExecute;

        public RelayCommand(Action<object> execute, Predicate<object> canExecute = null)
        {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
        public void Execute(object parameter) => _execute(parameter);
        public event EventHandler CanExecuteChanged
        {
            add { CommandManager.RequerySuggested += value; }
            remove { CommandManager.RequerySuggested -= value; }
        }
    }
}