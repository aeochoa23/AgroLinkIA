using System;
using System.Collections.Generic;
using System.Text;
using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.DOM.Entidades;
using AgroLinkIA.PRE.ViewModels;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using System.Windows;

namespace AgroLinkIA.PRE.ViewModels
{
    public class CultivosViewModel : INotifyPropertyChanged
    {
        private readonly IServicioCultivo _servicioCultivo;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotificarCambio([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        // ── Colección principal de cultivos ───────────────
        public ObservableCollection<Cultivo> Cultivos { get; set; } = new();

        // ── Cultivo seleccionado en la lista ──────────────
        private Cultivo? _cultivoSeleccionado;
        public Cultivo? CultivoSeleccionado
        {
            get => _cultivoSeleccionado;
            set
            {
                _cultivoSeleccionado = value;
                NotificarCambio();
                // Actualiza si los botones editar/eliminar están habilitados
                ((RelayCommand)EditarCommand).RaiseCanExecuteChanged();
                ((RelayCommand)EliminarCommand).RaiseCanExecuteChanged();
            }
        }

        // ── Texto de búsqueda ─────────────────────────────
        private string _textoBusqueda = "";
        public string TextoBusqueda
        {
            get => _textoBusqueda;
            set
            {
                _textoBusqueda = value;
                NotificarCambio();
                _ = FiltrarCultivosAsync();
            }
        }

        // ── Filtro por estado ─────────────────────────────
        private string _filtroEstado = "Todos";
        public string FiltroEstado
        {
            get => _filtroEstado;
            set
            {
                _filtroEstado = value;
                NotificarCambio();
                _ = FiltrarCultivosAsync();
            }
        }

        // ── Estadísticas rápidas ──────────────────────────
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

        private bool _cargando;
        public bool Cargando
        {
            get => _cargando;
            set { _cargando = value; NotificarCambio(); }
        }

        // ── Lista de estados para el filtro ───────────────
        public List<string> Estados { get; } = new()
        {
            "Todos", "Activo", "En riesgo", "En cosecha",
            "Planificado", "Finalizado"
        };

        // ── Evento para abrir el formulario ───────────────
        // El MainViewModel escucha este evento para navegar
        public event Action<Cultivo?>? SolicitarFormulario;
        public event Action<Cultivo>? SolicitarConfirmacionEliminar;

        // ── Comandos ──────────────────────────────────────
        public ICommand AgregarCommand { get; }
        public ICommand EditarCommand { get; }
        public ICommand EliminarCommand { get; }
        public ICommand RefrescarCommand { get; }

        public CultivosViewModel(IServicioCultivo servicioCultivo)
        {
            _servicioCultivo = servicioCultivo;

            AgregarCommand = new RelayCommand(() => SolicitarFormulario?.Invoke(null));

            EditarCommand = new RelayCommand(
                () => SolicitarFormulario?.Invoke(CultivoSeleccionado),
                () => CultivoSeleccionado != null);

            EliminarCommand = new RelayCommand(
                () => ConfirmarEliminar(),
                () => CultivoSeleccionado != null);

            RefrescarCommand = new RelayCommand(async () => await CargarCultivosAsync());
        }

        // ── Cargar todos los cultivos ─────────────────────
        public async Task CargarCultivosAsync()
        {
            Cargando = true;

            var todos = await _servicioCultivo.ObtenerTodosAsync();
            _todosLosCultivos = todos.ToList();

            ActualizarEstadisticas();
            await FiltrarCultivosAsync();

            Cargando = false;
        }

        // ── Lista interna para filtrado ───────────────────
        private List<Cultivo> _todosLosCultivos = new();

        private Task FiltrarCultivosAsync()
        {
            var filtrados = _todosLosCultivos.AsEnumerable();

            // Filtro por texto de búsqueda
            if (!string.IsNullOrWhiteSpace(TextoBusqueda))
            {
                var texto = TextoBusqueda.ToLower();
                filtrados = filtrados.Where(c =>
                    c.Nombre.ToLower().Contains(texto) ||
                    (c.Variedad?.ToLower().Contains(texto) ?? false) ||
                    (c.ZonaGeografica?.ToLower().Contains(texto) ?? false));
            }

            // Filtro por estado
            if (FiltroEstado != "Todos")
            {
                filtrados = filtrados.Where(c =>
                    c.Estado.Trim().ToLower() == FiltroEstado.ToLower());
            }

            Cultivos.Clear();
            foreach (var c in filtrados.OrderBy(c => c.Nombre))
                Cultivos.Add(c);

            TotalCultivos = Cultivos.Count;
            TotalHectareas = Cultivos.Sum(c => c.HectareasSembradas);

            return Task.CompletedTask;
        }

        private void ActualizarEstadisticas()
        {
            TotalCultivos = _todosLosCultivos.Count;
            TotalHectareas = _todosLosCultivos.Sum(c => c.HectareasSembradas);
        }

        private void ConfirmarEliminar()
        {
            if (CultivoSeleccionado == null) return;

            var resultado = MessageBox.Show(
                $"¿Está seguro que desea eliminar el cultivo '{CultivoSeleccionado.Nombre}'?\n\nEsta acción no se puede deshacer.",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (resultado == MessageBoxResult.Yes)
                _ = EliminarCultivoAsync();
        }

        private async Task EliminarCultivoAsync()
        {
            if (CultivoSeleccionado == null) return;

            var resultado = await _servicioCultivo.EliminarAsync(CultivoSeleccionado.Id);

            if (resultado.FueExitoso)
            {
                await CargarCultivosAsync();
                MessageBox.Show(resultado.Mensaje, "Éxito",
                    MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show(resultado.Mensaje, "Error",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        // ── Método que llama el formulario al guardar ─────
        public async Task RefrescarDespuesDeGuardarAsync()
        {
            await CargarCultivosAsync();
        }
    }
}
