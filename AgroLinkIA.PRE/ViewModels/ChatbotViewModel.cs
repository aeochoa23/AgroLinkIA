using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using AgroLinkIA.APL.DTOs;
using AgroLinkIA.APL.Interfaces;

namespace AgroLinkIA.PRE.ViewModels
{
    public class ChatbotViewModel : INotifyPropertyChanged
    {
        private readonly IServicioChatbot _servicioChatbot;

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void NotificarCambio([CallerMemberName] string? p = null)
            => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(p));

        public ObservableCollection<MensajeChatDto> Mensajes { get; } = new();

        private string _textoConsulta = "";
        public string TextoConsulta
        {
            get => _textoConsulta;
            set { _textoConsulta = value; NotificarCambio(); }
        }

        private bool _cargando;
        public bool Cargando
        {
            get => _cargando;
            set { _cargando = value; NotificarCambio(); }
        }

        public ICommand EnviarMensajeCommand { get; }
        public ICommand ComandoRapidoCommand { get; }

        public ChatbotViewModel(IServicioChatbot servicioChatbot)
        {
            _servicioChatbot = servicioChatbot;

            EnviarMensajeCommand = new RelayCommand(async () => await EnviarConsultaAsync());
            ComandoRapidoCommand = new RelayCommand<string>(async (pregunta) => await EnviarComandoRapidoAsync(pregunta));

            // Agregar mensaje de bienvenida inicial
            AgregarMensajeBienvenida();
        }

        private void AgregarMensajeBienvenida()
        {
            Mensajes.Add(new MensajeChatDto
            {
                Contenido = "👋 ¡Hola! Soy **AgroLink IA**, tu consultor agronómico digital inteligente.\n\n" +
                           "Estoy listo para asesorarte en la toma de decisiones para tu finca. Puedo responder tus dudas técnicas sobre:\n" +
                           "• 🐛 Control de plagas (Roya del Café, Tizón de la Papa, etc.).\n" +
                           "• 🌱 Fertilización inteligente (NPK, compostaje y abonos).\n" +
                           "• ⛰ Encalado de suelos ácidos y corrección de pH.\n\n" +
                           "¿En qué te puedo asesorar el día de hoy?",
                EsUsuario = false,
                FechaEnvio = DateTime.Now
            });
        }

        private async Task EnviarConsultaAsync()
        {
            if (string.IsNullOrWhiteSpace(TextoConsulta)) return;

            string consulta = TextoConsulta;
            TextoConsulta = ""; // Limpiar campo de inmediato

            // 1. Agregar mensaje del usuario
            Mensajes.Add(new MensajeChatDto
            {
                Contenido = consulta,
                EsUsuario = true,
                FechaEnvio = DateTime.Now
            });

            Cargando = true;

            try
            {
                // 2. Consultar servicio del chatbot
                var respuesta = await _servicioChatbot.EnviarConsultaAsync(consulta);
                Mensajes.Add(respuesta);
            }
            catch (Exception ex)
            {
                Mensajes.Add(new MensajeChatDto
                {
                    Contenido = $"❌ **Ocurrió un error inesperado al conectar con el servidor de IA:**\n\n{ex.Message}",
                    EsUsuario = false,
                    FechaEnvio = DateTime.Now
                });
            }

            Cargando = false;
        }

        private async Task EnviarComandoRapidoAsync(string? pregunta)
        {
            if (string.IsNullOrWhiteSpace(pregunta)) return;
            TextoConsulta = pregunta;
            await EnviarConsultaAsync();
        }
    }
}
