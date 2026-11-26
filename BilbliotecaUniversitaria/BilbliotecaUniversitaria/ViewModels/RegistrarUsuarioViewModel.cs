using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.SqlClient;
using BibliotecaUniversitaria.Services;

namespace BibliotecaUniversitaria.ViewModels
{
    public class RegistrarUsuarioViewModel : INotifyPropertyChanged
    {
        private string conexion = "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Propiedades normales
        public string Nombre { get; set; }
        public string Usuario { get; set; }
        public string RolSeleccionado { get; set; }
        public List<string> ListaRoles { get; set; }

        // Propiedades para las contraseñas
        private string _password;
        public string Password
        {
            get { return _password; }
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        private string _confirmarPassword;
        public string ConfirmarPassword
        {
            get { return _confirmarPassword; }
            set { _confirmarPassword = value; OnPropertyChanged(nameof(ConfirmarPassword)); }
        }

        // --- PROPIEDADES CON VALIDACIÓN EN TIEMPO REAL (Solo una vez) ---

        private string _correo;
        public string Correo
        {
            get => _correo;
            set
            {
                _correo = value;
                // Si hay texto y no es válido, ErrorCorreo se pone true
                ErrorCorreo = !string.IsNullOrEmpty(value) && !ValidacionesService.ValidarCorreo(value);
                OnPropertyChanged(nameof(Correo));
            }
        }

        private string _telefono;
        public string Telefono
        {
            get => _telefono;
            set
            {
                _telefono = value;
                // Si hay texto y no son 8 dígitos, ErrorTelefono se pone true
                ErrorTelefono = !string.IsNullOrEmpty(value) && !ValidacionesService.ValidarTelefono(value);
                OnPropertyChanged(nameof(Telefono));
            }
        }

        // Propiedades que usa el XAML para pintar el borde rojo
        private bool _errorCorreo;
        public bool ErrorCorreo
        {
            get => _errorCorreo;
            set { _errorCorreo = value; OnPropertyChanged(nameof(ErrorCorreo)); }
        }

        private bool _errorTelefono;
        public bool ErrorTelefono
        {
            get => _errorTelefono;
            set { _errorTelefono = value; OnPropertyChanged(nameof(ErrorTelefono)); }
        }

        // Comandos
        public ICommand RegistrarseCommand { get; set; }
        public ICommand CancelarCommand { get; set; }

        public RegistrarUsuarioViewModel()
        {
            ListaRoles = new List<string> { "Estudiante", "Profesor", "Administrador" };
            RegistrarseCommand = new RelayCommand(Registrarse);
            CancelarCommand = new RelayCommand(Cancelar);
        }

        private void Registrarse(object obj)
        {
            // 1. Validar campos vacíos
            if (string.IsNullOrWhiteSpace(Nombre) || string.IsNullOrWhiteSpace(Telefono) ||
                string.IsNullOrWhiteSpace(Correo) || string.IsNullOrWhiteSpace(Usuario) ||
                string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("Debe completar todos los campos.");
                return;
            }

            // 2. Validaciones de formato (por si acaso)
            if (!ValidacionesService.ValidarCorreo(Correo.Trim()))
            {
                MessageBox.Show("El correo electrónico no tiene un formato válido.");
                return;
            }

            if (!ValidacionesService.ValidarTelefono(Telefono.Trim()))
            {
                MessageBox.Show("El teléfono debe tener exactamente 8 dígitos numéricos.");
                return;
            }

            if (Password != ConfirmarPassword)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            if (string.IsNullOrWhiteSpace(RolSeleccionado))
            {
                MessageBox.Show("Debe seleccionar un rol.");
                return;
            }

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Verificación de usuario existente 
                string verificar = "SELECT COUNT(*) FROM Usuarios WHERE Usuario = @Usuario";
                SqlCommand cmdVerificar = new SqlCommand(verificar, cn);
                cmdVerificar.Parameters.AddWithValue("@Usuario", Usuario);
                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("Ese nombre de usuario ya existe.");
                    return;
                }

                // INSERT 
                string sql = @"
                    INSERT INTO Usuarios (Nombre, Correo, Telefono, Usuario, Password, Permisos)
                    VALUES (@Nombre, @Correo, @Telefono, @Usuario, @Password, @Permisos)";

                SqlCommand cmd = new SqlCommand(sql, cn);
                cmd.Parameters.AddWithValue("@Nombre", Nombre.Trim());
                cmd.Parameters.AddWithValue("@Correo", Correo.Trim());
                cmd.Parameters.AddWithValue("@Telefono", Telefono.Trim());
                cmd.Parameters.AddWithValue("@Usuario", Usuario.Trim());
                cmd.Parameters.AddWithValue("@Password", Password);
                cmd.Parameters.AddWithValue("@Permisos", RolSeleccionado);

                cmd.ExecuteNonQuery();

                MessageBox.Show("Usuario registrado correctamente.");

                var login = new HomeLoginWindow();
                login.Show();
                CerrarVentana();
            }
        }

        private void Cancelar(object obj)
        {
            var login = new HomeLoginWindow();
            login.Show();
            CerrarVentana();
        }

        private void CerrarVentana()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is RegistrarUsuarioWindow) { window.Close(); break; }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}