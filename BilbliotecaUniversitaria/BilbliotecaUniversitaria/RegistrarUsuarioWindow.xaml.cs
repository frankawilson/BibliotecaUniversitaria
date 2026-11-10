using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;
namespace BilbliotecaUniversitaria
{
    /// <summary>
    /// Interaction logic for RegistrarUsuarioWindow.xaml
    /// </summary>
    public partial class RegistrarUsuarioWindow : Window
    {
        public RegistrarUsuarioWindow()
        {
            InitializeComponent();
        }
        // Cadena de conexión
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private void btnRegistrarse_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
            string.IsNullOrWhiteSpace(txtTelefono.Text) ||
            string.IsNullOrWhiteSpace(txtCorreo.Text) ||
            string.IsNullOrWhiteSpace(txtUsuario.Text) ||
            string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show(
                "Debe completar todos los campos.");

                return;
            }
            if (txtPassword.Password != txtConfirmarPassword.Password)
            {
                MessageBox.Show(
                    "Las contraseñas no coinciden.");

                txtConfirmarPassword.Focus();

                return;
            }

            using (SqlConnection cn =
            new SqlConnection(conexion))
            {
                cn.Open();

                string verificar = @"
                    SELECT COUNT(*)
                    FROM Usuarios
                    WHERE Usuario = @Usuario";

                SqlCommand cmdVerificar =
                new SqlCommand(verificar, cn);

                cmdVerificar.Parameters.AddWithValue(
                "@Usuario",
                txtUsuario.Text);

                int existe =
                Convert.ToInt32(
                cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show(
                    "Ese nombre de usuario ya existe.");

                    return;
                }

                string sql = @"
                    INSERT INTO Usuarios
                    (
                    Nombre,
                    Correo,
                    Telefono,
                    Usuario,
                    Password,
                    Permisos
                    )
                    VALUES
                    (
                    @Nombre,
                    @Correo,
                    @Telefono,
                    @Usuario,
                    @Password,
                    'Usuario'
                    )";

                SqlCommand cmd =
                new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue(
                "@Nombre",
                txtNombre.Text);

                cmd.Parameters.AddWithValue(
                "@Correo",
                txtCorreo.Text);

                cmd.Parameters.AddWithValue(
                "@Telefono",
                txtTelefono.Text);

                cmd.Parameters.AddWithValue(
                "@Usuario",
                txtUsuario.Text);

                cmd.Parameters.AddWithValue(
                "@Password",
                txtPassword.Password);

                cmd.ExecuteNonQuery();

                MessageBox.Show(
                "Usuario registrado correctamente.");

                HomeLoginWindow login =
                new HomeLoginWindow();

                login.Show();

                this.Close();
            }
        }

        private void btnCancelar_Click(object sender, RoutedEventArgs e)
        {
            HomeLoginWindow login =
            new HomeLoginWindow();

            login.Show();

            this.Close();
        }
    }
}

