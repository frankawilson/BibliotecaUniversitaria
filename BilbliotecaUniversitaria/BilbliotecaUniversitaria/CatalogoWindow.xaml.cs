using Microsoft.Data.SqlClient;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;


namespace BibliotecaUniversitaria
{
    public partial class CatalogoWindow : Window
    {
        public CatalogoWindow(int idUsuario, string nombre)
        {
            InitializeComponent();

            // Aquí inyectamos el ViewModel a la ventana
            this.DataContext = new CatalogoViewModel();

            // (El resto de cosas como la Bienvenida o buscar, irían aquí o en el ViewModel)
        }
    }
}