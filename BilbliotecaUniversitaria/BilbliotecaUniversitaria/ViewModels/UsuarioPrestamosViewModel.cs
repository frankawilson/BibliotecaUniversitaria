using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.SqlClient;

namespace BibliotecaUniversitaria.ViewModels
{
    // Clase para la tabla
    public class PrestamoUsuarioDTO
    {
        public int IdPrestamo { get; set; }
        public int IdLibro { get; set; }
        public string Libro { get; set; }
        public string FechaPrestamo { get; set; }
        public string FechaVencimiento { get; set; }
        public string Estado { get; set; }
    }

    public class UsuarioPrestamosViewModel : INotifyPropertyChanged
    {
        private string conexion = "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        private int _idUsuarioActual;
        private string _nombreUsuario;

        private List<PrestamoUsuarioDTO> _todosLosPrestamos;

        public string Bienvenida { get; set; }

        // Lista de la tabla
        private ObservableCollection<PrestamoUsuarioDTO> _prestamos;
        public ObservableCollection<PrestamoUsuarioDTO> Prestamos
        {
            get => _prestamos;
            set { _prestamos = value; OnPropertyChanged(nameof(Prestamos)); }
        }

        private string _textoBusqueda;
        public string TextoBusqueda
        {
            get { return _textoBusqueda; }
            set
            {
                _textoBusqueda = value;
                FiltrarPrestamos(); 
                OnPropertyChanged(nameof(TextoBusqueda));
            }
        }

        // Contadores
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

        // Comandos
        public ICommand DevolverCommand { get; set; }
        public ICommand RenovarCommand { get; set; }
        public ICommand InicioCommand { get; set; }
        public ICommand CatalogoCommand { get; set; }
        public ICommand PrestamosCommand { get; set; }
        public ICommand MultasCommand { get; set; }
        public ICommand ConfiguracionCommand { get; set; }
        public ICommand SalirCommand { get; set; }

        public UsuarioPrestamosViewModel(int idUsuario, string nombre)
        {
            _idUsuarioActual = idUsuario;
            _nombreUsuario = nombre;
            Bienvenida = $"Bienvenido(a) {nombre}!";

            Prestamos = new ObservableCollection<PrestamoUsuarioDTO>();

            // Inicializar Comandos
            DevolverCommand = new RelayCommand(Devolver);
            RenovarCommand = new RelayCommand(Renovar);
            InicioCommand = new RelayCommand(Inicio);
            CatalogoCommand = new RelayCommand(IrCatalogo);
            PrestamosCommand = new RelayCommand(RecargarPrestamos);
            MultasCommand = new RelayCommand(IrMultas);
            ConfiguracionCommand = new RelayCommand(AbrirConfiguracion);
            SalirCommand = new RelayCommand(Salir);

            CargarDatos();
        }

        private void CargarDatos()
        {
            CargarPrestamos();
            CargarContadores();
            MostrarAvisosUsuario();
        }
        private void MostrarAvisosUsuario()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Consultar libros vencidos del usuario actual
                string sqlVencidos = @"
            SELECT COUNT(*)
            FROM Prestamos
            WHERE IdUsuario = @IdUsuario
            AND Estado = 'Activo'
            AND FechaVencimiento < GETDATE()";

                int vencidos;

                using (SqlCommand cmd = new SqlCommand(sqlVencidos, cn))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", _idUsuarioActual);
                    vencidos = Convert.ToInt32(cmd.ExecuteScalar());
                }

                // Consultar multas pendientes del usuario actual
                string sqlMultas = @"
            SELECT COUNT(*), ISNULL(SUM(Monto), 0)
            FROM Multas
            WHERE IdUsuario = @IdUsuario
            AND Pagada = 0";

                int cantidadMultas;
                decimal totalMultas;

