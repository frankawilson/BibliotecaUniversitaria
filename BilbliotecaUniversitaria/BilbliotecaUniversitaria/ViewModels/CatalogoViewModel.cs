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

        public CatalogoViewModel(int idUsuario, string nombre)
        {
            _idUsuarioActual = idUsuario;
            _nombreUsuario = nombre;

            // La bienvenda con el nombre del usuario
            Bienvenida = $"Bienvenido(a) {_nombreUsuario}!";

            Libros = new ObservableCollection<Libro>();
            _todosLosLibros = new List<Libro>();

            // INICIALIZACIÓN DE COMANDOS
            PrestarCommand = new RelayCommand(PrestarLibro);
            InicioCommand = new RelayCommand(Inicio);
            CatalogoCommand = new RelayCommand(RecargarCatalogo);
            PrestamosCommand = new RelayCommand(IrPrestamos);
            MultasCommand = new RelayCommand(Multas);
            SalirCommand = new RelayCommand(Salir);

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

                // Leemos el rol
                string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();

                // SI NO ES ADMINISTRADOR, aplicamos todas las reglas y validaciones
                if (rol != "Administrador")
                {
                    // Validar límite de libros
                    int limite = ObtenerLimite(rol);
                    int actuales = _repository.ObtenerPrestamosActivos(_idUsuarioActual);

                    if (actuales >= limite)
                    {
                        MessageBox.Show($"Límite alcanzado. Como {rol}, solo puedes tener {limite} libro(s).");
                        return;
                    }

                    // Validar que no tenga libros vencidos
                    if (_repository.TieneLibrosVencidos(_idUsuarioActual))
                    {
                        MessageBox.Show("Tienes libros vencidos. Devuélvelos antes de pedir otro.");
                        return;
                    }
                }

                // 3. Si pasa las validaciones (o es admin), se procede con el préstamo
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
            // Abre la ventana principal (MainWindow)
            var main = new MainWindow();
            main.Show();

            // Cierra la ventana actual (PrestamosAdminWindow)
            CerrarVentana();
        }

        private void IrPrestamos(object obj)
        {
            // Consultamos el rol del usuario actual
            string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();

            // Si es Administrador, abrimos la ventana de Admin
            if (rol == "Administrador")
            {
                var ventanaAdmin = new PrestamosAdminWindow(_idUsuarioActual, _nombreUsuario);
                ventanaAdmin.Show();
            }
            else
            {
                // 3. Si es estudiante o profesor, abrimos la de usuario
                var ventanaUsuario = new UsuarioPrestamosWindow(_idUsuarioActual, _nombreUsuario);
                ventanaUsuario.Show();
            }

            CerrarVentana();
        }

        private void Multas(object obj)
        {
            // Consultamos el rol para pasárselo a la ventana de multas
            string rol = _repository.ObtenerRolUsuario(_idUsuarioActual).Trim();

            // Abrimos la ventana de multas
            var ventanaMultas = new MultasWindow(_idUsuarioActual, _nombreUsuario, rol);
            ventanaMultas.Show();
            CerrarVentana(); // Cierra la ventana actual
        }
        

        private void Salir(object obj)
        {
            // Vuelve a la ventana de Login (cierra sesión)
            var login = new HomeLoginWindow();
            login.Show();

            CerrarVentana();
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