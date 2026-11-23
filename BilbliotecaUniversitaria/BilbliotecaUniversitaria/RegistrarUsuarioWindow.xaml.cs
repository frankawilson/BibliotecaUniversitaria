using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Media;

namespace BibliotecaUniversitaria
{
    /// <summary>
    /// Interaction logic for RegistrarUsuarioWindow.xaml
    /// </summary>
    public partial class RegistrarUsuarioWindow : Window
    {
        public RegistrarUsuarioWindow()
        {
            InitializeComponent();
            CargarPermisos();

        }
        // Cadena de conexión
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private void CargarPermisos()
        {
            // Lista base con las opciones que siempre deben aparecer
            List<string> roles = new List<string> { "Estudiante", "Profesor", "Administrador" };

            try
            {
                using (SqlConnection cn = new SqlConnection(conexion))
                {
                    cn.Open();

                    //Traemos los permisos que ya existen en la BD
                    string query = "SELECT DISTINCT Permisos FROM Usuarios WHERE Permisos IS NOT NULL";
                    SqlCommand cmd = new SqlCommand(query, cn);
                    SqlDataReader reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        string permiso = reader["Permisos"].ToString();

                        // 3. Si el permiso de la BD no está en la lista (ej. "Usuario"), lo agregamos
                        if (!roles.Contains(permiso))
                        {
                            roles.Add(permiso);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar permisos: " + ex.Message);
            }

            // 4. Asignamos la lista final al ComboBox
            rolComboBx.ItemsSource = roles;
        }
        private void btnRegistrarse_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(txtTelefono.Text) ||
                string.IsNullOrWhiteSpace(txtCorreo.Text) ||
                string.IsNullOrWhiteSpace(txtUsuario.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Password))
            {
                MessageBox.Show("Debe completar todos los campos.");
                return;
            }

            if (txtPassword.Password != txtConfirmarPassword.Password)
            {
                MessageBox.Show("Las contraseñas no coinciden.");
                txtConfirmarPassword.Focus();
                return;
            }

            // CORREGIDO: Validar que se eligió un rol usando SelectedItem
            if (rolComboBx.SelectedItem == null)
            {
                MessageBox.Show("Debe seleccionar un rol.");
                return;
            }

            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                // Verificación de usuario existente 
                string verificar = @"
                        SELECT COUNT(*)
                        FROM Usuarios
                        WHERE Usuario = @Usuario";

                SqlCommand cmdVerificar = new SqlCommand(verificar, cn);
                cmdVerificar.Parameters.AddWithValue("@Usuario", txtUsuario.Text);

                int existe = Convert.ToInt32(cmdVerificar.ExecuteScalar());

                if (existe > 0)
                {
                    MessageBox.Show("Ese nombre de usuario ya existe.");
                    return;
                }

                // INSERT Permisos 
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
                @Permisos
            )";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue("@Nombre", txtNombre.Text);
                cmd.Parameters.AddWithValue("@Correo", txtCorreo.Text);
                cmd.Parameters.AddWithValue("@Telefono", txtTelefono.Text);
                cmd.Parameters.AddWithValue("@Usuario", txtUsuario.Text);
                cmd.Parameters.AddWithValue("@Password", txtPassword.Password);

                // CORREGIDO: Guardar el texto seleccionado usando SelectedItem
                cmd.Parameters.AddWithValue("@Permisos", rolComboBx.SelectedItem.ToString());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Usuario registrado correctamente.");

                HomeLoginWindow login = new HomeLoginWindow();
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

        private void txtCorreo_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void ListBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }

        private void rolComboBx_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}