                using (SqlCommand cmd = new SqlCommand(sqlMultas, cn))
                {
                    cmd.Parameters.AddWithValue("@IdUsuario", _idUsuarioActual);

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        reader.Read();

                        cantidadMultas = Convert.ToInt32(reader[0]);
                        totalMultas = Convert.ToDecimal(reader[1]);
                    }
                }

                // Mostrar notificaciones
                if (vencidos > 0 || cantidadMultas > 0)
                {
                    string mensaje = "";

                    if (vencidos > 0)
                    {
                        mensaje += $"⚠️ Tiene {vencidos} libro(s) vencido(s).\n\n";
                    }

                    if (cantidadMultas > 0)
                    {
                        mensaje += $"Tiene {cantidadMultas} multa(s) pendiente(s).\n";
                        mensaje += $"Total pendiente: ₡{totalMultas:N2}";
                    }

                    MessageBox.Show(
                        mensaje,
                        "Notificaciones de Biblioteca",
                        MessageBoxButton.OK,
                        MessageBoxImage.Warning
                    );
                }
                else
                {
                    MessageBox.Show(
                        "No tiene préstamos vencidos ni multas pendientes.",
                        "Estado de cuenta",
                        MessageBoxButton.OK,
                        MessageBoxImage.Information
                    );
                }
            }
        }

        private void CargarPrestamos()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();
                string sql = @"
                SELECT p.IdPrestamo, p.IdLibro, l.Titulo AS Libro,
                       CONVERT(VARCHAR(20), p.FechaPrestamo, 100) AS FechaPrestamo,
                       CONVERT(VARCHAR(20), p.FechaVencimiento, 100) AS FechaVencimiento,
                       CASE 
                           WHEN p.Estado = 'Devuelto' THEN 'Devuelto'
                           WHEN p.FechaVencimiento < GETDATE() THEN 'Vencido'
                           ELSE 'Activo'
                       END AS Estado
                FROM Prestamos p
                INNER JOIN Libros l ON p.IdLibro = l.IdLibro
                WHERE p.IdUsuario = @IdUsuario AND p.Estado = 'Activo'";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@IdUsuario", _idUsuarioActual);
                SqlDataReader reader = cmd.ExecuteReader();

                // Llenamos la lista temporal
                _todosLosPrestamos = new List<PrestamoUsuarioDTO>();

                while (reader.Read())
                {
                    _todosLosPrestamos.Add(new PrestamoUsuarioDTO
                    {
                        IdPrestamo = (int)reader["IdPrestamo"],
                        IdLibro = (int)reader["IdLibro"],
                        Libro = reader["Libro"].ToString(),
                        FechaPrestamo = reader["FechaPrestamo"].ToString(),
                        FechaVencimiento = reader["FechaVencimiento"].ToString(),
                        Estado = reader["Estado"].ToString()
                    });
                }
            }

            // 2. Al final, llamamos al filtro para que muestre todo
            FiltrarPrestamos();
        }
        private void FiltrarPrestamos()
        {
            if (_todosLosPrestamos == null) return;

            if (string.IsNullOrWhiteSpace(TextoBusqueda) || TextoBusqueda == "Buscar libro por nombre, ISBN o autor")
            {
                Prestamos = new ObservableCollection<PrestamoUsuarioDTO>(_todosLosPrestamos);
            }
            else
            {
                var filtrados = _todosLosPrestamos.Where(p =>
                    p.IdPrestamo.ToString().Contains(TextoBusqueda) ||
                    p.Libro.ToLower().Contains(TextoBusqueda.ToLower()));
                // Nota: Quité p.Usuario porque no existe en PrestamoUsuarioDTO

                Prestamos = new ObservableCollection<PrestamoUsuarioDTO>(filtrados);
            }
        }
        private void CargarContadores()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                SqlCommand cmd1 = new SqlCommand("SELECT COUNT(*) FROM Prestamos WHERE IdUsuario = @Id AND Estado = 'Activo'", cn);
                cmd1.Parameters.AddWithValue("@Id", _idUsuarioActual);
                CantidadPrestados = cmd1.ExecuteScalar().ToString();

                SqlCommand cmd2 = new SqlCommand("SELECT COUNT(*) FROM Prestamos WHERE IdUsuario = @Id AND Estado = 'Activo' AND FechaVencimiento < GETDATE()", cn);
                cmd2.Parameters.AddWithValue("@Id", _idUsuarioActual);
                CantidadVencidos = cmd2.ExecuteScalar().ToString();

                SqlCommand cmd3 = new SqlCommand("SELECT COUNT(*) FROM Prestamos WHERE IdUsuario = @Id AND Estado = 'Activo' AND FechaVencimiento > GETDATE() AND FechaVencimiento <= DATEADD(DAY, 2, GETDATE())", cn);
                cmd3.Parameters.AddWithValue("@Id", _idUsuarioActual);
                ProximosVencer = cmd3.ExecuteScalar().ToString();

                OnPropertyChanged(nameof(CantidadPrestados));
                OnPropertyChanged(nameof(CantidadVencidos));
                OnPropertyChanged(nameof(ProximosVencer));
            }
        }

        // Acciones de los botones
        private void Devolver(object obj)
        {
            if (obj is PrestamoUsuarioDTO prestamo)
            {
                if (MessageBox.Show("¿Desea devolver este libro?", "Confirmar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (SqlConnection cn = new SqlConnection(conexion))
                    {
                        cn.Open();
                        SqlTransaction trans = cn.BeginTransaction();
                        try
                        {
                            SqlCommand cmdDev = new SqlCommand("UPDATE Prestamos SET Estado = 'Devuelto' WHERE IdPrestamo = @Id", cn, trans);
                            cmdDev.Parameters.AddWithValue("@Id", prestamo.IdPrestamo);
                            cmdDev.ExecuteNonQuery();

                            SqlCommand cmdStock = new SqlCommand("UPDATE Libros SET Stock = Stock + 1 WHERE IdLibro = @IdLibro", cn, trans);
                            cmdStock.Parameters.AddWithValue("@IdLibro", prestamo.IdLibro);
                            cmdStock.ExecuteNonQuery();

                            trans.Commit();
                            MessageBox.Show("Libro devuelto correctamente.");
                            CargarDatos();
                        }
                        catch (Exception ex)
                        {
                            trans.Rollback();
                            MessageBox.Show("Error: " + ex.Message);
                        }
                    }
                }
            }
        }

        private void Renovar(object obj)
        {
            if (obj is PrestamoUsuarioDTO prestamo)
            {
                if (prestamo.Estado == "Vencido")
                {
                    MessageBox.Show("No puede renovar un préstamo vencido.");
                    return;
                }

                if (MessageBox.Show("¿Desea renovar este préstamo por 5 minutos más?", "Renovar", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (SqlConnection cn = new SqlConnection(conexion))
                    {
                        cn.Open();
                        SqlCommand cmd = new SqlCommand("UPDATE Prestamos SET FechaVencimiento = DATEADD(MINUTE, 5, GETDATE()) WHERE IdPrestamo = @Id", cn);
                        cmd.Parameters.AddWithValue("@Id", prestamo.IdPrestamo);
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Préstamo renovado.");
                        CargarDatos();
                    }
                }
            }
        }

        // Navegación entre ventanas
        private void RecargarPrestamos(object obj) => CargarDatos();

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

        private void IrMultas(object obj)
        {
            // Abre la ventana de multas para el usuario
            var ventana = new MultasWindow(_idUsuarioActual, _nombreUsuario, "Usuario");
            ventana.Show();
            CerrarVentana();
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
                if (window is UsuarioPrestamosWindow) { window.Close(); break; }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}