using System.Collections.Generic;
using System.Collections.ObjectModel; 
using System.ComponentModel;
using System.Linq; 

namespace BibliotecaUniversitaria
{
    public class CatalogoViewModel : INotifyPropertyChanged
    {
        private LibroRepository _repository = new LibroRepository();

        // Lista original (todos los libros de la Base de Datos)
        private List<Libro> _todosLosLibros;

        // Lista que se muestra en la tabla (filtrada)
        private ObservableCollection<Libro> _libros;
        public ObservableCollection<Libro> Libros
        {
            get { return _libros; }
            set
            {
                _libros = value;
                OnPropertyChanged(nameof(Libros));
            }
        }

        // Propiedad para la barra de búsqueda
        private string _textoBusqueda;
        public string TextoBusqueda
        {
            get { return _textoBusqueda; }
            set
            {
                _textoBusqueda = value;
                FiltrarLibros(); // Cada vez que escribes, se filtra
                OnPropertyChanged(nameof(TextoBusqueda));
            }
        }

        public CatalogoViewModel()
        {
            CargarLibros();
        }

        public void CargarLibros()
        {
            _todosLosLibros = _repository.ObtenerTodos();
            FiltrarLibros(); // Carga inicial
        }

        private void FiltrarLibros()
        {
            if (string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                // Si no hay búsqueda, muestra todos
                Libros = new ObservableCollection<Libro>(_todosLosLibros);
            }
            else
            {
                // Si hay búsqueda, filtra por Título, Autor o ISBN
                var filtrados = _todosLosLibros.Where(l =>
                    l.Titulo.ToLower().Contains(TextoBusqueda.ToLower()) ||
                    l.Autor.ToLower().Contains(TextoBusqueda.ToLower()) ||
                    l.ISBN.Contains(TextoBusqueda)
                );
                Libros = new ObservableCollection<Libro>(filtrados);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string propertyName) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}