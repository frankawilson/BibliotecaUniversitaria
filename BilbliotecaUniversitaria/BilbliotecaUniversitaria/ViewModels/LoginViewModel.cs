using System;
using System.ComponentModel;
using System.Windows;
using System.Windows.Input;
using Microsoft.Data.SqlClient;

namespace BibliotecaUniversitaria.ViewModels
{
    public class LoginViewModel : INotifyPropertyChanged
    {
        private string conexion = "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        // Propiedad para el usuario que se enlaza con el TextBox
        public string Usuario { get; set; }

        // Propiedad para la contraseña que se enlaza con el PasswordBox desde el Code-Behind
        private string _password;
        public string Password
        {
            get { return _password; }
            set { _password = value; OnPropertyChanged(nameof(Password)); }
        }

        // Comandos
        public ICommand IngresarCommand { get; set; }
        public ICommand RegistrarseCommand { get; set; }

        public LoginViewModel()
        {
            IngresarCommand = new RelayCommand(Ingresar);
            RegistrarseCommand = new RelayCommand(Registrarse);
        }

        private void Ingresar(object obj)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(Usuario) ||
                    string.IsNullOrWhiteSpace(Password))
                {
                    MessageBox.Show("Debe ingresar usuario y contraseña.");
                    return;
                }

                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    string sql = @"
                SELECT IdUsuario, Nombre, Permisos
                FROM Usuarios
                WHERE Usuario = @usuario
                AND Password = @password";

                    SqlCommand cmd = new SqlCommand(sql, cn);
                    cmd.Parameters.AddWithValue("@usuario", Usuario);
                    cmd.Parameters.AddWithValue("@password", Password);

                    SqlDataReader dr = cmd.ExecuteReader();

                    if (dr.Read())
                    {
                        int idUsuario = Convert.ToInt32(dr["IdUsuario"]);
                        string nombre = dr["Nombre"].ToString();
                        string permisos = dr["Permisos"].ToString().Trim();

                        if (permisos == "Administrador")
                        {
                            PrestamosAdminWindow ventana =
                                new PrestamosAdminWindow(idUsuario, nombre);

                            ventana.Show();
                        }
                        else
                        {
                            UsuarioPrestamosWindow ventana =
                                new UsuarioPrestamosWindow(idUsuario, nombre);

                            ventana.Show();
                        }

                        CerrarLogin();
                    }
                    else
                    {
                        MessageBox.Show("Usuario o contraseña incorrectos.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    ex.Message,
                    "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        private void Registrarse(object obj)
        {
            RegistrarUsuarioWindow ventana = new RegistrarUsuarioWindow();
            ventana.Show();
            CerrarLogin();
        }

        private void CerrarLogin()
        {
            foreach (Window window in Application.Current.Windows)
            {
                if (window is HomeLoginWindow) { window.Close(); break; }
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}