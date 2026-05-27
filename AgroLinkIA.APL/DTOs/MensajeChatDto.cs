using System;
using System.Collections.Generic;
using System.Text;

namespace AgroLinkIA.APL.DTOs
{
    public class MensajeChatDto
    {
        public string Contenido { get; set; } = "";
        public bool EsUsuario { get; set; }
        public DateTime FechaEnvio { get; set; } = DateTime.Now;
    }
}
