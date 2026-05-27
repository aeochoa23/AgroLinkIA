using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using AgroLinkIA.APL.DTOs;
using AgroLinkIA.APL.Interfaces;

namespace AgroLinkIA.PRE.ViewModels
{
    public class ClimaViewModel : INotifyPropertyChanged
    {
        private readonly IServicioClima _servicioClima;
        private readonly IServicioCultivo _servicioCultivo;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotificarCambio([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        private ObservableCollection<string> _zonas = new();
        public ObservableCollection<string> Zonas
        {
            get => _zonas;
            set { _zonas = value; NotificarCambio(); }
        }

        private string _zonaSeleccionada = "";
        public string ZonaSeleccionada
        {
            get => _zonaSeleccionada;
            set
            {
                if (_zonaSeleccionada != value && !string.IsNullOrEmpty(value))
                {
                    _zonaSeleccionada = value;
                    NotificarCambio();
                    _ = CargarClimaAsync();
                }
            }
        }

        private ClimaInfo? _climaActual;
        public ClimaInfo? ClimaActual
        {
            get => _climaActual;
            set { _climaActual = value; NotificarCambio(); }
        }

        private bool _cargando;
        public bool Cargando
        {
            get => _cargando;
            set { _cargando = value; NotificarCambio(); }
        }

        public ICommand RefrescarCommand { get; }

        public ClimaViewModel(IServicioClima servicioClima, IServicioCultivo servicioCultivo)
        {
            _servicioClima = servicioClima;
            _servicioCultivo = servicioCultivo;

            RefrescarCommand = new RelayCommand(async () => await CargarClimaAsync());
        }

        public async Task InicializarAsync()
        {
            Cargando = true;

            // Extraer zonas de los cultivos del usuario
            var cultivos = await _servicioCultivo.ObtenerTodosAsync();
            var zonasCultivos = cultivos
                .Where(c => !string.IsNullOrWhiteSpace(c.ZonaGeografica))
                .Select(c => c.ZonaGeografica!.Trim())
                .Distinct()
                .OrderBy(z => z)
                .ToList();

            // Agregar algunas zonas predeterminadas si está vacío o para rellenar
            var zonasPredeterminadas = new List<string> { "Fusagasugá", "Girardot", "Palmira", "Ibagué", "Pasto", "Montería" };
            foreach (var z in zonasPredeterminadas)
            {
                if (!zonasCultivos.Contains(z))
                    zonasCultivos.Add(z);
            }

            Zonas.Clear();
            foreach (var z in zonasCultivos)
                Zonas.Add(z);

            // Seleccionar por defecto la primera zona
            if (Zonas.Any())
            {
                ZonaSeleccionada = Zonas.First();
            }

            Cargando = false;
        }

        private async Task CargarClimaAsync()
        {
            if (string.IsNullOrEmpty(ZonaSeleccionada)) return;

            Cargando = true;
            try
            {
                ClimaActual = await _servicioClima.ObtenerClimaPorZonaAsync(ZonaSeleccionada);
            }
            catch
            {
                // Fallback silencioso en caso de error
            }
            Cargando = false;
        }
    }
}
