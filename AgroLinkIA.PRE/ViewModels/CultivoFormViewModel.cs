using AgroLinkIA.APL.Interfaces;
using AgroLinkIA.DOM.Entidades;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace AgroLinkIA.PRE.ViewModels
{
    public class CultivoFormViewModel : INotifyPropertyChanged
    {
        private readonly IServicioCultivo _servicioCultivo;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotificarCambio([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        // ── Evento que notifica al padre que se guardó ────
        public event Action? GuardadoExitoso;
        public event Action? Cancelado;

        // ── Modo del formulario ───────────────────────────
        public bool EsModoEdicion { get; private set; }
        public string TituloFormulario => EsModoEdicion
            ? "✏ Editar Cultivo" : "➕ Nuevo Cultivo";
        public string TextoBotonGuardar => EsModoEdicion
            ? "Guardar cambios" : "Registrar cultivo";

        // ── Campos del formulario ─────────────────────────
        private int _id;

        private string _nombre = "";
        public string Nombre
        {
            get => _nombre;
            set { _nombre = value; NotificarCambio(); LimpiarError(nameof(Nombre)); }
        }

        private string _variedad = "";
        public string Variedad
        {
            get => _variedad;
            set { _variedad = value; NotificarCambio(); }
        }

        private decimal _hectareas;
        public decimal Hectareas
        {
            get => _hectareas;
            set { _hectareas = value; NotificarCambio(); LimpiarError(nameof(Hectareas)); }
        }

        private DateTime _fechaSiembra = DateTime.Today;
        public DateTime FechaSiembra
        {
            get => _fechaSiembra;
            set { _fechaSiembra = value; NotificarCambio(); }
        }

        private DateTime? _fechaCosecha;
        public DateTime? FechaCosecha
        {
            get => _fechaCosecha;
            set { _fechaCosecha = value; NotificarCambio(); }
        }

        private string _estado = "Activo";
        public string Estado
        {
            get => _estado;
            set { _estado = value; NotificarCambio(); }
        }

        private string _zona = "";
        public string Zona
        {
            get => _zona;
            set { _zona = value; NotificarCambio(); }
        }

        private string _notas = "";
        public string Notas
        {
            get => _notas;
            set { _notas = value; NotificarCambio(); }
        }

        private string _colorHex = "#1D9E75";
        public string ColorHex
        {
            get => _colorHex;
            set { _colorHex = value; NotificarCambio(); }
        }

        // ── Errores de validación ─────────────────────────
        private string _errorNombre = "";
        public string ErrorNombre
        {
            get => _errorNombre;
            set { _errorNombre = value; NotificarCambio(); }
        }

        private string _errorHectareas = "";
        public string ErrorHectareas
        {
            get => _errorHectareas;
            set { _errorHectareas = value; NotificarCambio(); }
        }

        private string _mensajeResultado = "";
        public string MensajeResultado
        {
            get => _mensajeResultado;
            set { _mensajeResultado = value; NotificarCambio(); }
        }

        private bool _guardando;
        public bool Guardando
        {
            get => _guardando;
            set { _guardando = value; NotificarCambio(); }
        }

        // ── Listas para ComboBox ──────────────────────────
        public List<string> Estados { get; } = new()
        {
            "Activo", "En riesgo", "En cosecha", "Planificado", "Finalizado"
        };

        public List<string> Colores { get; } = new()
        {
            "#1D9E75", "#EF9F27", "#534AB7", "#E24B4A",
            "#0F6E56", "#2196F3", "#9C27B0", "#FF5722",
            "#607D8B", "#795548"
        };

        // ── Comandos ──────────────────────────────────────
        public ICommand GuardarCommand { get; }
        public ICommand CancelarCommand { get; }

        public CultivoFormViewModel(IServicioCultivo servicioCultivo)
        {
            _servicioCultivo = servicioCultivo;
            GuardarCommand = new RelayCommand(async () => await GuardarAsync());
            CancelarCommand = new RelayCommand(() => Cancelado?.Invoke());
        }

        // ── Cargar datos para edición ─────────────────────
        public void CargarCultivo(Cultivo cultivo)
        {
            EsModoEdicion = true;
            _id = cultivo.Id;
            Nombre = cultivo.Nombre;
            Variedad = cultivo.Variedad ?? "";
            Hectareas = cultivo.HectareasSembradas;
            FechaSiembra = cultivo.FechaSiembra;
            FechaCosecha = cultivo.FechaCosechaEstimada;
            Estado = cultivo.Estado;
            Zona = cultivo.ZonaGeografica ?? "";
            Notas = cultivo.Notas ?? "";
            ColorHex = cultivo.ColorHex;

            NotificarCambio(nameof(TituloFormulario));
            NotificarCambio(nameof(TextoBotonGuardar));
            NotificarCambio(nameof(EsModoEdicion));
        }

        // ── Guardar cultivo ───────────────────────────────
        private async Task GuardarAsync()
        {
            if (!Validar()) return;

            Guardando = true;
            MensajeResultado = "";

            var cultivo = new Cultivo
            {
                Id = _id,
                Nombre = Nombre.Trim(),
                Variedad = string.IsNullOrWhiteSpace(Variedad) ? null : Variedad.Trim(),
                HectareasSembradas = Hectareas,
                FechaSiembra = FechaSiembra,
                FechaCosechaEstimada = FechaCosecha,
                Estado = Estado,
                ZonaGeografica = string.IsNullOrWhiteSpace(Zona) ? null : Zona.Trim(),
                Notas = string.IsNullOrWhiteSpace(Notas) ? null : Notas.Trim(),
                ColorHex = ColorHex
            };

            var resultado = EsModoEdicion
                ? await _servicioCultivo.ActualizarAsync(cultivo)
                : await _servicioCultivo.RegistrarAsync(cultivo);

            Guardando = false;

            if (resultado.FueExitoso)
            {
                GuardadoExitoso?.Invoke();
            }
            else
            {
                MensajeResultado = resultado.Mensaje;
            }
        }

        // ── Validación del formulario ─────────────────────
        private bool Validar()
        {
            bool valido = true;

            if (string.IsNullOrWhiteSpace(Nombre))
            {
                ErrorNombre = "El nombre del cultivo es obligatorio.";
                valido = false;
            }

            if (Hectareas <= 0)
            {
                ErrorHectareas = "Las hectáreas deben ser mayor a cero.";
                valido = false;
            }

            return valido;
        }

        private void LimpiarError(string campo)
        {
            if (campo == nameof(Nombre)) ErrorNombre = "";
            if (campo == nameof(Hectareas)) ErrorHectareas = "";
        }
    }
}