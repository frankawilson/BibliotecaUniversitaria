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
    public partial class MainWindow : Window
    {
        // Cadena de conexión
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";

        public MainWindow()
        {
            InitializeComponent();


            string ruta = System.IO.Path.Combine(
            AppDomain.CurrentDomain.BaseDirectory,
            "LibVideo.mp4");
            VideoPlayer.Source = new Uri(ruta);
            VideoPlayer.Play();

        }

        private void btnConfiguración_Click(object sender, RoutedEventArgs e){}
        private void btnAyuda_Click(object sender, RoutedEventArgs e) {}
        private void btnInicio_Click(object sender, RoutedEventArgs e)
        {
            HomeLoginWindow login = new HomeLoginWindow();
            login.Show();

            this.Close();
        }
        private void VideoPlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            VideoPlayer.Position = TimeSpan.Zero;
            VideoPlayer.Play();
        }

        private void btnSalir_Click(object sender, RoutedEventArgs e)
        {
            
            this.Close();
        }
    }


}