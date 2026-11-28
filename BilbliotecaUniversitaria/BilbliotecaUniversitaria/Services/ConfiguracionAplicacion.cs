using System;
using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;

namespace BibliotecaUniversitaria.Services
{
    public sealed class ConfiguracionAplicacion : INotifyPropertyChanged
    {
        private static readonly ConfiguracionAplicacion _instancia = new ConfiguracionAplicacion();
        private static readonly string RutaArchivo = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "BibliotecaUniversitaria", "config.json");

        private bool _ingles;
        private bool _oscuro;

        private ConfiguracionAplicacion() { }

        public static ConfiguracionAplicacion Instancia => _instancia;

        public bool Ingles
        {
            get => _ingles;
            set
            {
                if (_ingles == value) return;
                _ingles = value;
                AplicarIdioma();
                OnPropertyChanged(nameof(Ingles));
                OnPropertyChanged(nameof(Espanol));
            }
        }

        public bool Espanol
        {
            get => !_ingles;
            set { if (value) Ingles = false; }
        }

        public bool Oscuro
        {
            get => _oscuro;
            set
            {
                if (_oscuro == value) return;
                _oscuro = value;
                AplicarTema();
                OnPropertyChanged(nameof(Oscuro));
                OnPropertyChanged(nameof(Claro));
            }
        }

        public bool Claro
        {
            get => !_oscuro;
            set { if (value) Oscuro = false; }
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public void Inicializar()
        {
            AplicarIdioma();
            AplicarTema();
        }

        // Persistencia
        public void Guardar()
        {
            try
            {
                var dir = Path.GetDirectoryName(RutaArchivo);
                if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);

                var datos = new DatosConfiguracion { Ingles = _ingles, Oscuro = _oscuro };
                File.WriteAllText(RutaArchivo, JsonSerializer.Serialize(datos));
            }
            catch {  }
        }

        public void Cargar()
        {
            try
            {
                if (!File.Exists(RutaArchivo)) return;
                var datos = JsonSerializer.Deserialize<DatosConfiguracion>(File.ReadAllText(RutaArchivo));
                if (datos == null) return;
                _ingles = datos.Ingles;
                _oscuro = datos.Oscuro;
            }
            catch {  }
        }

        private class DatosConfiguracion
        {
            public bool Ingles { get; set; }
            public bool Oscuro { get; set; }
        }

        // Aplicación 
        private void AplicarIdioma()
        {
            if (Application.Current == null) return;

            SetResource("TextoIdioma", Ingles ? "Language" : "Idioma");
            SetResource("TextoTema", Ingles ? "Theme" : "Tema");
            SetResource("TextoClaro", Ingles ? "Light" : "Claro");
            SetResource("TextoOscuro", Ingles ? "Dark" : "Oscuro");
            SetResource("TextoEspanol", Ingles ? "Spanish" : "Español");
            SetResource("TextoIngles", Ingles ? "English" : "Inglés");
            SetResource("TextoConfiguracion", Ingles ? "Settings" : "Configuración");
            SetResource("TextoCerrar", Ingles ? "Close" : "Cerrar");
            SetResource("TextoConfiguracionTitulo", Ingles ? "Application settings" : "Configuración de la aplicación");
            SetResource("TextoSgbu", "SGBU");
            SetResource("TextoBiblioteca", Ingles ? "University Library" : "Biblioteca Universitaria");
            SetResource("TextoMenuPrincipal", Ingles ? "MAIN MENU" : "MENU PRINCIPAL");
            SetResource("TextoSistema", Ingles ? "SYSTEM" : "SISTEMA");
            SetResource("TextoInicio", Ingles ? "Home" : "Inicio");
            SetResource("TextoCatalogo", Ingles ? "Catalog" : "Catálogo");
            SetResource("TextoPrestamos", Ingles ? "Loans" : "Préstamos");
            SetResource("TextoMultas", Ingles ? "Fines" : "Multas");
            SetResource("TextoSalir", Ingles ? "Exit" : "Salir");
            SetResource("TextoUsuarios", Ingles ? "Users" : "Usuarios");
            SetResource("TextoReportes", Ingles ? "Reports" : "Reportes");
            SetResource("TextoIniciarSesion", Ingles ? "Sign in" : "Iniciar Sesión");
            SetResource("TextoRegistrarse", Ingles ? "Register" : "Registrarse");
            SetResource("TextoUsuario", Ingles ? "Username" : "Usuario");
            SetResource("TextoContrasena", Ingles ? "Password" : "Contraseña");
            SetResource("TextoCancelar", Ingles ? "Cancel" : "Cancelar");
            SetResource("TextoNombre", Ingles ? "Name" : "Nombre");
            SetResource("TextoTelefono", Ingles ? "Phone" : "Teléfono");
            SetResource("TextoCorreo", Ingles ? "Email" : "Correo Electrónico");
            SetResource("TextoConfirmarContrasena", Ingles ? "Confirm password" : "Confirmar Contraseña");
            SetResource("TextoRegistrarUsuario", Ingles ? "Register user" : "Registrar Usuario");
            SetResource("TextoMultasPendientes", Ingles ? "⚠️ Pending Fines" : "⚠️ Multas Pendientes");
            SetResource("TextoTotalPagar", Ingles ? "💰 Total to Pay" : "💰 Total a Pagar");
            SetResource("TextoMultasPagadas", Ingles ? "✅ Paid Fines" : "✅ Multas Pagadas");
            SetResource("TextoLibro", Ingles ? "Book" : "Libro");
            SetResource("TextoUsuario", Ingles ? "User" : "Usuario");
            SetResource("TextoIdPrestamo", Ingles ? "Loan ID" : "ID Préstamo");
            SetResource("TextoMonto", Ingles ? "Amount" : "Monto");
            SetResource("TextoFecha", Ingles ? "Date" : "Fecha");
            SetResource("TextoEstado", Ingles ? "Status" : "Estado");
            SetResource("TextoPendiente", Ingles ? "Pending" : "Pendiente");
            SetResource("TextoPagada", Ingles ? "Paid" : "Pagada");
            SetResource("TextoAcciones", Ingles ? "Actions" : "Acciones");
            SetResource("TextoPagar", Ingles ? "💵 Pay" : "💵 Pagar");
        }

        private void AplicarTema()
        {
            if (Application.Current == null) return;

            SetResource("ColorFondo", Brush(Oscuro ? "#FF202124" : "#FFFFFFFF"));
            SetResource("ColorSuperficie", Brush(Oscuro ? "#FF2D2F33" : "#FFF5F7F8"));
            SetResource("ColorTexto", Brush(Oscuro ? "#FFF1F3F4" : "#FF202124"));
            SetResource("ColorEntrada", Brush(Oscuro ? "#FF3A3D42" : "#FFFFFFFF"));
            SetResource("ColorTextoEntrada", Brush(Oscuro ? "#FFF1F3F4" : "#FF202124"));
            SetResource("ColorAcento", Brush(Oscuro ? "#FF33D6CC" : "#FF008B8B"));
            SetResource("ColorBoton", Brush(Oscuro ? "#FF354B4B" : "#FF008B8B"));
            SetResource("ColorOverlay", Brush(Oscuro ? "#CC000000" : "#00000000"));
        }

        private static SolidColorBrush Brush(string color)
            => new SolidColorBrush((Color)ColorConverter.ConvertFromString(color));

        private static void SetResource(string key, object value)
            => Application.Current.Resources[key] = value;

        private void OnPropertyChanged(string propertyName)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    }
}