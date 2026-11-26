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

        // Propiedades para los TextBox y PasswordBox
        public string Nombre { get; set; }
        public string Telefono { get; set; }
        public string Correo { get; set; }
        public string Usuario { get; set; }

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

        public string RolSeleccionado { get; set; }

        public List<string> ListaRoles { get; set; }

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

            // 2. Validar Correo
            if (!ValidacionesService.ValidarCorreo(Correo.Trim()))
            {
                MessageBox.Show("El correo electrónico no tiene un formato válido (ej: usuario@dominio.com).");
                return;
            }

            // 3. Validar Teléfono
            if (!ValidacionesService.ValidarTelefono(Telefono.Trim()))
            {
                MessageBox.Show("El teléfono debe tener exactamente 8 dígitos numéricos.");
                return;
            }

            // 4. Validar Contraseñas
            if (Password != ConfirmarPassword)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                return;
            }

            // 5. Validar Rol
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