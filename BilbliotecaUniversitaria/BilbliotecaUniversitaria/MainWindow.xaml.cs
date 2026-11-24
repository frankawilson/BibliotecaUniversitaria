using System;
using System.Windows;
using BibliotecaUniversitaria.ViewModels;

namespace BibliotecaUniversitaria
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
            this.DataContext = new MainViewModel();

            string ruta = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "LibVideo.mp4");
            VideoPlayer.Source = new Uri(ruta);
            VideoPlayer.Play();
        }

        private void VideoPlayer_MediaEnded(object sender, RoutedEventArgs e)
        {
            VideoPlayer.Position = TimeSpan.Zero;
            VideoPlayer.Play();
        }
    }
}