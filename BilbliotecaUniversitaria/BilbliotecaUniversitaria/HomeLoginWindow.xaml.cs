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
    /// Interaction logic for HomeLoginWindow.xaml
    /// </summary>
    public partial class HomeLoginWindow : Window
    {
        public HomeLoginWindow()
        {
            InitializeComponent();
        }

        // Cadena de conexión
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        private void btnIngresar_Click(object sender, RoutedEventArgs e)
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string sql = @"
                    SELECT IdUsuario, Nombre, Permisos
                    FROM Usuarios
                    WHERE Usuario = @usuario
                    AND Password = @password";

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue(
                    "@usuario",
                    txtUsuario.Text);

                cmd.Parameters.AddWithValue(
                    "@password",
                    txtPassword.Password);

                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    int idUsuario =
                        Convert.ToInt32(dr["IdUsuario"]);

                    string nombre =
                        dr["Nombre"].ToString();

                    string permisos =
                        dr["Permisos"].ToString();

                    if (permisos == "Administrador")
                    {
                        PrestamosAdminWindow ventana =
                            new PrestamosAdminWindow(
                                idUsuario,
                                nombre);

                        ventana.Show();
                    }
                    else
                    {
                        UsuarioPrestamosWindow ventana =
                            new UsuarioPrestamosWindow(
                                idUsuario,
                                nombre);

                        ventana.Show();
                    }

                    this.Close();
                }
                else
                {
                    MessageBox.Show(
                        "Usuario o contraseña incorrectos.");
                }
            }
        }

      
        private void btnRegistrarse_Click(object sender, RoutedEventArgs e)
        {
            RegistrarUsuarioWindow ventana =
                    new RegistrarUsuarioWindow();
            ventana.Show();
            
            this.Close();
        }

    }
}