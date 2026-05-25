using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.DOM.Entidades;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace AgroLinkIA.PRE.ViewModels
{
    public class DashboardViewModel : INotifyPropertyChanged
    {
        private readonly IServicioDashboard _servicioDashboard;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotificarCambio([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        private decimal _totalHectareas;
        public decimal TotalHectareas
        {
            get => _totalHectareas;
            set{ _totalHectareas = value; NotificarCambio(); }
        }

        private int _totalCultivos;
        public int TotalCultivos
        {
            get => _totalCultivos;
            set{ _totalCultivos = value; NotificarCambio(); }
        }

        private int _cultivosActivos;
        public int CultivosActivos
        {
            get => _cultivosActivos;
            set { _cultivosActivos = value; NotificarCambio(); }
        }

        private int _cultivosEnRiesgo;
        public int CultivosEnRiesgo
        {
            get => _cultivosEnRiesgo;
            set { _cultivosEnRiesgo = value; NotificarCambio(); }
        }

        private string _ultimaActualizacion = "";
        public string UltimaActualizacion
        {
            get => _ultimaActualizacion;
            set { _ultimaActualizacion = value; NotificarCambio(); }
        }

        private bool _cargando;
        public bool Cargando
        {
            get => _cargando;
            set { _cargando = value; NotificarCambio(); }
        }

        public ObservableCollection<Cultivo> Cultivos { get; set; } = new();
        
        public ObservableCollection<CultivoResumen> CultivosAgrupados { get; set; } = new();

        
        
        public DashboardViewModel(IServicioDashboard servicioDashboard)
        {
            _servicioDashboard = servicioDashboard;
        }

        public async Task CargarDatosAsync()
        {
            Cargando = true;
            var resumen = await _servicioDashboard.ObtenerResumenAsync();

            TotalHectareas = resumen.TotalHectareas;
            TotalCultivos = resumen.TotalCultivos;
            CultivosActivos = resumen.CultivosActivos;
            CultivosEnRiesgo = resumen.CultivosEnRiesgo;
            UltimaActualizacion = resumen.UltimaActualizacion
                .ToString("dd/MM/yyyy HH:mm");
            Cultivos.Clear();
            foreach (var c in resumen.Cultivos)
                Cultivos.Add(c);

            var agrupados = resumen.Cultivos
            .GroupBy(c => c.Nombre)
            .Select(g => new CultivoResumen
            {
                Nombre = g.Key,
                TotalHectareas = g.Sum(c => c.HectareasSembradas),
                Color = g.First().ColorHex
            })
            .OrderByDescending(c => c.TotalHectareas)
            .ToList();

            CultivosAgrupados.Clear();
            foreach (var item in agrupados)
                CultivosAgrupados.Add(item);

            Cargando = false;
        }
    }
    // Clase auxiliar para la leyenda agrupada
    public class CultivoResumen
    {
        public string Nombre { get; set; } = "";
        public decimal TotalHectareas { get; set; }
        public string Color { get; set; } = "#1D9E75";
    }
}
