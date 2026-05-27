using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.DOM.Entidades;

namespace AgroLinkIA.PRE.ViewModels
{
    public class CultivoPorEstadoStat
    {
        public string Estado { get; set; } = "";
        public int Cantidad { get; set; }
        public double Porcentaje { get; set; }
        public string ColorHex { get; set; } = "#1D9E75";
    }

    public class HectareasPorCultivoStat
    {
        public string Cultivo { get; set; } = "";
        public decimal Hectareas { get; set; }
        public double Porcentaje { get; set; }
        public double AlturaBarra { get; set; } // Altura calculada para WPF Canvas/Grid (Max 160)
        public string ColorHex { get; set; } = "#1D9E75";
    }

    public class ProyeccionMensualStat
    {
        public string Mes { get; set; } = "";
        public decimal ToneladasEstimadas { get; set; }
        public double AlturaPunto { get; set; } // Coordenada Y para gráfico de líneas
    }

    public class EstadisticasViewModel : INotifyPropertyChanged
    {
        private readonly IServicioCultivo _servicioCultivo;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotificarCambio([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        // Estadísticas Crudas
        private int _totalCultivos;
        public int TotalCultivos
        {
            get => _totalCultivos;
            set { _totalCultivos = value; NotificarCambio(); }
        }

        private decimal _totalHectareas;
        public decimal TotalHectareas
        {
            get => _totalHectareas;
            set { _totalHectareas = value; NotificarCambio(); }
        }

        private decimal _promedioHectareas;
        public decimal PromedioHectareas
        {
            get => _promedioHectareas;
            set { _promedioHectareas = value; NotificarCambio(); }
        }

        private int _zonasActivas;
        public int ZonasActivas
        {
            get => _zonasActivas;
            set { _zonasActivas = value; NotificarCambio(); }
        }

        private bool _cargando;
        public bool Cargando
        {
            get => _cargando;
            set { _cargando = value; NotificarCambio(); }
        }

        // Listas para enlazado en gráficos
        public ObservableCollection<CultivoPorEstadoStat> EstadoStats { get; set; } = new();
        public ObservableCollection<HectareasPorCultivoStat> CultivoStats { get; set; } = new();
        public ObservableCollection<ProyeccionMensualStat> ProyeccionStats { get; set; } = new();

        public EstadisticasViewModel(IServicioCultivo servicioCultivo)
        {
            _servicioCultivo = servicioCultivo;
        }

        public async Task CargarEstadisticasAsync()
        {
            Cargando = true;

            var todos = await _servicioCultivo.ObtenerTodosAsync();
            var lista = todos.ToList();

            if (!lista.Any())
            {
                Cargando = false;
                return;
            }

            // 1. Calcular KPIs principales
            TotalCultivos = lista.Count;
            TotalHectareas = lista.Sum(c => c.HectareasSembradas);
            PromedioHectareas = Math.Round(lista.Average(c => c.HectareasSembradas), 1);
            ZonasActivas = lista.Where(c => !string.IsNullOrWhiteSpace(c.ZonaGeografica)).Select(c => c.ZonaGeografica!.Trim()).Distinct().Count();

            // 2. Agrupación por Estado
            var agruparEstado = lista
                .GroupBy(c => c.Estado.Trim())
                .Select(g => new CultivoPorEstadoStat
                {
                    Estado = g.Key,
                    Cantidad = g.Count(),
                    Porcentaje = Math.Round((double)g.Count() / TotalCultivos * 100, 1),
                    ColorHex = ObtenerColorPorEstado(g.Key)
                })
                .OrderByDescending(s => s.Cantidad)
                .ToList();

            EstadoStats.Clear();
            foreach (var s in agruparEstado)
                EstadoStats.Add(s);

            // 3. Agrupación por Hectáreas por Cultivo (Top 6)
            var agruparCultivo = lista
                .GroupBy(c => c.Nombre.Trim())
                .Select(g => new HectareasPorCultivoStat
                {
                    Cultivo = g.Key,
                    Hectareas = g.Sum(c => c.HectareasSembradas),
                    ColorHex = g.First().ColorHex
                })
                .OrderByDescending(s => s.Hectareas)
                .Take(6)
                .ToList();

            decimal maxHectareas = agruparCultivo.Any() ? agruparCultivo.Max(c => c.Hectareas) : 1m;
            if (maxHectareas <= 0) maxHectareas = 1m;

            CultivoStats.Clear();
            foreach (var c in agruparCultivo)
            {
                c.Porcentaje = Math.Round((double)(c.Hectareas / TotalHectareas) * 100, 1);
                // Escalar altura de la barra a un máximo de 160 píxeles
                c.AlturaBarra = Math.Max(12, (double)(c.Hectareas / maxHectareas) * 160);
                CultivoStats.Add(c);
            }

            // 4. Proyección de Producción Mensual (Simulada realista con base a cosechas estimadas)
            GenerarProyeccionMensual();

            Cargando = false;
        }

        private string ObtenerColorPorEstado(string estado)
        {
            return estado.ToLower() switch
            {
                "activo" => "#1D9E75",      // Verde Primario
                "en riesgo" => "#E24B4A",   // Rojo
                "en cosecha" => "#EF9F27",  // Ámbar
                "planificado" => "#534AB7", // Morado
                _ => "#9CA3AF"              // Gris Secundario
            };
        }

        private void GenerarProyeccionMensual()
        {
            ProyeccionStats.Clear();
            var meses = new[] { "Ene", "Feb", "Mar", "Abr", "May", "Jun", "Jul", "Ago", "Sep", "Oct", "Nov", "Dic" };
            var mesActual = DateTime.Today.Month - 1; // 0-12

            var rnd = new Random(42);

            for (int i = 0; i < 6; i++)
            {
                var indexMes = (mesActual + i) % 12;
                // Simular producción en toneladas basada en las hectáreas totales de forma lógica
                decimal toneladas = TotalHectareas * (0.8m + (decimal)rnd.NextDouble() * 0.6m);
                
                ProyeccionStats.Add(new ProyeccionMensualStat
                {
                    Mes = meses[indexMes],
                    ToneladasEstimadas = Math.Round(toneladas, 0)
                });
            }

            double maxToneladas = ProyeccionStats.Any() ? (double)ProyeccionStats.Max(p => p.ToneladasEstimadas) : 1.0;
            if (maxToneladas <= 0) maxToneladas = 1.0;

            foreach (var p in ProyeccionStats)
            {
                // Escala Y invertida para dibujo (WPF Canvas Y de arriba a abajo, max 100)
                p.AlturaPunto = 110 - ((double)p.ToneladasEstimadas / maxToneladas * 80);
            }
        }
    }
}
