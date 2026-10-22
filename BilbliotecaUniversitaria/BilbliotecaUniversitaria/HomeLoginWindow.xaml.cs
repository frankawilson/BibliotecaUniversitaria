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
                        SELECT COUNT(*)
                        FROM Usuarios
                        WHERE Correo = @correo
                        AND Password = @password";                   

                SqlCommand cmd = new SqlCommand(sql, cn);

                cmd.Parameters.AddWithValue(
                    "@correo",
                    txtCorreo.Text);

                cmd.Parameters.AddWithValue(
                    "@password",
                    txtPassword.Password);

                int existe = (int)cmd.ExecuteScalar();

                if (existe > 0)
                {
                    ///Usuario autenticado correctamente -->
                    //MainWindow ventana = new MainWindow();
                    //ventana.Show();

                    //Window.GetWindow(this).Close();
                    MessageBox.Show(
                        "Login exitoso! Bienvenido (a)");
                }
                else
                {
                    MessageBox.Show(
                        "Correo o contraseña incorrectos.");
                }


            }
        }

        private void btnRegistrarse_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Página de registro en construcción.");
        }
    }
}


 