using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using BibliotecaUniversitaria.Data;
using BibliotecaUniversitaria.Models;

namespace BibliotecaUniversitaria.ViewModels
{
    public class CatalogoViewModel : INotifyPropertyChanged
    {
        private LibroRepository _repository = new LibroRepository();
        private int _idUsuarioActual;
        private string _nombreUsuario;
        private List<Libro> _todosLosLibros;
        public string Bienvenida { get; set; }
        public bool EsAdministrador { get; set; }

        private ObservableCollection<Libro> _libros;
        public ObservableCollection<Libro> Libros
        {
            get { return _libros; }
            set { _libros = value; OnPropertyChanged(nameof(Libros)); }
        }

        private string _textoBusqueda;
        public string TextoBusqueda
        {
            get { return _textoBusqueda; }
            set
            {
                _textoBusqueda = value;
                FiltrarLibros();
                OnPropertyChanged(nameof(TextoBusqueda));
            }
        }

        // Comandos 
        public ICommand PrestarCommand { get; set; }
        public ICommand InicioCommand { get; set; }
        public ICommand CatalogoCommand { get; set; }
        public ICommand PrestamosCommand { get; set; }
        public ICommand MultasCommand { get; set; }
        public ICommand SalirCommand { get; set; }
        public ICommand ConfiguracionCommand { get; set; }   
        public ICommand UsuariosCommand { get; set; }        
        public ICommand ReportesCommand { get; set; }       

        public CatalogoViewModel(int idUsuario, string nombre)
        {
            _idUsuarioActual = idUsuario;
            _nombreUsuario = nombre;

            string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();
            EsAdministrador = (rol == "Administrador");

            // La bienvenda con el nombre del usuario
            Bienvenida = $"Bienvenido(a) {_nombreUsuario}!";

            Libros = new ObservableCollection<Libro>();
            _todosLosLibros = new List<Libro>();

            // Inicialización de comandos
            PrestarCommand = new RelayCommand(PrestarLibro);
            InicioCommand = new RelayCommand(Inicio);
            CatalogoCommand = new RelayCommand(RecargarCatalogo);
            PrestamosCommand = new RelayCommand(IrPrestamos);
            MultasCommand = new RelayCommand(Multas);
            SalirCommand = new RelayCommand(Salir);
            ConfiguracionCommand = new RelayCommand(AbrirConfiguracion); 
            UsuariosCommand = new RelayCommand(IrUsuarios);               
            ReportesCommand = new RelayCommand(IrReportes);               

            CargarLibros();
        }

        public void CargarLibros()
        {
            _todosLosLibros = _repository.ObtenerTodos();
            FiltrarLibros();
        }

        private void FiltrarLibros()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda) || TextoBusqueda == "Buscar por nombre, ISBN o autor...")
            {
                Libros = new ObservableCollection<Libro>(_todosLosLibros);
            }
            else
            {
                var filtrados = _todosLosLibros.Where(l =>
                    l.Titulo.ToLower().Contains(TextoBusqueda.ToLower()) ||
                    l.Autor.ToLower().Contains(TextoBusqueda.ToLower()) ||
                    l.ISBN.Contains(TextoBusqueda)
                );
                Libros = new ObservableCollection<Libro>(filtrados);
            }
        }

        // Botones
        private void PrestarLibro(object obj)
        {
            if (obj is Libro libro)
            {
                if (libro.Estado == "Prestado" || libro.Stock <= 0)
                {
                    MessageBox.Show("No hay ejemplares disponibles.");
                    return;
                }

                string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();

                if (rol != "Administrador")
                {
                    int limite = ObtenerLimite(rol);
                    int actuales = _repository.ObtenerPrestamosActivos(_idUsuarioActual);

                    if (actuales >= limite)
                    {
                        MessageBox.Show($"Límite alcanzado. Como {rol}, solo puedes tener {limite} libro(s).");
                        return;
                    }

                    if (_repository.TieneLibrosVencidos(_idUsuarioActual))
                    {
                        MessageBox.Show("Tienes libros vencidos. Devuélvelos antes de pedir otro.");
                        return;
                    }
                }

                if (MessageBox.Show($"¿Deseas prestar el libro '{libro.Titulo}'?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    if (_repository.PrestarLibro(_idUsuarioActual, libro.IdLibro))
                    {
                        MessageBox.Show("Libro prestado con éxito.");
                        CargarLibros();
                    }
                    else
                    {
                        MessageBox.Show("Ocurrió un error al prestar el libro.");
                    }
                }
            }
        }

        private int ObtenerLimite(string rol)
        {
            if (rol == "Estudiante") return 2;
            if (rol == "Profesor") return 3;
            if (rol == "Administrador") return int.MaxValue;
            return 1;
        }

        private void RecargarCatalogo(object obj) => CargarLibros();

        private void Inicio(object obj)
        {
            var main = new MainWindow();
            main.Show();
            CerrarVentana();
        }

        private void IrPrestamos(object obj)
        {
            string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();

            if (rol == "Administrador")
            {
                var ventanaAdmin = new PrestamosAdminWindow(_idUsuarioActual, _nombreUsuario);
                ventanaAdmin.Show();
            }
            else
            {
                var ventanaUsuario = new UsuarioPrestamosWindow(_idUsuarioActual, _nombreUsuario);
                ventanaUsuario.Show();
            }

            CerrarVentana();
        }

        private void Multas(object obj)
        {
            string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();
            var ventanaMultas = new MultasWindow(_idUsuarioActual, _nombreUsuario, rol);
            ventanaMultas.Show();
            CerrarVentana();
        }

        private void Salir(object obj)
        {
            var login = new HomeLoginWindow();
            login.Show();
            CerrarVentana();
        }
        private void AbrirConfiguracion(object obj)
        {
            var ventana = new ConfiguracionWindow();
            if (Application.Current.MainWindow != null)
                ventana.Owner = Application.Current.MainWindow;
            ventana.ShowDialog();
        }

        private void IrUsuarios(object obj)
        {
            // Verificamos el rol consultando a la base de datos
            string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();

            // Si no es admin, lanzamos el mensaje y detenemos la ejecución
            if (rol != "Administrador")
            {
                MessageBox.Show("Acceso denegado. Solo los administradores pueden gestionar usuarios.",
                                "Permiso Denegado", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Si es admin, continúa (aquí pones tu código para abrir la ventana)
            MessageBox.Show("Abriendo ventana de Usuarios...");
            // var ventana = new UsuariosWindow(); ventana.Show(); CerrarVentana();
        }

        private void IrReportes(object obj)
        {
            // 1. Verificamos el rol
            string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();

            // 2. Si no es admin, bloqueamos
            if (rol != "Administrador")
            {
                MessageBox.Show("Acceso denegado. Solo los administradores pueden ver los reportes.",
                                "Permiso Denegado", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // 3. Si es admin, continúa
            MessageBox.Show("Abriendo ventana de Reportes...");
            // var ventana = new ReportesWindow(); ventana.Show(); CerrarVentana();
        }

        private void CerrarVentana()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is CatalogoWindow) { window.Close(); break; }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}