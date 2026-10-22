using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Microsoft.Data.SqlClient;

namespace BilbliotecaUniversitaria
{
    /// <summary>
    /// Interaction logic for LibrosPage.xaml
    /// </summary>
    public partial class LibrosPage : Page
    {
        private string conexion =
            "Server=localhost;Database=BibliotecaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        public LibrosPage()
        {
            InitializeComponent();
            CargarLibros();
        }

        private void CargarLibros()
        {
            using (SqlConnection cn = new SqlConnection(conexion))
            {
                cn.Open();

                string consulta = @"
                SELECT
                    IdLibro,
                    Titulo,
                    Autor,
                    ISBN,
                    Stock
                FROM Libros";

                SqlDataAdapter da = new SqlDataAdapter(consulta, cn);

                DataTable dt = new DataTable();
                da.Fill(dt);

                dgLibros.ItemsSource = dt.DefaultView;
            }
        }
        private void Prestar_Click(object sender, RoutedEventArgs e)
        {
            Button boton = sender as Button;

            DataRowView fila =
                boton.DataContext as DataRowView;

            int idLibro =
                Convert.ToInt32(fila["IdLibro"]);

            string titulo =
                fila["Titulo"].ToString();

            MessageBox.Show(
                $"Prestar libro: {titulo}\nID: {idLibro}");
        }

        private void Devolver_Click(object sender, RoutedEventArgs e)
        {
            Button boton = sender as Button;

            DataRowView fila =
                boton.DataContext as DataRowView;

            int idLibro =
                Convert.ToInt32(fila["IdLibro"]);

            string titulo =
                fila["Titulo"].ToString();

            MessageBox.Show(
                $"Devolver libro: {titulo}\nID: {idLibro}");
        }
    }
}
