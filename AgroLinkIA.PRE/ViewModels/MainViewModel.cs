using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Text;
using AgroLinkIA.PRE.ViewModels;

namespace AgroLinkIA.PRE.ViewModels
{
    /// <summary>
    /// ViewModel principal. Gestiona la navegación entre módulos.
    /// Implementa INotifyPropertyChanged para notificar a la Vista
    /// cuando alguna propiedad cambia.
    /// </summary>
    public class MainViewModel : INotifyPropertyChanged
    {
        // ────────────────────────────────────────────────────
        // INOTIFYPROPERTYCHANGED
        // Esta interfaz le dice a WPF: "cuando una propiedad
        // cambie, actualiza la pantalla automáticamente".
        // Es la base del binding en MVVM.
        // ────────────────────────────────────────────────────
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void NotificarCambio([CallerMemberName] string? propiedad = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propiedad));
        }

        // ────────────────────────────────────────────────────
        // VISTA ACTUAL
        // Esta propiedad contiene el ViewModel del módulo activo.
        // El ContentControl en MainWindow la muestra automáticamente.
        // ────────────────────────────────────────────────────
        private object _vistaActual = new();
        public object VistaActual
        {
            get => _vistaActual;
            set
            {
                _vistaActual = value;
                NotificarCambio(); // Le avisa a WPF que redibuje
            }
        }

        // ────────────────────────────────────────────────────
        // TÍTULO DE LA SECCIÓN ACTUAL
        // ────────────────────────────────────────────────────
        private string _tituloSeccion = "Dashboard";
        public string TituloSeccion
        {
            get => _tituloSeccion;
            set
            {
                _tituloSeccion = value;
                NotificarCambio();
            }
        }

        private string _subtituloSeccion = "Temporada 2026 — Cooperativa AgroLink";
        public string SubtituloSeccion
        {
            get => _subtituloSeccion;
            set
            {
                _subtituloSeccion = value;
                NotificarCambio();
            }
        }

        // ────────────────────────────────────────────────────
        // COMANDOS DE NAVEGACIÓN
        // Cada botón del menú ejecuta uno de estos comandos.
        // ────────────────────────────────────────────────────
        public ICommand NavDashboardCommand { get; }
        public ICommand NavCultivosCommand { get; }
        public ICommand NavProduccionCommand { get; }
        public ICommand NavClimaCommand { get; }
        public ICommand NavPreciosCommand { get; }
        public ICommand NavEstadisticasCommand { get; }
        public ICommand NavChatbotCommand { get; }

        public MainViewModel()
        {
            // Inicializamos los comandos de navegación.
            // RelayCommand es una clase que crearemos en el siguiente archivo.
            NavDashboardCommand = new RelayCommand(() => NavegarA("Dashboard"));
            NavCultivosCommand = new RelayCommand(() => NavegarA("Cultivos"));
            NavProduccionCommand = new RelayCommand(() => NavegarA("Produccion"));
            NavClimaCommand = new RelayCommand(() => NavegarA("Clima"));
            NavPreciosCommand = new RelayCommand(() => NavegarA("Precios"));
            NavEstadisticasCommand = new RelayCommand(() => NavegarA("Estadisticas"));
            NavChatbotCommand = new RelayCommand(() => NavegarA("Chatbot"));

            // Cargamos el Dashboard al iniciar.
            NavegarA("Dashboard");
        }

        // ────────────────────────────────────────────────────
        // MÉTODO DE NAVEGACIÓN
        // Decide qué vista cargar según el nombre del módulo.
        // ────────────────────────────────────────────────────
        private void NavegarA(string modulo)
        {
            TituloSeccion = modulo;

            // Por ahora usamos un placeholder.
            // En pasos siguientes cargaremos las vistas reales.
            VistaActual = modulo;

            SubtituloSeccion = modulo switch
            {
                "Dashboard" => "Temporada 2026 — Cooperativa AgroLink",
                "Cultivos" => "Gestión de cultivos registrados",
                "Produccion" => "Control de producción agrícola",
                "Clima" => "Monitoreo climático en tiempo real",
                "Precios" => "Precios del mercado agrícola",
                "Estadisticas" => "Informes y estadísticas",
                "Chatbot" => "Asistente inteligente AgroLink IA",
                _ => ""
            };
        }
    }
}