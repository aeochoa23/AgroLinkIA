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
    public class PreciosViewModel : INotifyPropertyChanged
    {
        private readonly IServicioPrecios _servicioPrecios;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotificarCambio([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        public ObservableCollection<PrecioProductoDto> Productos { get; set; } = new();

        private List<PrecioProductoDto> _todosLosProductos = new();

        private PrecioProductoDto? _mayorAlza;
        public PrecioProductoDto? MayorAlza
        {
            get => _mayorAlza;
            set { _mayorAlza = value; NotificarCambio(); }
        }

        private PrecioProductoDto? _mayorBaja;
        public PrecioProductoDto? MayorBaja
        {
            get => _mayorBaja;
            set { _mayorBaja = value; NotificarCambio(); }
        }

        private string _textoBusqueda = "";
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                _textoBusqueda = value;
                NotificarCambio();
                FiltrarProductos();
            }
        }

        private bool _cargando;
        public bool Cargando
        {
            get => _cargando;
            set { _cargando = value; NotificarCambio(); }
        }

        public ICommand RefrescarCommand { get; }

        public PreciosViewModel(IServicioPrecios servicioPrecios)
        {
            _servicioPrecios = servicioPrecios;

            RefrescarCommand = new RelayCommand(async () => await CargarPreciosAsync());
        }

        public async Task CargarPreciosAsync()
        {
            Cargando = true;

            try
            {
                var todos = await _servicioPrecios.ObtenerPreciosMercadoAsync();
                _todosLosProductos = todos.OrderByDescending(p => p.PrecioActual).ToList();

                // Calcular mayor alza y baja
                MayorAlza = _todosLosProductos.OrderByDescending(p => p.VariacionPorcentaje).FirstOrDefault();
                MayorBaja = _todosLosProductos.OrderBy(p => p.VariacionPorcentaje).FirstOrDefault();

                FiltrarProductos();
            }
            catch
            {
                // Manejo silencioso
            }

            Cargando = false;
        }

        private void FiltrarProductos()
        {
            Productos.Clear();

            var filtrados = _todosLosProductos.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                var query = TextoBusqueda.ToLower();
                filtrados = filtrados.Where(p => p.Producto.ToLower().Contains(query) || p.MercadoPrincipal.ToLower().Contains(query));
            }

            foreach (var p in filtrados)
                Productos.Add(p);
        }
    }
}
