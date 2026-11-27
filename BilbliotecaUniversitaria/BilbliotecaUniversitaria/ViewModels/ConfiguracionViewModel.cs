using System.ComponentModel;
using System.Windows.Input;
using BibliotecaUniversitaria.Services;

namespace BibliotecaUniversitaria.ViewModels
{
    public class ConfiguracionViewModel : INotifyPropertyChanged
    {
        private readonly ConfiguracionAplicacion _configuracion = ConfiguracionAplicacion.Instancia;

        public ConfiguracionViewModel()
        {
            CambiarIdiomaCommand = new RelayCommand(CambiarIdioma);
            CambiarTemaCommand = new RelayCommand(CambiarTema);
            CerrarCommand = new RelayCommand(Cerrar);
            _configuracion.PropertyChanged += Configuracion_PropertyChanged;
        }

        public bool Espanol
        {
            get => _configuracion.Espanol;
            set => _configuracion.Espanol = value;
        }

        public bool Ingles
        {
            get => _configuracion.Ingles;
            set => _configuracion.Ingles = value;
        }

        public bool Claro
        {
            get => _configuracion.Claro;
            set => _configuracion.Claro = value;
        }

        public bool Oscuro
        {
            get => _configuracion.Oscuro;
            set => _configuracion.Oscuro = value;
        }

        public ICommand CambiarIdiomaCommand { get; }
        public ICommand CambiarTemaCommand { get; }
        public ICommand CerrarCommand { get; }

        private void CambiarIdioma(object parametro)
        {
            if (parametro is bool ingles)
            {
                _configuracion.Ingles = ingles;
                _configuracion.Guardar();
            }
        }

        private void CambiarTema(object parametro)
        {
            if (parametro is bool oscuro)
            {
                _configuracion.Oscuro = oscuro;
                _configuracion.Guardar();
            }
        }

        private void Cerrar(object parametro)
        {
            if (parametro is System.Windows.Window ventana)
            {
                ventana.Close();
            }
        }



        private void Configuracion_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            OnPropertyChanged(e.PropertyName);
        }

        public event PropertyChangedEventHandler PropertyChanged;

        protected void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
