using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.PRE.ViewModels;
using AgroLinkIA.PRE.Views;
using Microsoft.EntityFrameworkCore.Metadata;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;
using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.PRE.Views;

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
        private readonly DashboardViewModel _dashboardViewModel;
        private readonly CultivosViewModel _cultivosViewModel;
        private readonly IServicioCultivo _servicioCultivo;

        public MainViewModel(
            DashboardViewModel dashboardViewModel,
            CultivosViewModel cultivosViewModel,
            IServicioCultivo servicioCultivo)
        {
            _dashboardViewModel = dashboardViewModel;
            _cultivosViewModel = cultivosViewModel;
            _servicioCultivo = servicioCultivo;

            NavDashboardCommand = new RelayCommand(() => NavegarA("Dashboard"));
            NavCultivosCommand = new RelayCommand(() => NavegarA("Cultivos"));
            NavProduccionCommand = new RelayCommand(() => NavegarA("Produccion"));
            NavClimaCommand = new RelayCommand(() => NavegarA("Clima"));
            NavPreciosCommand = new RelayCommand(() => NavegarA("Precios"));
            NavEstadisticasCommand = new RelayCommand(() => NavegarA("Estadisticas"));
            NavChatbotCommand = new RelayCommand(() => NavegarA("Chatbot"));

            NavegarA("Dashboard");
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


        // ────────────────────────────────────────────────────
        // MÉTODO DE NAVEGACIÓN
        // Decide qué vista cargar según el nombre del módulo.
        // ────────────────────────────────────────────────────
        private void NavegarA(string modulo)
        {
            TituloSeccion = modulo;

            VistaActual = modulo switch
            {
                "Dashboard" => new DashboardView(_dashboardViewModel),
                "Cultivos" => CrearVistaCultivos(),
                _ => (object)modulo
            };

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

        private CultivosView CrearVistaCultivos()
        {
            var vista = new CultivosView(_cultivosViewModel, _servicioCultivo);
            _ = _cultivosViewModel.CargarCultivosAsync();
            return vista;
        }


    }
}