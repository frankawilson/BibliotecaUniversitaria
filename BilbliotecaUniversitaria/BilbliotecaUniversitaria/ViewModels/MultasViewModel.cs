using BibliotecaUniversitaria.Data;
using BibliotecaUniversitaria.Models;
using BibliotecaUniversitaria.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BibliotecaUniversitaria.ViewModels
{
    public class MultasViewModel : INotifyPropertyChanged
    {
        private MultasRepository _repository = new MultasRepository();
        private int _idUsuarioActual;
        private string _rolUsuario;
        private string _nombreUsuario;

        public string Bienvenida { get; set; }
        public bool EsAdministrador { get; set; }

        public ObservableCollection<Multa> ListaMultas { get; set; }

        // Comandos
        public ICommand PagarCommand { get; set; }
        public ICommand InicioCommand { get; set; }
        public ICommand CatalogoCommand { get; set; }
        public ICommand PrestamosCommand { get; set; }
        public ICommand MultasCommand { get; set; }
        public ICommand SalirCommand { get; set; }
        public ICommand UsuariosCommand { get; set; }
        public ICommand ReportesCommand { get; set; }
        public ICommand ConfiguracionCommand { get; set; }

        // Contadores
        private string _cantidadPendientes;
        public string CantidadPendientes
        {
            get { return _cantidadPendientes; }
            set { _cantidadPendientes = value; OnPropertyChanged(nameof(CantidadPendientes)); }
        }

        private string _cantidadPagadas;
        public string CantidadPagadas
        {
            get { return _cantidadPagadas; }
            set { _cantidadPagadas = value; OnPropertyChanged(nameof(CantidadPagadas)); }
        }

        private string _totalDinero;
        public string TotalDinero
        {
            get { return _totalDinero; }
            set { _totalDinero = value; OnPropertyChanged(nameof(TotalDinero)); }
        }

        private string _textoBusqueda;
        public string TextoBusqueda
        {
            get { return _textoBusqueda; }
            set
            {
                _textoBusqueda = value;
                CargarMultas();
                OnPropertyChanged(nameof(TextoBusqueda));
            }
        }

        public MultasViewModel(int idUsuario, string nombre, string rol)
        {
            _idUsuarioActual = idUsuario;
            _rolUsuario = rol.Trim();
            _nombreUsuario = nombre;

            if (_rolUsuario == "Administrador")
                Bienvenida = "Gestión Global de Multas";
            else
                Bienvenida = $"Mis Multas: {nombre}";

            ListaMultas = new ObservableCollection<Multa>();

            // ¡AQUÍ ESTÁ LA CORRECCIÓN!
            EsAdministrador = (_rolUsuario == "Administrador");

            // Inicialización de comandos
            PagarCommand = new RelayCommand(PagarMulta);
            InicioCommand = new RelayCommand(Inicio);
            CatalogoCommand = new RelayCommand(IrCatalogo);
            PrestamosCommand = new RelayCommand(IrPrestamos);
            MultasCommand = new RelayCommand(RecargarMultas);
            UsuariosCommand = new RelayCommand(IrUsuarios);
            ReportesCommand = new RelayCommand(IrReportes);
            SalirCommand = new RelayCommand(Salir);
            ConfiguracionCommand = new RelayCommand(AbrirConfiguracion);

            _repository.GenerarMultasVencidas();
            CargarMultas();
        }

        private void CargarMultas()
        {
            ListaMultas.Clear();

            var multas = _repository.ObtenerTodasLasMultas();

            // Filtro por usuario si no es administrador
            if (_rolUsuario != "Administrador")
            {
                multas = multas.Where(m => m.IdUsuario == _idUsuarioActual).ToList();
            }

            // FILTRO POR BÚSQUEDA
            if (!string.IsNullOrWhiteSpace(TextoBusqueda) && TextoBusqueda != "Buscar multa por usuario o ID...")
            {
                multas = multas.Where(m =>
                    m.IdMulta.ToString().Contains(TextoBusqueda) ||
                    m.NombreUsuario.ToLower().Contains(TextoBusqueda.ToLower())
                ).ToList();
            }

            foreach (var m in multas)
            {
                ListaMultas.Add(m);
            }

            var pendientes = multas.Where(m => !m.Pagada).ToList();
            var pagadas = multas.Where(m => m.Pagada).ToList();

            CantidadPendientes = pendientes.Count.ToString();
            CantidadPagadas = pagadas.Count.ToString();
            TotalDinero = $"₡{pendientes.Sum(m => m.Monto):N2}";
        }

        private void PagarMulta(object obj)
        {
            if (obj is Multa multa)
            {
                if (multa.Pagada)
                {
                    MessageBox.Show("Esta multa ya está pagada.");
                    return;
                }

                if (MessageBox.Show($"¿Desea pagar la multa de ₡{multa.Monto:N2}?", "Confirmar Pago", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    if (_repository.PagarMulta(multa.IdMulta))
                    {
                        MessageBox.Show("Multa pagada correctamente.");
                        CargarMultas();
                    }
                    else
                    {
                        MessageBox.Show("Ocurrió un error al procesar el pago.");
                    }
                }
            }
        }

        private void RecargarMultas(object obj) => CargarMultas();

        private void Inicio(object obj)
        {
            var main = new MainWindow();
            main.Show();
            CerrarVentana();
        }

        private void IrCatalogo(object obj)
        {
            var ventana = new CatalogoWindow(_idUsuarioActual, _nombreUsuario);
            ventana.Show();
            CerrarVentana();
        }

        private void IrPrestamos(object obj)
        {
            if (_rolUsuario == "Administrador")
            {
                var admin = new PrestamosAdminWindow(_idUsuarioActual, _nombreUsuario);
                admin.Show();
            }
            else
            {
                var usuario = new UsuarioPrestamosWindow(_idUsuarioActual, _nombreUsuario);
                usuario.Show();
            }
            CerrarVentana();
        }
        private void IrUsuarios(object obj)
        {


            if (!EsAdministrador)
            {
                MessageBox.Show("Acceso denegado. Solo los administradores pueden gestionar usuarios.",
                                "Permiso Denegado", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Si es admin, abrimos la ventana (aquí pon tu código real)
            MessageBox.Show("Abriendo ventana de Usuarios...");
            // var ventana = new UsuariosWindow(); ventana.Show(); CerrarVentana();
        }

        private void IrReportes(object obj)
        {
            
            if (!EsAdministrador)
            {
                MessageBox.Show("Acceso denegado. Solo los administradores pueden ver los reportes.",
                                "Permiso Denegado", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Si es admin, abrimos la ventana (aquí pon tu código real)
            MessageBox.Show("Abriendo ventana de Reportes...");
            // var ventana = new ReportesWindow(); ventana.Show(); CerrarVentana();
        }
        private void AbrirConfiguracion(object obj)
        {
            var ventana = new ConfiguracionWindow();
            if (Application.Current.MainWindow != null)
                ventana.Owner = Application.Current.MainWindow;
            ventana.ShowDialog();
        }
        private void Salir(object obj)
        {
            var login = new HomeLoginWindow();
            login.Show();
            CerrarVentana();
        }



        private void CerrarVentana()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is MultasWindow) { window.Close(); break; }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}