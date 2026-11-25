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

        // 1. AGREGAMOS LA VARIABLE AQUÍ
        private string _nombreUsuario;

        public string Bienvenida { get; set; }

        // Lista de multas para la tabla
        public ObservableCollection<Multa> ListaMultas { get; set; }

        // Comandos
        public ICommand PagarCommand { get; set; }
        public ICommand InicioCommand { get; set; }
        public ICommand CatalogoCommand { get; set; }
        public ICommand PrestamosCommand { get; set; }
        public ICommand MultasCommand { get; set; }
        public ICommand SalirCommand { get; set; }

        // Propiedades para las tarjetas de arriba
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

            // LÓGICA DEL TÍTULO
            if (_rolUsuario == "Administrador")
            {
                Bienvenida = "Gestión Global de Multas (Todos los Usuarios)";
            }
            else
            {
                Bienvenida = $"Mis Multas: {nombre}";
            }

            ListaMultas = new ObservableCollection<Multa>();

            // Inicialización de comandos
            PagarCommand = new RelayCommand(PagarMulta);
            InicioCommand = new RelayCommand(Inicio);
            CatalogoCommand = new RelayCommand(IrCatalogo);
            PrestamosCommand = new RelayCommand(IrPrestamos);
            MultasCommand = new RelayCommand(RecargarMultas);
            SalirCommand = new RelayCommand(Salir);

            // Generar multas de libros vencidos y cargar la tabla
            _repository.GenerarMultasVencidas();
            CargarMultas();
        }

        private void CargarMultas()
        {
            ListaMultas.Clear();

            var multas = _repository.ObtenerTodasLasMultas();

            // FILTRO POR ROL
            if (_rolUsuario.Trim() != "Administrador")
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

            // Calcular los contadores (con la lista ya filtrada)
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
                        CargarMultas(); // Recarga la tabla y los contadores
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
            // Ahora sí encontrará _nombreUsuario
            var ventana = new CatalogoWindow(_idUsuarioActual, _nombreUsuario);
            ventana.Show();
            CerrarVentana();
        }

        private void IrPrestamos(object obj)
        {
            // Usamos la variable _rolUsuario que ya guardamos al inicio
            if (_rolUsuario.Trim() == "Administrador")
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