using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Input;
<<<<<<< HEAD
using Microsoft.Data.SqlClient;
using BibliotecaUniversitaria;
=======
>>>>>>> e59e3661f461fdf9b9762be652e83cc57bb0688e

namespace BibliotecaUniversitaria.ViewModels
{
    public class PrestamoDTO
    {
        public int IdPrestamo { get; set; }
        public int IdLibro { get; set; }
        public string Usuario { get; set; }
        public string Libro { get; set; }
        public string FechaPrestamo { get; set; }
        public string FechaVencimiento { get; set; }
        public string Estado { get; set; }
    }

    public class PrestamoAdminViewModel : INotifyPropertyChanged
    {
        private string conexion = "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private int _idUsuarioActual;
        private string _nombreUsuario;
        private List<PrestamoDTO> _todosLosPrestamos;

        public string Bienvenida { get; set; }

        private ObservableCollection<PrestamoDTO> _prestamos;
        public ObservableCollection<PrestamoDTO> Prestamos
        {
            get => _prestamos;
            set { _prestamos = value; OnPropertyChanged(nameof(Prestamos)); }
        }

        private string _textoBusqueda;
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                _textoBusqueda = value;
                FiltrarPrestamos();
                OnPropertyChanged(nameof(TextoBusqueda));
            }
        }

        private string _cantidadPrestados;
        public string CantidadPrestados
        {
            get => _cantidadPrestados;
            set { _cantidadPrestados = value; OnPropertyChanged(nameof(CantidadPrestados)); }
        }

        private string _cantidadVencidos;
        public string CantidadVencidos
        {
            get => _cantidadVencidos;
            set { _cantidadVencidos = value; OnPropertyChanged(nameof(CantidadVencidos)); }
        }

        private string _proximosVencer;
        public string ProximosVencer
        {
            get => _proximosVencer;
            set { _proximosVencer = value; OnPropertyChanged(nameof(ProximosVencer)); }
        }

        // COMANDOS
        public ICommand DevolverCommand { get; set; }
        public ICommand RenovarCommand { get; set; }
        public ICommand SalirCommand { get; set; }
        public ICommand InicioCommand { get; set; }
        public ICommand CatalogoCommand { get; set; }
        public ICommand UsuariosCommand { get; set; }
        public ICommand PrestamosCommand { get; set; } // <-- Para el botón de préstamos
        public ICommand MultasCommand { get; set; }
        public ICommand ReportesCommand { get; set; }
        public ICommand ConfiguracionCommand { get; set; }
        public ICommand AyudaCommand { get; set; }

        public PrestamoAdminViewModel(int idUsuario, string nombre)
        {
            _idUsuarioActual = idUsuario;
            _nombreUsuario = nombre;

            Prestamos = new ObservableCollection<PrestamoDTO>();

            // Inicialización de todos los comandos
            DevolverCommand = new RelayCommand(Devolver);
            RenovarCommand = new RelayCommand(Renovar);
            SalirCommand = new RelayCommand(Salir);
            InicioCommand = new RelayCommand(Inicio);
            CatalogoCommand = new RelayCommand(IrCatalogo);
            UsuariosCommand = new RelayCommand(Usuarios);
            PrestamosCommand = new RelayCommand(RecargarPrestamos); // Botón de préstamos
            MultasCommand = new RelayCommand(Multas);
            ReportesCommand = new RelayCommand(Reportes);
            ConfiguracionCommand = new RelayCommand(Configuracion);
            AyudaCommand = new RelayCommand(Ayuda);

            CargarDatos();
            MostrarAlertasVencimiento();
        }

        public void CargarDatos()
        {
            CargarBienvenida();
            CargarPrestamos();
            CargarContadores();
        }

        private void CargarBienvenida()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                string query = "SELECT Permisos FROM Usuarios WHERE IdUsuario = @Id";
                SqlCommand cmd = new SqlCommand(query, cn);
                cmd.Parameters.AddWithValue("@Id", _idUsuarioActual);
                string rol = cmd.ExecuteScalar()?.ToString() ?? "Usuario";
                Bienvenida = $"Bienvenido(a) {rol} {_nombreUsuario}!";
                OnPropertyChanged(nameof(Bienvenida));
            }
        }

        private void CargarPrestamos()
        {
            _todosLosPrestamos = new List<PrestamoDTO>();
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                string sql = @"
                    SELECT p.IdPrestamo, p.IdLibro, u.Nombre AS Usuario, l.Titulo AS Libro,
                           CONVERT(VARCHAR(20), p.FechaPrestamo, 100) AS FechaPrestamo,
                           CONVERT(VARCHAR(20), p.FechaVencimiento, 100) AS FechaVencimiento,
                           CASE WHEN p.FechaVencimiento < GETDATE() THEN 'Vencido' ELSE 'Activo' END AS Estado
                    FROM Prestamos p
                    INNER JOIN Usuarios u ON p.IdUsuario = u.IdUsuario
                    INNER JOIN Libros l ON p.IdLibro = l.IdLibro
                    WHERE p.Estado = 'Activo'";

                SqlCommand cmd = new SqlCommand(sql, cn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    _todosLosPrestamos.Add(new PrestamoDTO
                    {
                        IdPrestamo = (int)reader["IdPrestamo"],
                        IdLibro = (int)reader["IdLibro"],
                        Usuario = reader["Usuario"].ToString(),
                        Libro = reader["Libro"].ToString(),
                        FechaPrestamo = reader["FechaPrestamo"].ToString(),
                        FechaVencimiento = reader["FechaVencimiento"].ToString(),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }
            FiltrarPrestamos();
        }

        private void FiltrarPrestamos()
        {
            if (_todosLosPrestamos == null) return;

            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                Prestamos = new ObservableCollection<PrestamoDTO>(_todosLosPrestamos);
            }
            else
            {
                var filtrados = _todosLosPrestamos.Where(p =>
                    p.IdPrestamo.ToString().Contains(TextoBusqueda) ||
                    p.Usuario.ToLower().Contains(TextoBusqueda.ToLower()) ||
                    p.Libro.ToLower().Contains(TextoBusqueda.ToLower()));
                Prestamos = new ObservableCollection<PrestamoDTO>(filtrados);
            }
        }

        private void CargarContadores()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Prestamos WHERE Estado = 'Activo'", cn);
                CantidadPrestados = cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Prestamos WHERE Estado = 'Activo' AND FechaVencimiento < GETDATE()", cn);
                CantidadVencidos = cmd2.ExecuteScalar().ToString();

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Prestamos WHERE Estado = 'Activo' AND FechaVencimiento > GETDATE() AND FechaVencimiento <= DATEADD(DAY, 2, GETDATE())", cn);
                ProximosVencer = cmd3.ExecuteScalar().ToString();

                OnPropertyChanged(nameof(CantidadPrestados));
                OnPropertyChanged(nameof(CantidadVencidos));
                OnPropertyChanged(nameof(ProximosVencer));
            }
        }

        private void Devolver(object obj)
        {
            if (obj is PrestamoDTO prestamo)
            {
                if (MessageBox.Show("¿Desea devolver este libro?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (SqlConnection cn = new SqlConnection(conexion))
                    {
                        cn.Open();
                        try
                        {
                            SqlCommand cmd = new SqlCommand("sp_DevolverPrestamo", cn);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@IdPrestamo", prestamo.IdPrestamo);
                            cmd.Parameters.AddWithValue("@IdLibro", prestamo.IdLibro);

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Libro devuelto correctamente.");
                            CargarDatos(); // Recargar tabla y contadores
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void Renovar(object obj)
        {
            if (obj is PrestamoDTO prestamo)
            {
                if (MessageBox.Show("¿Desea renovar este préstamo por 5 minutos más?", "Renovar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (SqlConnection cn = new SqlConnection(conexion))
                    {
                        cn.Open();
                        try
                        {
                            SqlCommand cmd = new SqlCommand("sp_RenovarPrestamo", cn);
                            cmd.CommandType = CommandType.StoredProcedure;
                            cmd.Parameters.AddWithValue("@IdPrestamo", prestamo.IdPrestamo);
                            cmd.Parameters.AddWithValue("@DiasExtra", 15); // 15 días extra

                            cmd.ExecuteNonQuery();
                            MessageBox.Show("Préstamo renovado.");
                            CargarDatos();
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void MostrarAlertasVencimiento()
        {
            if (int.Parse(CantidadVencidos) > 0 || int.Parse(ProximosVencer) > 0)
            {
                MessageBox.Show($"⚠️ Vencidos: {CantidadVencidos}\n⏰ Próximos a vencer: {ProximosVencer}", "Alertas de préstamos", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        // Botones: Inicio, Catálogo, Usuarios, Préstamos, Multas, Reportes, Configuración, Ayuda y Salir ---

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

        private void RecargarPrestamos(object obj)
        {
            CargarDatos(); // Refresca la tabla de préstamos
            MessageBox.Show("Lista de préstamos actualizada.");
        }

        private void Usuarios(object obj)
        {
            MessageBox.Show("Módulo de Usuarios en construcción.");
        }

        private void Multas(object obj)
        {
            var ventana = new MultasWindow(_idUsuarioActual, _nombreUsuario, "Administrador");
            ventana.Show();
            CerrarVentana();
        }

        private void Reportes(object obj)
        {
            MessageBox.Show("Módulo de Reportes en construcción.");
        }

        private void Configuracion(object obj)
        {
            var ventana = new ConfiguracionWindow();
            ventana.ShowDialog();
        }

        private void Ayuda(object obj)
        {
            MessageBox.Show("Módulo de Ayuda en construcción.");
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
                if (window is PrestamosAdminWindow) { window.Close(); break; }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}