using BibliotecaUniversitaria.Data;
using BibliotecaUniversitaria.Models;
using BibliotecaUniversitaria.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Windows;
using System.Windows.Input;

namespace BibliotecaUniversitaria.ViewModels
{
    public class MultasViewModel : INotifyPropertyChanged
    {
        private MultasRepository _repository = new MultasRepository();
        private int _idUsuarioActual;
        private string _rolUsuario;

        public string Bienvenida { get; set; }
        public ObservableCollection<Multa> ListaMultas { get; set; }

        private decimal _totalPendiente;
        public string TotalPendiente => $"Total Pendiente: €{_totalPendiente}";

        public MultasViewModel(int idUsuario, string nombre, string rol)
        {
            _idUsuarioActual = idUsuario;
            _rolUsuario = rol;
            Bienvenida = $"Multas de: {nombre}";
            ListaMultas = new ObservableCollection<Multa>();

            CargarMultas();
        }

        private void CargarMultas()
        {
            ListaMultas.Clear();

            // Si es admin, ve TODAS las multas. Si es usuario, solo las suyas.
            var multas = _repository.ObtenerTodasLasMultas(); // (Necesitas agregar este método al repositorio)

            if (_rolUsuario != "Administrador")
            {
                multas = multas.Where(m => m.IdUsuario == _idUsuarioActual).ToList();
            }

            foreach (var m in multas)
            {
                ListaMultas.Add(m);
            }

            _totalPendiente = multas.Where(m => !m.Pagada).Sum(m => m.Monto);
            OnPropertyChanged(nameof(TotalPendiente));
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged(string name) => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}